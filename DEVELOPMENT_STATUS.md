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
