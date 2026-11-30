# FUREQ Workspace

FUREQ-DEVELOP向けのWindows共同開発ポータルです。GitHub、Git、Submodule、開発環境セットアップへの入口を提供します。

開発は [要件](docs/REQUIREMENTS.md)、[設計](docs/ARCHITECTURE.md)、[進捗](docs/DEVELOPMENT_STATUS.md)から始めます。

PHASE 16の統合・配布準備中です。Release版はWindows x64向けself-contained ZIPを予定しています。試用版は未署名で、現時点で正式GitHub Releaseはありません。Releaseビルド、ユーザー/管理者向けマニュアル、検証済みチェックサムが揃うまで公開しません。

## はじめて使う方へ

- アプリの使い方は[ユーザーガイド](docs/USER_GUIDE.md)を参照してください。
- 管理者向けのGitHub App、権限、バックアップと復旧は[管理者ガイド](docs/ADMIN_GUIDE.md)を参照してください。
- 認証なしでも公開リポジトリを閲覧できます。Issue、Pull Request、Projectsなどの認証機能にはGitHubサインインが必要です。
- GitHubのサインインではアプリに表示された手順を使い、GitHub上で自分自身が承認してください。コードや秘密鍵を共有しないでください。

## 開発

- Visual Studio 2026、.NET SDK 10.0.404を使用します（`global.json`で固定）。
- `dotnet build FUREQ.Workspace.sln --configuration Release`
- `dotnet test FUREQ.Workspace.sln --configuration Release`
- WPFアプリ: `src/FUREQ.Workspace.App/FUREQ.Workspace.App.csproj`
- ローカルDB: `%LOCALAPPDATA%\FUREQ\FUREQWorkspace\workspace.db`

ローカルDBは端末設定、プロファイル、リポジトリ状態を保存します。GitHubトークンはWindows資格情報マネージャーに保管し、SQLiteやリポジトリには保存しません。
