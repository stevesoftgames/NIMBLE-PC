# NIMBLE-PC development
Read PROJECT_BIBLE.md, ROADMAP.md and DEVELOPMENT_STATUS.md before work. Preserve user edits. Keep milestones small and commit locally with descriptive messages after testing. Record commands, outcomes, risks and next steps in DEVELOPMENT_STATUS.md. Never push, publish or change licensing without explicit owner approval.

Use C# and .NET 10 LTS, native WPF and Windows 11 x64. Keep the desktop unprivileged, diagnostics read-only and core logic independent of Windows. No backend, telemetry, ads, paid gates, accounts or required services. Use plain language and accessible controls.

Never change host Windows settings during development. Use in-memory fakes, isolated test directories and disposable VMs. Never disable antivirus, firewall, security updates, essential services or drivers. Never automatically delete personal files, clean the registry or simulate memory gains.

Follow the safety contract in PROJECT_BIBLE.md. Block uncertain eligibility and policy states. Require explicit higher-risk consent. Require verified backups, transactional rollback and restore tests before enabling any real change. Test failures as well as success. Keep previews unmistakable and separate from live execution.
