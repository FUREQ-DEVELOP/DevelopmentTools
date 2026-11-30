param(
    [string]$OutputDirectory,
    [switch]$CreateZip
)

$ErrorActionPreference = 'Stop'
$appDirectory = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$project = Join-Path $appDirectory 'src\FUREQ.Workspace.App\FUREQ.Workspace.App.csproj'
$timestamp = [DateTimeOffset]::UtcNow.ToString('yyyyMMdd-HHmmss')
if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    $OutputDirectory = "artifacts\trial\win-x64-$timestamp"
}
$outputPath = if ([System.IO.Path]::IsPathRooted($OutputDirectory)) {
    [System.IO.Path]::GetFullPath($OutputDirectory)
} else {
    [System.IO.Path]::GetFullPath((Join-Path $appDirectory $OutputDirectory))
}
$appRoot = [System.IO.Path]::GetFullPath($appDirectory)

if (-not $outputPath.StartsWith($appRoot + [System.IO.Path]::DirectorySeparatorChar, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw 'OutputDirectory must remain inside the FUREQ Workspace application folder.'
}
if (Test-Path -LiteralPath $outputPath) { throw "OutputDirectory already exists; choose a new path: $outputPath" }
$zipPath = "$outputPath.zip"
if ($CreateZip -and (Test-Path -LiteralPath $zipPath)) { throw "ZIP already exists; choose a new path: $zipPath" }
if ($CreateZip -and (Test-Path -LiteralPath "$zipPath.sha256")) { throw "Checksum file already exists; choose a new path: $zipPath.sha256" }

New-Item -ItemType Directory -Path $outputPath | Out-Null

dotnet publish $project --configuration Release --runtime win-x64 --self-contained true --output $outputPath
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed ($LASTEXITCODE)." }

$exePath = Join-Path $outputPath 'FUREQ.Workspace.App.exe'
if (-not (Test-Path -LiteralPath $exePath -PathType Leaf)) { throw 'Published executable is missing.' }
Get-ChildItem -LiteralPath $outputPath -Filter '*.pdb' -File | Remove-Item -Force
New-Item -ItemType Directory -Path (Join-Path $outputPath 'manuals') | Out-Null
Copy-Item (Join-Path $appDirectory 'README.md') (Join-Path $outputPath 'README.md')
Copy-Item (Join-Path $appDirectory 'docs\USER_GUIDE.md') (Join-Path $outputPath 'manuals\USER_GUIDE.md')
Copy-Item (Join-Path $appDirectory 'docs\ADMIN_GUIDE.md') (Join-Path $outputPath 'manuals\ADMIN_GUIDE.md')
Copy-Item (Join-Path $appDirectory 'docs\RELEASE_NOTES-0.1.0-trial.md') (Join-Path $outputPath 'manuals\RELEASE_NOTES.md')

$metadata = [ordered]@{
    App = 'FUREQ Workspace'
    Version = '0.1.0-trial'
    Runtime = 'win-x64'
    SelfContained = $true
    BuiltAtUtc = [DateTimeOffset]::UtcNow.ToString('O')
    Executable = 'FUREQ.Workspace.App.exe'
    Checks = @('Clean Windows account and full role-based UI validation remain outstanding.', 'GitHub authentication requires interactive user approval.', 'LFS payloads are not included.')
}
$metadata | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $outputPath 'trial-manifest.json') -Encoding utf8

if ($CreateZip) {
    Compress-Archive -Path (Join-Path $outputPath '*') -DestinationPath $zipPath
    $digest = (Get-FileHash -LiteralPath $zipPath -Algorithm SHA256).Hash.ToLowerInvariant()
    Set-Content -LiteralPath "$zipPath.sha256" -Value "$digest  $(Split-Path -Leaf $zipPath)" -Encoding ascii
}

Write-Output "Published trial: $outputPath"
if ($CreateZip) { Write-Output "ZIP: $outputPath.zip" }
