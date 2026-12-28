# MazloExecutor

Windows Forms application targeting .NET 8 for Windows.

## Open the project

Open `MazloExecutor.slnx` in Visual Studio 2022 or later with the .NET desktop development workload installed.

## Build and publish

The project references `QuorumAPI.dll`, which is not included in this repository. It must be available at the path in `MazloExecutor.csproj` to build. Do not commit or redistribute it unless you have permission.

The project is configured for a self-contained, single-file Windows x64 publish. From the project directory, run:

```powershell
dotnet publish .\MazloExecutor.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -o .\publish
```

Give the recipient `publish\MazloExecutor.exe`. The app manifest requests administrator permission, so Windows displays a UAC prompt at launch. See `MazloExecutor_Publish_Instructions.txt` for details.
