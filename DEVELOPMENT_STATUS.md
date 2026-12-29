# Development status
Phase 1 complete. Initial repository contained README.md and .gitignore. Added product specification, roadmap, development rules and a proposed commercial-use policy. Owner review pending. No publication authorized.

Build environment uses a repository-local, SHA-512 verified .NET 10.0.405 x64 SDK under ignored .tools. No system SDK was present.

## Phase 1 results
- Native WPF x64 shell, theme and mode controls, Windows client gate, read-only edition, build, CPU, installed RAM and system drive free space.
- Nimble.Core handles fictional startup settings only. A single immutable state swap and in-memory backup support one undo. No durable recovery or live operations.
- Preview.cmd --check passed offline in Release with zero warnings and errors. All 16 initial state and selection combinations passed. Unshown WPF layout and control checks passed including empty selection and undo. Host compatibility check returned true. Visual, DPI and accessibility inspection remains pending.
- Preview.cmd uses process-local build paths because the sandbox blocked default NuGet configuration. Shared compilation is disabled for this script to avoid compiler server delays.

## Next
Phase 2 readiness probes, managed and unknown cases, storage health and UI validation. Keep real changes disabled. No installer or release yet.

## Phase 2 results
- Added local hardware, graphics and storage queries, usable RAM fallback, Widgets and Copilot package hints, domain membership and selected user, computer and device policy indicators. Checks cover background apps, Widgets, Copilot, Recall and promotions. Coverage is partial. Package presence does not prove usability. No execution permission can result.
- Five one-second intervals use system CPU time deltas and six physical memory readings. Invalid data, multiple CPU groups and long interruptions return unavailable. No background sampler. Original Stevesoft wordmark and symbol are embedded resources.
- Preview.cmd --check passed Release with zero warnings or errors. Optional test executable switches --probe and --render exercise live read-only providers, repeated WPF samples and local theme previews respectively. Run after build using .tools\dotnet.exe tests\Nimble.Checks\bin\Release\net10.0-windows\win-x64\Nimble.Checks.dll with the desired switch.
- Confirmed sandbox denial fallback and successful host reads for graphics, computer and two drives. Both WPF samples passed. Reviewed both themes offscreen. Physical high-DPI, assistive technology and managed fleet validation remain open. No settings changed.
- Next up is isolated transaction recovery.

## Main action design
Replaced the rectangular preview action with a large raised mint button, press travel and keyboard focus ring. Preserved orange brand assets. Release build and check suite passed. Offscreen render confirms the full action and PC card fit at 830 x 810.
Added a custom scalable NIMBLE-PC wordmark using theme-aware WPF paths. Release checks and light-theme inspection passed.

## Phase 3 simulation milestone
The preview uses the recovery engine for fictional Music and Chat startup preferences. Simple has one-click full undo. Advanced also offers per-app undo. The desktop store is memory-only. No live write provider exists.

Preview.cmd --check and --render passed in Release with zero warnings or errors. The checks use a disposable fixture directory, flushed JSON files and a fresh store instance to simulate restarts. Verified consent for missing preferences, readback before changes, failed writes, reverse rollback, unattempted items, full and individual restore, conflicts, retry and invalid journals. Existing 16 selection cases and WPF checks passed.

Next work is Phase 3 hardening. Test actual child process termination in an isolated fixture, enforce journal schema and access restrictions, and validate concurrent updates before any real adapters. Phase 4 begins with a read-only startup inventory. No production recovery, installer or publication yet.

## Phase 3 complete for simulated settings
Preview.cmd --check passed in Release. Each apply, resume or undo owns an exclusive lease. The test store uses a private current-user Windows ACL, exclusive file handle, flushed replacements and versioned JSON with strict field checks, bounded reads and a SHA-256 corruption check. Invalid data blocks recovery and stays intact. Readback now verifies the attempted write count.

Separate child processes exit after a sample write during apply and individual undo. A new process context reopens the fixtures and repeats recovery. Tests cover access rules, competing handles, truncation, invalid journals and existing rollback cases. No durable data from real apps is stored. The digest does not authenticate a malicious writer. Physical power loss, live provider races and Windows changes remain outside this simulation. Future live adapters need separate VM validation.

## Phase 4 read-only milestone complete
Advanced > Your PC > Startup apps scans seven common sign-in sources asynchronously on expansion. The list uses names and source labels only and is independent of the fictional preview. No commands, arguments or shortcut targets are read. Duplicate registrations are preserved. Names are bounded and control characters filtered. Folder scans skip subdirectories, desktop.ini and reparse-point files. Disabled entries can appear. This is not exhaustive startup or dependency detection.

Preview.cmd --check passed in Release with zero warnings or errors. Tests include locked shortcut fixtures, denied and missing paths, long and misleading names, duplicate registrations, empty results and truncation. The --probe --render integration run passed with 15 registrations displayed in the WPF control, both drives readable, repeated baseline measurement and return to Simple mode. No startup names were logged. No Windows settings were changed.

Next work is read-only status, ownership and dependency evidence, with managed-device fixtures. Keep real actions disabled until independent VM testing, backups and consent gates are complete.
