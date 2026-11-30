# API contracts

## GitHub
- Public guest requests use HTTPS GitHub REST/GraphQL without auth where allowed. Authenticated requests use the approved GitHub App user token; never substitute another account or admin credential.
- Repository discovery is paginated and keyed by immutable repository ID; collect name/full name, description, visibility, clone/default branch, archived/fork/disabled, updated time, topics and permissions where available. Treat missing/inaccessible fields distinctly.
- Teams and membership require authentication and are displayed only for the signed-in user. GitHub permissions remain authoritative.
- Issues, Projects and Pull Requests use typed request/response models and explicit read/write permissions. No Organization administration endpoints in MVP.
- REST calls send `X-GitHub-Api-Version: 2026-03-10` and `Accept: application/vnd.github+json`; reconfirm the supported version when implementing future endpoints. GraphQL uses its current schema. Add ETags/conditional requests and rate-limit/Retry-After handling as the read surfaces expand.
- PHASE 08 lists issues and pull requests via the REST endpoints; filter pull requests out of the REST issue list. Issue creation is an authenticated write. Organization Projects v2 and items use GraphQL; adding an Issue to a Project is a separately confirmed mutation.
- PHASE 14 reads workflows, recent runs, artifacts and releases from one selected public FUREQ-DEVELOP repository without authentication. Refresh is manual and bounded to 100 workflows, 20 runs, 20 artifacts and 10 releases per request set (four requests total). Artifacts and release assets are listed but never downloaded.
- PHASE 14's notification feed is derived from fetched run/release data. The GitHub Notifications REST API is not used because it does not accept GitHub App Device Flow tokens; the app does not request a classic PAT. Windows tray notifications only announce changes detected by a manual refresh in the current app session.
- PHASE 15 checks the public `FUREQ-DEVELOP/DevelopmentTools` Releases endpoint on explicit user request. Only tags matching `fureq-workspace-v<major>.<minor>.<patch>` and the exact `FUREQWorkspace-win-x64.zip` asset are eligible. Download is opt-in, goes to a user-selected path, is size-bounded, and must match GitHub's SHA-256 asset digest before an atomic save. The app never extracts, launches, or replaces itself.

## Application result
Every async use case accepts CancellationToken and returns a typed `Result<T>` with `Success`, `Failure`, or `OutcomeUnknown`; include stable error code, safe user message, retryability and redacted diagnostic correlation ID. Do not retry a timed-out write unless idempotency/current remote state is checked.

## Pagination/cache
Paginate until next page is absent. Cache read-only metadata with ETag, fetched timestamp and expiry. Show stale/offline status. Never serve cached authorization as current permission.

## Git subprocess
One process runner uses ArgumentList, explicit cwd, async stdout/stderr, timeout, cancellation and exit code. Output parsers use porcelain/NUL formats where available. Command arguments and output are redacted before logging. Network operations use Git Credential Manager only. Git hooks are disabled for app-invoked operations. Pull is clean-tree, `origin/*`, fast-forward-only; push refuses protected branches and checks account identity first.

## Submodules
Build the dependency graph from committed gitlinks plus a tracked, clean `.gitmodules`. Show each path, FUREQ-DEVELOP repository, pinned SHA, current SHA and initialization state. Initialization proceeds one validated level at a time, uses the recorded SHA and never uses `--remote`. LFS smudge and hooks are disabled. Existing initialized submodules at a different SHA are reported in an update preview; they are not changed by initialization.

## Workspace setup
Versioned JSON maps the 14 default repositories to relative paths. Modes compute and display a dependency closure before execution. Revalidate plan identity/path/origin at execution, clone into staging, validate default branch and remote commit, initialize only pinned submodules, then promote to a vacant target. Persist the plan and each item's status locally for resume. Limit top-level clone concurrency to three. Development LFS mode skips object downloads; other modes require a future estimate and explicit path/budget selection implementation.

## Markdown documents
Enumerate and search `.md` files beneath the selected local repository only, excluding `.git`, dependency/build directories and reparse points. Enforce 2 MiB per document, 50 MiB aggregate scan and 5,000 result/file limits. Render no HTML or executable embedded content; the initial UI displays Markdown source. Save validates a relative `.md` path, confirms the target, writes atomically, then exposes resulting Git status for diff review.

## Dependency graph and cross-team requests
Submodule edges come from committed gitlinks and are reported with their pinned/current SHA and initialization state. Declared product edges are read separately from the optional `.fureq/dependencies.json` version 1 manifest (maximum 64 KiB / 500 unique repositories); accepted kinds are `sdk`, `module`, `tool`, and `api`, with optional SDK version, API compatibility string, and FUREQ-DEVELOP GitHub Release URL. GitHub Issue requests are confirmed before creation and may include an optional related FUREQ-DEVELOP Issue URL. GitHub remains the record of truth; dependency declarations do not mutate Gitlinks or perform updates.

## File and path
Target paths derive from approved mapping plus validated overrides. Reject path traversal, root escape, reserved Windows names and reparse-point escapes. Verify remote canonical URL/repository ID before reusing a clone.
