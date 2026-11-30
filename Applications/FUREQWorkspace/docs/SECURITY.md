# Security

## Threat assumptions
All organization repositories and Projects are Public. Repository Markdown, Git config, hooks, filters, submodules, manifests, issue content, links and downloaded tools are untrusted. Public does not grant permission to modify and does not imply an open-source license.

## Authentication
- Guest mode for public discovery/clone/read.
- GitHub App user Device Flow for API actions. Request `offline_access` so GitHub returns expiring tokens and a refresh token; store the pair in Windows Credential Manager. Never put them in SQLite, JSON files, environment variables, command arguments or logs.
- Device verification URLs are accepted only when they are HTTPS `github.com/login/device`. The public Client ID identifies the registered App and is not a secret; the App private key is never shipped in the desktop app.
- Authenticated repository results are constrained by the intersection of the user's access and the GitHub App's installed permissions/repository selection. Team results are filtered to FUREQ-DEVELOP.
- Git HTTPS credential is managed separately by Git Credential Manager. Detect username/account mismatch before a write.
- Network Git commands explicitly clear configured credential helpers and invoke Git Credential Manager. The app reads only the returned username for account comparison; it never logs or stores the returned credential.
- App installation permissions are the intersection of app grant and signed-in user's GitHub permissions. No PAT prompts, copied CLI token, private key or client secret in the app.

## Least privilege
Proposed app grants: repository metadata/content, issues and pull requests read/write; organization members read; organization projects read/write. No repository administration, Actions, billing, member write, permission changes or owner operations. Install only to the initial 14 repos. Validate these permission names in the registration UI before installation.

## Git and files
Use ArgumentList, no shell interpolation, HTTPS URL allowlist for `github.com/FUREQ-DEVELOP`, path canonicalization and reparse-point checks. Never run hooks, arbitrary scripts, downloaded tools or project configuration automatically. Disable hooks for Git operations. Do not overwrite non-empty/unrecognized folders. Refuse pull when dirty, conflicted, detached, without an `origin/*` upstream, or when the remote is unexpected. Pull is fast-forward-only; push refuses `main`/`master`, force-push is unavailable, and commit only uses user-staged changes. Confirm each write in the UI.

Submodule graph reads committed gitlinks and requires `.gitmodules` to be tracked and clean. Validate every URL and path before initialization, then initialize one level at a time so nested URLs are checked before deeper clones. Verify existing local submodule URL overrides against the allowlist, use only recorded gitlink SHAs, and never run `--remote`. Disable hooks/LFS smudge, isolate global/system Git configuration and use an empty template directory. Existing initialized modules are not moved to a different SHA by initialization; mismatches appear as a preview. Non-empty non-repository targets, reparse-point escapes, cycles, malformed graphs, and excessive depth/count are rejected.

Workspace setup writes only after an explicit plan confirmation. Clone into a plan-specific staging sibling, validate origin/default-branch commit, recursively validate pinned submodules, then move to the target only if it remains vacant. Use at most three parallel top-level clones. Never overwrite non-empty targets; retain successful repositories and per-item progress on cancellation. Development mode skips LFS downloads. Other LFS modes remain blocked until estimate and path-selection checks are implemented.

Issues, pull requests, and Organization Projects are read with the signed-in App user token and remain constrained by GitHub's permission checks. Issue creation and adding an Issue to a Project each require explicit UI confirmation. Do not retry an API write after timeout; report uncertain outcome and ask the user to inspect GitHub first. Bound API response sizes and paginate with a fixed maximum.

The PHASE 09 ZIP is a local trial artifact, not a formal release. It contains no token or private key and is not uploaded by the publish script. Run it first under a clean Windows account before wider distribution.

Markdown documents are read and written only inside the selected local Git repository. Only `.md` files are listed/searched; `.git`, build/dependency directories and reparse points are skipped. Bound individual documents to 2 MiB, total search/list size to 50 MiB and result count to 5,000. Show source text without executing HTML, scripts, remote images, or embedded content. Save requires a path-specific confirmation and atomic local replacement; Git remains the change/diff review surface.

Common tools are discovered only from strict version 1 manifests under `Tools/` in the selected DevelopmentTools checkout. Only in-checkout `.exe` entry points are supported; scripts, shell commands, unknown manifest fields, reparse-point paths, and out-of-checkout executables are rejected. Show executable, arguments, timeout and side-effect classification and require confirmation before each launch. Pass only system path/temp variables to the child and discard its output, with a bounded wait for inherited output handles. Current checkout has no tool manifests, so nothing can be launched yet.

Dependency declarations are untrusted local repository data. Read only the fixed `.fureq/dependencies.json` path, enforce size/count limits and strict versioned fields, restrict repository names and Release URLs to FUREQ-DEVELOP, and never execute declarations. Related Issue URLs in requests are validated before inclusion; Issue creation still requires confirmation.

Actions, artifact and release metadata is fetched only for a validated public FUREQ-DEVELOP repository. Remote text is displayed as plain text; artifacts and assets are not downloaded or opened. Tray notification text is length-limited. Refresh is user initiated to avoid background API polling.

## Product updates
Update metadata is read from the public DevelopmentTools Release API only after the user requests a check. Accept only the exact product tag prefix, asset name, and HTTPS GitHub Release URL. Cap the ZIP size at 1 GiB. Download only after confirmation and a save-path choice, write to a temporary sibling file, compare byte count and SHA-256 with GitHub's asset digest, then move into a previously unused destination. On failure remove the temporary file. Never extract, launch, or replace app files automatically; display the digest and manual replacement guidance.

## Logs/database
No tokens, authorization headers, credential output, complete private paths unless needed, or unnecessary source/issue content in logs. Local DB holds only settings, worktree inventory, cache and resumable setup state. Define bounded retention before Phase 02. Do not commit live DBs.

## Public-content rule
Do not write confidential or personal information, licensed assets without redistribution rights, or credentials. Do not modify repository visibility, team access, branch protections or existing GitHub configuration from the app. Secret leakage response and history rewrite require owner action.
