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

## Read-only startup inventory
Choose **Advanced**, then expand **Your PC > Startup apps**. Reopen it to refresh. It lists names from current-user and machine Run keys, the 32-bit machine Run view, sign-in policy Run keys and both local Startup folders. Each row identifies its source. The account and policy labels indicate where an entry was found, not verified authorship.

These are registrations, not necessarily active or unique apps. Disabled entries can appear. This view excludes RunOnce, packaged startup tasks, scheduled tasks and services. It does not inspect launch commands, resolve shortcuts, verify publishers, change startup settings or recommend disabling anything. Names remain in memory. Each location is limited to 100 rows, and inaccessible locations are reported. The large button still affects only Music and Chat samples.

## Recovery checks
The desktop preview uses memory only. The test suite uses temporary current-user folders for simulated journals and exits child processes mid-transaction to test restart behavior. Run Preview.cmd --check for the offline checks. See DEVELOPMENT_STATUS.md for the optional live diagnostics test.
