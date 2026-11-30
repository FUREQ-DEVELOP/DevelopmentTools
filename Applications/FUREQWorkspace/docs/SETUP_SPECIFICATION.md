# Full Workspace Setup

## Default 14 repositories and paths
| Category | Repository | Target relative path |
|---|---|---|
| Organization | `.github` | `Organization/.github` |
| Organization | `.github-private` | `Organization/.github-private` |
| Shared | `DevelopmentDocs` | `Shared/DevelopmentDocs` |
| Shared | `DevelopmentTools` | `Shared/DevelopmentTools` |
| Rendering | `RenderingLibrary` | `Rendering/RenderingLibrary` |
| Rendering | `RenderingWorkspace` | `Rendering/RenderingWorkspace` |
| Engine | `GameEngine` | `Engine/GameEngine` |
| Engine | `EngineEditor` | `Engine/EngineEditor` |
| Engine | `EngineHub` | `Engine/EngineHub` |
| Engine | `EngineWorkspace` | `Engine/EngineWorkspace` |
| Game | `Game-001` | `Games/Game-001/Game-001` |
| Game | `Game-001-Code` | `Games/Game-001/Game-001-Code` |
| Game | `Game-001-Art` | `Games/Game-001/Game-001-Art` |
| Game | `Game-001-Design` | `Games/Game-001/Game-001-Design` |

Store mapping in versioned JSON schema, not source absolute paths. Allow flat layout and user overrides. `Site` is an additional candidate only.

## Modes
- Full: 14 defaults.
- Rendering: RenderingWorkspace, RenderingLibrary, DevelopmentTools, DevelopmentDocs.
- Engine: EngineWorkspace, GameEngine, EngineEditor, EngineHub, DevelopmentTools, DevelopmentDocs, RenderingLibrary.
- Game: Game-001, Game-001-Code, Game-001-Art, Game-001-Design, GameEngine, RenderingLibrary, DevelopmentTools, DevelopmentDocs.
- Shared Services: DevelopmentTools, DevelopmentDocs, `.github`, `.github-private`.
- Role-based: necessary shared repos plus role repository; dependency closure shown before run.
- Custom: explicit selection with dependencies shown and overrideable.

## Planning/execution
1. Read-only diagnostics, repository listing, disk check, path scan, remote/identity detection, `.gitmodules` dependency graph and tooling.
2. Show Setup Plan with unique id, repo id/url/branch/path, existing state, dependencies, a notice that LFS payloads are skipped, warnings/blockers and actions. Revalidate before execution.
3. Confirm, create no more than three top-level clones concurrently. Serialize worktree-specific operations. Initialize submodules recursively with bounded jobs and LFS smudge disabled.
4. Validate origin, branch/commit, gitlinks, nested modules, and preserve all successful items. Save resumable state after every item.
5. Report success, partial success, skipped, blocked and failure with next action.

## Existing folders/repositories
- If exact repository id/url and valid worktree are found, offer Reuse; do not clone over it.
- If directory is non-empty or remote identity differs, block and ask user to pick another path or explicitly register an existing repository.
- Do not reset, clean, stash, checkout, pull or update nested gitlinks during discovery.
- Clone to an app-created staging directory and promote only after validation. Cancel leaves completed repos intact and records resumable items.

## LFS
- LFS payloads are not used or downloaded by Workspace Setup. Git LFS smudge remains disabled during clones and submodule initialization.
- The setup UI has no LFS mode selector. Plans use the existing `Development` enum value for persisted-plan compatibility and clearly report that no LFS data will be retrieved.
- The asset inventory may identify local LFS pointer files and their declared sizes, but never downloads their objects.
