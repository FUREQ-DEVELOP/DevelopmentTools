using System.Net.Http;
using System.Security.Cryptography;
using System.Globalization;
using System.Text.Json;
using FUREQ.Workspace.Application;
using FUREQ.Workspace.Domain;

namespace FUREQ.Workspace.Infrastructure;

public sealed class GitHubWorkspaceUpdateService(HttpClient httpClient) : IWorkspaceUpdateService
{
    private const string ReleaseApi = "repos/FUREQ-DEVELOP/DevelopmentTools/releases?per_page=100";
    private const string TagPrefix = "fureq-workspace-v";
    private const string AssetName = "FUREQWorkspace-win-x64.zip";
    private const long MaxAssetSize = 1024L * 1024 * 1024;
    private const int MaxReleaseIndexBytes = 5 * 1024 * 1024;
    public async Task<WorkspaceUpdateRelease?> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(ReleaseApi, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength is long contentLength && contentLength > MaxReleaseIndexBytes)
            throw new InvalidDataException("GitHub Release一覧の応答が許容サイズを超えています。");
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var body = new MemoryStream();
        var buffer = new byte[81920];
        int count;
        while ((count = await stream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            if (body.Length + count > MaxReleaseIndexBytes)
                throw new InvalidDataException("GitHub Release一覧の応答が許容サイズを超えています。");
            await body.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
        }
        body.Position = 0;
        using var document = await JsonDocument.ParseAsync(body, cancellationToken: cancellationToken);
        if (document.RootElement.ValueKind != JsonValueKind.Array) return null;

        var candidates = new List<WorkspaceUpdateRelease>();
        foreach (var item in document.RootElement.EnumerateArray())
        {
            if (!item.TryGetProperty("tag_name", out var tagElement)) continue;
            var tag = tagElement.GetString();
            if (tag is null || !tag.StartsWith(TagPrefix, StringComparison.Ordinal)) continue;
            var versionText = tag[TagPrefix.Length..];
            var versionParts = versionText.Split('.');
            if (versionParts.Length != 3 || versionParts.Any(part => !int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out _)) ||
                !Version.TryParse(versionText, out var version)) continue;
            if (!item.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) continue;

            foreach (var asset in assets.EnumerateArray())
            {
                if (!asset.TryGetProperty("name", out var nameElement) || nameElement.GetString() != AssetName) continue;
                if (!asset.TryGetProperty("browser_download_url", out var urlElement) || !Uri.TryCreate(urlElement.GetString(), UriKind.Absolute, out var url)) continue;
                if (!IsAllowedAssetUrl(url, tag)) continue;
                if (!asset.TryGetProperty("size", out var sizeElement) || !sizeElement.TryGetInt64(out var size) || size <= 0 || size > MaxAssetSize) continue;
                if (!asset.TryGetProperty("digest", out var digestElement)) continue;
                var digest = digestElement.GetString();
                if (digest is null || !digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) || digest.Length != 71 || !digest.AsSpan(7).ToString().All(Uri.IsHexDigit)) continue;
                var releaseUrl = item.TryGetProperty("html_url", out var releaseUrlElement) ? releaseUrlElement.GetString() : null;
                if (!Uri.TryCreate(releaseUrl, UriKind.Absolute, out var releaseUri) || !IsAllowedReleaseUrl(releaseUri, tag)) continue;
                var title = item.TryGetProperty("name", out var titleElement) ? titleElement.GetString() : null;
                candidates.Add(new WorkspaceUpdateRelease(tag, title ?? tag, version, releaseUri.ToString(), AssetName, size, url.ToString(), digest[7..].ToLowerInvariant()));
            }
        }

        return candidates.OrderByDescending(candidate => candidate.Version).FirstOrDefault();
    }

    public async Task<string> DownloadVerifiedAsync(WorkspaceUpdateRelease release, string destinationPath, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(release);
        if (release.AssetName != AssetName || !Uri.TryCreate(release.AssetUrl, UriKind.Absolute, out var uri) || !IsAllowedAssetUrl(uri, release.TagName))
            throw new ArgumentException("指定された更新アセットは許可されていません。", nameof(release));
        if (release.AssetSize <= 0 || release.AssetSize > MaxAssetSize || release.Sha256.Length != 64 || !release.Sha256.All(Uri.IsHexDigit))
            throw new ArgumentException("更新アセットのサイズまたはSHA-256情報が不正です。", nameof(release));

        var fullPath = Path.GetFullPath(destinationPath);
        var directory = Path.GetDirectoryName(fullPath) ?? throw new ArgumentException("保存先が不正です。", nameof(destinationPath));
        Directory.CreateDirectory(directory);
        var temporaryPath = Path.Combine(directory, $".{Path.GetFileName(fullPath)}.{Guid.NewGuid():N}.download");
        try
        {
            using var response = await httpClient.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();
            if (response.Content.Headers.ContentLength is long length && length != release.AssetSize)
                throw new InvalidDataException("ダウンロードサイズがRelease情報と一致しません。");
            await using (var input = await response.Content.ReadAsStreamAsync(cancellationToken))
            await using (var output = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
            using (var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256))
            {
                var buffer = new byte[81920];
                long total = 0;
                int read;
                while ((read = await input.ReadAsync(buffer, cancellationToken)) > 0)
                {
                    total += read;
                    if (total > MaxAssetSize || total > release.AssetSize) throw new InvalidDataException("ダウンロードサイズが上限を超えました。");
                    hash.AppendData(buffer, 0, read);
                    await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                }
                if (total != release.AssetSize) throw new InvalidDataException("ダウンロードサイズがRelease情報と一致しません。");
                var actual = Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
                if (!CryptographicOperations.FixedTimeEquals(Convert.FromHexString(actual), Convert.FromHexString(release.Sha256)))
                    throw new InvalidDataException("SHA-256がReleaseのチェックサムと一致しません。ファイルは保存しませんでした。");
            }

            File.Move(temporaryPath, fullPath, overwrite: false);
            return release.Sha256;
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }
    }

    private static bool IsAllowedAssetUrl(Uri uri, string tag) => uri.Scheme == Uri.UriSchemeHttps && uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase) && uri.AbsolutePath.Equals($"/FUREQ-DEVELOP/DevelopmentTools/releases/download/{Uri.EscapeDataString(tag)}/{AssetName}", StringComparison.Ordinal);
    private static bool IsAllowedReleaseUrl(Uri uri, string tag) => uri.Scheme == Uri.UriSchemeHttps && uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase) && uri.AbsolutePath.Equals($"/FUREQ-DEVELOP/DevelopmentTools/releases/tag/{Uri.EscapeDataString(tag)}", StringComparison.Ordinal);
}
