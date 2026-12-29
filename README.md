# NIMBLE-PC by Stevesoft
**Windows Without the Weight.**

A free Windows 11 x64 utility in development. The current prototype reads basic PC information and previews sample changes in memory. It cannot optimize Windows yet.

See [product goals](PROJECT_BIBLE.md), [roadmap](ROADMAP.md) and [development status](DEVELOPMENT_STATUS.md). Source availability is planned under noncommercial terms pending owner review. The [proposal](NONCOMMERCIAL_PROPOSAL.md) grants no permissions.

## Build on Windows 11 x64 with the .NET 10 SDK
Double-click Preview.cmd to build, check and open the preview. Use Preview.cmd --check for checks alone. Alternatively run these commands from the repository root.

    dotnet build Nimble.slnx -c Release
    dotnet run --project tests/Nimble.Checks -c Release --no-build
    dotnet run --project src/Nimble.Desktop -c Release --no-build

For the local SDK substitute .\.tools\dotnet.exe for dotnet.


## Read-only diagnostics
Open **Your PC > PC checks and performance**. Review hardware, physical drive health, feature package hints and selected management indicators. Choose **Measure for 5 seconds** twice under similar conditions to compare system CPU and memory use. The first and latest samples stay in memory. This is a snapshot of activity, not a performance score.

Drive health comes from Windows MSFT_PhysicalDisk. The list uses display order, not Windows disk IDs. Free space refers to the Windows volume. Unknowns remain unverified. No policy check authorizes changes.

## Trying undo
In Simple mode the raised mint button previews keeping two fictional apps closed at startup. Undo preview restores both. In Advanced you can choose either app and undo them separately. Closing the window discards demo state. Only the automated recovery tests write simulated backups, inside a temporary fixture folder.
