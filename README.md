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

