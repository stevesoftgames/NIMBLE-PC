# Development roadmap
Each milestone needs a Release build, relevant isolated tests, a status update and a local commit. Keep production changes disabled until recovery and individual module gates pass.

1. **Foundation** — establish product and contributor rules, license proposal, solution, native shell, initial read-only inventory, simulated plan and undo, automated checks.
2. **Readiness** — complete hardware, Windows client, feature and policy probes. Add unavailable and managed-state fixtures, storage health, accessibility, DPI and theme checks. Establish repeatable baseline measurements.
3. **Recovery** — model typed snapshots, durable transaction logs, consent, conflict detection, per-item and full restore. Inject failures and crashes against disposable state. Validate recovery before introducing live adapters.
4. **First module** — preview startup entries with ownership and dependency checks. Test an opt-in reversible change and rollback only in a disposable Windows 11 VM.
5. **Workload and storage** — add background app controls, measured CPU and memory improvements, conservative services review, optional app removal and temporary file previews. Test each separately with restore and exclusion cases.
6. **Preferences** — add privacy, promotional content, Widgets, optional Copilot and Recall, visual effects, power, battery and gaming modules. Check editions, feature presence, policy and higher-risk consent per module.
7. **Validation** — integrate Simple defaults and Advanced selection, benchmarks and restore history. Test upgrades, interrupted operations, security boundaries, enterprise restrictions, accessibility and idle cost across supported Windows 11 builds.
8. **Distribution** — secure owner approval for source terms and publishing. Prepare and test signed x64 installer, upgrade, uninstall and recovery. Publish only with explicit authorization.
9. **ARM64** — produce native builds and repeat platform, recovery, performance and installer validation on ARM hardware.

## Milestone checkpoints
- Phases 1 and 2 delivered the preview and initial read-only diagnostics. Broader policy, accessibility and hardware coverage remains in validation.
- Phase 3 passed isolated recovery hardening checks. The durable store is a fixture for fictional settings only.
- Phase 4 now lists common startup registrations in Advanced. Ownership, dependencies, enabled state and disposable VM trials remain open.
