# Development status

Updated: 2026-11-30 (JST)
Current: PHASE 16 — INTEGRATION AND HARDENING IN PROGRESS; PHASE 17 PREPARATION

## Completed
- PHASE 00: Read-only repository/org/plan/access/submodule/project/actions/billing/environment survey.
- Confirmed FUREQ Workspace had no source/project/tests. DevelopmentTools `main` contained README only.
- PHASE 01-13 design and implementation are merged to DevelopmentTools `main` through PR #2; the phase stack was consolidated before merge.
- DevelopmentTools foundation PR #1 is merged to `main` using the permitted squash strategy; the original PR branch is retained because other repositories pin its commit as a submodule.
- GitHub App `FUREQ Workspace` registered with Device Flow and installed on exactly the initial 14 selected repositories. Site was excluded. One App private key remains because GitHub does not allow deleting the last key.
- Visual Studio Community 2026 updated to 18.12.1. .NET SDK 10.0.404 and runtime 10.0.15 are installed; the application pins SDK 10.0.404.
- PHASE 02 initial host, navigation, debug logging, SQLite schema v1/settings repository, and migration test implemented locally.
- PHASE 02 Release build succeeded with 0 warnings / 0 errors.
- PHASE 02 test: SQLite migration idempotency and settings round-trip passed (1/1).
- PHASE 02 WPF GUI started; home screen, DB initialization message and navigation to Repositories were observed.
- PHASE 03 public guest discovery implemented against GitHub REST; results are paginated and displayed read-only.
- PHASE 03 pagination test passes using a fake HTTP handler; a real unauthenticated request returned 15 public organization repositories.
- PHASE 03 Device Flow, token refresh, local sign-out, Windows Credential Manager storage, and authenticated user/team/repository discovery implemented.
- PHASE 03 fake-handler tests cover token storage boundary, cancellation, slow-down polling, pagination, and Bearer header use.
- PHASE 04 schema v2 adds workspace profiles and local repository inventory; duplicate canonical paths are rejected and re-scanning is idempotent.
- PHASE 04 inventory examines only immediate child folders, skips reparse points, and checks only for a `.git` marker without reading config or running Git.
- PHASE 04 tests cover v1-to-v2 data-preserving migration, duplicate profile paths, immediate-only discovery, repeat scans, and missing-folder status.
- PHASE 05 adds safe Git status/branch creation/fetch/fast-forward-only pull/staged commit/push and pull request creation.
- Git commands use ArgumentList, explicit working directory, bounded async output, timeout/cancellation, disabled hooks and Git Credential Manager only for network operations. Push checks the signed-in GitHub account against the GCM username and refuses protected branches.
- Git origins must be HTTPS `github.com/FUREQ-DEVELOP`; pull requires a clean worktree and an `origin/*` upstream. Writes require explicit UI confirmation.
- PHASE 05 tests cover local bare-remote workflows, fast-forward and dirty-pull behavior, hook suppression, URL allowlisting, identity matching, and PR request/timeout behavior.
- PHASE 05 checkpoint: Release build succeeded with 0 warnings / 0 errors; all 23 tests passed.
- PHASE 06 reads nested `.gitmodules` and committed gitlinks to show repository, path, pinned SHA, initialization state, and a separate pinned-SHA update preview.
- Recursive initialization is user-confirmed, proceeds one validated level at a time, restricts remotes to FUREQ-DEVELOP HTTPS, uses the committed gitlink SHA, disables hooks and LFS smudge, isolates global/system Git config and templates, and skips already initialized modules.
- PHASE 06 nested local graph test covers recursive initialization, pinned SHA equality, and update preview for a mismatched checkout.
- PHASE 06 checkpoint: Release build succeeded with 0 warnings / 0 errors; all 24 tests passed.
- PHASE 07 adds the versioned 14-repository layout JSON, Full/Rendering/Engine/Game/Shared/Role-based/Custom dependency closure, a read-only Setup Plan, bounded three-worker staged clones, origin/branch/SHA validation, pinned recursive submodule initialization, and final target promotion.
- Schema v3 persists plans and item-level status. Cancellation leaves completed targets intact; the latest saved plan can be reopened and unfinished items retried.
- PHASE 07 local tests cover the 14-target map, dependency closure, local clone execution, cancellation/resume, and SQLite persistence.
- PHASE 07 checkpoint: Release build succeeded with 0 warnings / 0 errors; all 27 tests passed.
- PHASE 08 adds authenticated repository Issue/PR listing, Issue creation, Organization Projects v2 and project-item reading, plus adding a selected Issue to a Project.
- API writes require the app user token and explicit confirmation in the UI; Issue writes are not used in tests. Fake HTTP tests validate payloads, token headers, Projects GraphQL queries/mutations, malformed repository rejection, and timeout no-retry behavior.
- Live Organization Issue/Project reads and writes have not been verified. Issue creation and Project membership updates were tested against fake HTTP only.
- PHASE 08 checkpoint: Release build succeeded with 0 warnings / 0 errors; all 35 tests passed.
- PHASE 10 adds local Markdown listing, bounded full-text search, source editing, known safe templates and path-confirmed atomic saves; the app displays source text and does not render HTML or embedded content.
- PHASE 10 tests cover `.md` filtering, skipped dependency folders, path traversal rejection, source preservation, bounded search and Git-visible diff.
- PHASE 10 checkpoint: Release build succeeded with 0 warnings / 0 errors; all 42 tests passed.
- PHASE 11 adds a local image/LFS pointer inventory for the selected local Git repository and a confirmed GitHub Issue request form for assets.
- Asset scanning skips dependency/build folders and reparse points, caps traversal at 2 GiB and results at 20,000, and reads only small files to identify LFS pointers. It never fetches image thumbnails or LFS payloads.
- Asset request Issues use no assumed repository labels; creation requires explicit confirmation and the existing authenticated collaboration API.
- PHASE 11 tests cover image discovery, dependency-folder exclusion, CRLF LFS pointer metadata, and that pointer files remain unchanged (no object download).
- PHASE 11 checkpoint: Release build succeeded with 0 warnings / 0 errors; all 43 tests passed.
- PHASE 12 adds bounded strict Manifest discovery and confirmation-gated launch for `.exe` files contained in an approved DevelopmentTools checkout. Arbitrary scripts/shell commands and unknown fields are rejected; the current checkout has no manifests, so no tools are offered.
- PHASE 12 Manifest tests cover valid discovery, malformed/unknown-field rejection, path escape rejection, and checkout validation.
- PHASE 12 checkpoint: Release build succeeded with 0 warnings / 0 errors; all 45 tests passed.
- PHASE 13 adds a local view that separates committed Submodule Gitlinks from optional `.fureq/dependencies.json` SDK/API edges, plus confirmed cross-team GitHub Issue requests with optional related-Issue references.
- Dependency declarations are read-only and cannot update Gitlinks. Impact currently means the selected local repository and its discovered dependency graph; a complete cross-repository downstream impact scan is not yet implemented. SDK/API versions come from declarations; live GitHub Release/update detection is not implemented.
- PHASE 13 tests cover SDK/API manifest parsing and Gitlink separation, and reject out-of-organization dependencies.
- Consolidated PHASE 01-13 Release build succeeds with 0 warnings / 0 errors; all 47 tests pass.
- PHASE 09 adds a repeatable self-contained win-x64 single-file ZIP publish script and trial manifest; generated artifact is local and gitignored.
- Published trial executable launched on this Windows account; WPF startup and local DB initialization were observed. This is not a clean-account/clean-machine trial, and live GitHub sign-in was not performed.
- PHASE 09 checkpoint: Release build succeeded with 0 warnings / 0 errors; all 35 tests passed at that phase.
- PHASE 14 adds read-only Workflow, recent run, Artifact metadata and Release listing for the selected public repository, plus a recent activity feed and Windows tray-balloon notifications for newly observed run-state/release changes.
- PHASE 14 makes four public API requests per manual refresh. It does not download Artifacts or Release assets, poll in the background, or read/modify the GitHub notification inbox.
- PHASE 14 fake-HTTP tests cover response mapping, unauthenticated requests, and rejection of repositories outside FUREQ-DEVELOP.
- PHASE 14 reviewed and merged to DevelopmentTools `main` as PR #15 on 2026-11-30.
- PHASE 15 adds the app version (`0.1.0-trial`), explicit product Release check, exact tag/asset allowlist, user-selected ZIP download, size checks, and SHA-256 verification before saving.
- PHASE 15 fake-HTTP tests cover version selection, product filtering, successful verified download, refusing destination overwrite, and checksum mismatch cleanup.
- PHASE 15 merged to DevelopmentTools `main` as PR #16 on 2026-11-30.
- PHASE 16 adds a path-filtered Windows CI workflow for Release build and the full test suite. It uses read-only `contents` permission, SHA-pinned official actions, no artifacts, and no release publication.
- PHASE 16 CI merged as PR #17; both the PR run and post-merge `main` run succeeded (Release build and 55/55 tests).
- PHASE 16 WPF smoke check: Release app launched and initialized its local DB; guest repository discovery returned 15 public repos; Workspace Setup and Update Management screens rendered; manual update check correctly showed no matching product Release. No profile, clone, issue, or release was created.
- PHASE 03 live Device Flow was authorized by the user on 2026-11-30. The running app displayed the signed-in account `fureq-dev`, discovered 9 organization teams, and displayed all 15 public organization repositories (14 initial repositories plus `Site`). No repository was cloned and no repository content, Issue, or PR was written.
- Organization-wide open Pull Request inventory via authenticated GitHub CLI returned 0 open PRs across 15 repositories on 2026-11-30.
- PHASE 17 preparation adds Japanese user/admin guides and current trial Release Notes, and changes the trial publish script to use a fresh timestamped directory, refuse existing outputs, include guides/notes, and emit a SHA-256 sidecar. PR #20 did not rebuild or publish a product ZIP/Release.
- An intermediate local trial package was generated from commit `919d353` as `artifacts/trial/win-x64-20261130-025038.zip` (73,416,564 bytes). Its Home copy predates PR #22, so it is superseded and is not a release candidate.
- A fresh local trial package was generated from `main` commit `2d3bb75` as `artifacts/trial/win-x64-20261130-025810.zip` (73,416,631 bytes). ZIP inspection found the single-file executable, manifest, README, and both guides; no PDB, credential, or local database files were present. The SHA-256 sidecar matched a fresh hash calculation. The packaged app launched, rendered the updated Home instructions, then restored `fureq-dev` from Windows Credential Manager and fetched 9 teams/15 public repositories after a manual refresh. It has not been run under a clean Windows account or published.
- PR #24 added the trial Release Notes to the package and was reviewed, passed Windows CI, and merged to `main` on 2026-11-30 as commit `b49c0a6`.
- A new local trial ZIP was generated from `main` commit `b49c0a6` as `artifacts/trial/win-x64-20261130-030520.zip` (73,417,519 bytes). The package contains the executable, manifest, README, and user/admin/release-note manuals. The SHA-256 sidecar matches `e3a29a4887fbc0a2f6b71cd1fdea84cb202ee5108e419708f4f9cb250086d572`; archive inspection found no PDB, credential, private-key, or local database entries. It is a local trial artifact and has not been uploaded.
- On 2026-11-30, a live organization inventory confirmed 15 repositories, all `PUBLIC`, and 0 open Pull Requests. The running WPF app accessibility tree showed the signed-in `fureq-dev` account, 9 teams, and all 15 repositories. This was the existing same-Windows-user app process, not a clean-account or keyboard-only accessibility test.
- The public repository `FUREQ-DEVELOP/.github-private` has a name and description referring to private/member-only/internal information. Its public README says all repositories are public and warns against committing internal information, credentials, or personal data. The naming/description conflict should be clarified; this read-only check did not audit every historical file or Git object for sensitive content.
- The user confirmed LFS is not used. Workspace Setup now fixes plans to the existing `Development` enum for compatibility, hides LFS download-mode choices, and reports that payloads are skipped. Local pointer inventory remains read-only; LFS objects are never downloaded.
- PR #26 implemented the no-LFS user choice and merged to `main` on 2026-11-30 as commit `2f93c9b`. The local Release build completed with 0 warnings and 0 errors; Windows CI passed.
- A trial ZIP was generated from `main` commit `2f93c9b` as `artifacts/trial/win-x64-20261130-031809.zip` (73,417,679 bytes). Its entries are the single-file executable, manifest, README, and user/admin/release-note manuals; the SHA-256 sidecar matched `689d46f4ba1d1959b1496603f2cd4116b90c158a4c381dbc204b8bb7eaa59bb1`. No PDB, credential, private-key, or local database entry was found. The ZIP has not been uploaded.
- On 2026-11-30, the latest packaged executable was launched under the existing Windows user. Keyboard navigation reached Workspace Setup, whose accessibility tree showed the setup-mode selector and the static message “LFSデータは取得しません”; there was no LFS-mode selector. No profile, setup plan, clone, or repository write was performed. This was not a clean-account or high-DPI/high-contrast run.

## In progress
- Full role-based WPF UI testing, high-DPI/keyboard/high-contrast review, clean-account trial, and a live 14-repository pilot remain outstanding.
- PHASE 15 live unauthenticated Release API check succeeded and found zero Releases/zero matching product Releases. Real asset download/checksum verification cannot run until a product Release exists.
- Public API read check succeeded without authentication for `RenderingWorkspace`: 1 workflow, 0 runs, 0 artifacts, 0 releases. `DevelopmentTools` returned empty Actions/Release collections as expected.
- PHASE 09 trial ZIP is not a formal release; it has not been uploaded or distributed. Clean Windows user/account trial remains pending.
- PHASE 10 markdown viewer/editor is local-only and has not been visually checked in a clean user profile; save/update behavior is covered by local filesystem and Git tests.
- PHASE 11 asset inventory has not been visually checked in the WPF app; live Issue creation and LFS payload access were not exercised.
- PHASE 12 tool execution is not exercised because the checkout has no registered tool; UI visual check remains pending.
- PHASE 07 live 14-repository setup pilot remains open; LFS size estimation and selection are out of scope because the user confirmed LFS is not used.
- PHASE 06 submodule operations were tested only with nested local repositories; no organization repository was initialized or updated.
- PHASE 07 setup never downloads LFS payloads. The UI exposes no LFS mode selector; the service continues to reject non-Development modes from older or external plans.
- The live clean-clone check for all 14 public repositories and team pilot have not run; no organization repositories were cloned by this change.
- Device Flow and Windows Credential Manager restoration after app restart were verified with the same Windows user. Sign-out deletion and clean-account behavior remain unverified.
- PHASE 05 GitHub push and PR creation were not exercised against the live organization; only local Git and fake-HTTP tests ran.
- PHASE 14 is scoped to one selected public repository per manual refresh. Activity baselines exist only for the current app session; no background polling or persistent notification history is included.
- GitHub's notification inbox is not read because its REST API does not accept the app's Device Flow token; no classic PAT is requested or stored.
- The Windows tray-balloon notification has not yet been visually verified on this machine.

## Not started
Formal distribution is not published. The formal Release version/notes still need review; Release ZIP validation, clean-account/role validation, update/recovery procedures verification, and explicit release approval remain outstanding.

## Environment constraints
- Current install: VS2026 18.12.1, .NET SDK 10.0.404 and runtime 10.0.15. A .NET 11 SDK/runtime is also present in the machine installation; `global.json` pins the project to .NET 10.
- Visual Studio 2022 is also present but the app targets .NET 10 through Visual Studio 2026.
- Phase 15 is merged as PR #16. Phase 16 is merged as PR #17; all organization foundation PRs have been merged.
- No LFS payload, public Issue, GitHub Release or paid resource created.

## Next
1. Complete role-based WPF UI/error-recovery and accessibility checks.
2. Run the latest trial ZIP in a clean Windows user profile and verify first-run Device Flow and sign-out behavior.
3. Complete the live 14-repository setup pilot with LFS downloads disabled.
4. Verify update check/download when a product Release is available; obtain separate approval before publishing any formal Release.
