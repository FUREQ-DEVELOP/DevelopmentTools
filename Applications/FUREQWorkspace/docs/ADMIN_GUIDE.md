# FUREQ Workspace 管理者ガイド

## GitHub構成

- Organization: `FUREQ-DEVELOP`。組織リポジトリとチームは公開構成です。
- 初期対象は14リポジトリ、チームは9件です。`Site`は追加の公開リポジトリで、初期14件とは別です。
- GitHub App `FUREQ Workspace`はDevice Flowを使用し、初期14リポジトリにインストールされています。Organization全体への一括インストールではありません。
- App権限はRepository contents/issues/pull requests read-write、Organization members read、Organization projects read-writeです。管理者権限やActions書き込み権限は付与しません。
- GitHub Appには少なくとも1つの秘密鍵が必要です。鍵はGitHub AppのAPI認証資格情報であり、このデスクトップアプリには組み込まれません。鍵をチーム共有、リポジトリ、Issue、ログへ掲載しないでください。失効・ローテーションはGitHub App設定で計画的に行います。
- 各利用者は自身のGitHubアカウントでDevice Flowを承認します。共有PATや管理者アカウントを配布しないでください。

## 配布と更新

正式公開の前に、Release用ビルド、クリーンなWindowsユーザーでの起動/サインイン、各権限の確認、ZIP展開、SHA-256再計算、Releaseノートと手順を確認します。ZIPをGitHub Releaseへアップロードする操作は別途承認後に実行します。製品更新検出はタグ`fureq-workspace-vX.Y.Z`とアセット名`FUREQWorkspace-win-x64.zip`に限定されています。

試用版ZIPは`Publish-Trial.ps1 -CreateZip`で新規の日時付き出力先へ生成できます。既定スクリプトは既存の出力先/ZIPを上書きしません。生成後に`*.zip.sha256`を使ってハッシュを照合し、Release用にコピー/改名する場合はコピー後のZIPをもう一度ハッシュ計算してください。ZIPには現行の試用版Release Notes、ユーザーガイド、管理者ガイドを含めます。Releaseへアップロードしただけでは利用者の環境は自動更新されません。

## 障害復旧

1. アプリを閉じ、エラー内容と再現手順を秘密情報なしで記録します。
2. `%LOCALAPPDATA%\FUREQ\FUREQWorkspace\workspace.db`を必要に応じてバックアップします。共有する場合は作業パスなどの個人情報を確認してください。
3. DBを復元する場合は、アプリを閉じてバックアップを同じ場所へ戻します。復元対象にはローカルのプロファイル、作業パス、セットアップ状態が含まれますが、GitHub認証情報は含まれません。
4. 認証エラーはアプリからサインアウトしてDevice Flowをやり直します。必要ならWindows資格情報マネージャーでFUREQ Workspaceの資格情報だけを確認・削除し、再認証します。
5. Git作業中のフォルダーを削除、初期化、リセットしないでください。ワークスペース再取得前に、ユーザーが変更したファイルとGit状態を確認します。

## 運用上の制限

高DPI、キーボードのみの操作、高コントラスト、クリーンアカウント、14リポジトリ一括セットアップの実機検証は未完了です。軽量/完全/custom LFSモードはサイズ見積りと対象選択が未対応のため、Developmentモード（LFSデータを取得しない）を使います。GitHubの通知Inbox、バックグラウンドポーリング、自動更新は提供しません。正式リリース前に既知の問題と対象バージョンを確認してください。
