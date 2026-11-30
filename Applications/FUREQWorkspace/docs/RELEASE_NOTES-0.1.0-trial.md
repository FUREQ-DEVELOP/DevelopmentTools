# FUREQ Workspace 0.1.0-trial

This is an internal trial build for FUREQ-DEVELOP. It is not a formal public release. The package is an unsigned, self-contained Windows x64 ZIP. Do not distribute it as a production-ready release.

## Included

- Public FUREQ-DEVELOP repository and team discovery, including Device Flow sign-in.
- Local workspace profiles and setup plans, Git operations, and Submodule inspection.
- Issue, Pull Request, and Organization Projects views.
- Local Markdown and asset/LFS pointer inventory, tool manifests, and dependency views.
- Public Actions/Release activity and verified product ZIP download support.
- Japanese user/admin guides; the SHA-256 sidecar is generated alongside the ZIP.

## Before wider distribution

- Complete clean Windows account first-run/sign-in/sign-out verification.
- Complete role-based UI, keyboard-only, high-DPI, and high-contrast review.
- Complete the live 14-repository setup pilot. Setup intentionally skips LFS payloads.
- Review the final version, exact Release asset name, ZIP SHA-256, and Release notes.

## Known limits

- No formal GitHub Release has been published; the product update check may find no matching release.
- The app never silently extracts, runs, or replaces itself during an update.
- Workspace Setup intentionally skips all LFS payloads; the user cannot select an LFS download mode.
- GitHub notification inbox polling, background polling, and an installer are not included.
- The app can only perform GitHub writes permitted to the signed-in user and explicitly confirmed in the UI.
