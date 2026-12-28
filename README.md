# MazloExecutor

Windows Forms application targeting .NET 8 for Windows.

## Open the project

Open `MazloExecutor.slnx` in Visual Studio 2022 or later with the .NET desktop development workload installed.

## Build and publish

The project references `QuorumAPI.dll`, which is not included in this repository. Obtain a copy you are permitted to use and place it at `lib\QuorumAPI.dll` before building. It is ignored by Git; do not commit or redistribute it unless you have permission. Without it, builds fail and the app cannot start.

Publishing makes a framework-dependent single-file Windows x64 EXE. It excludes the .NET runtime to keep the file smaller, so the recipient must install the .NET 8 Desktop Runtime for Windows x64. From the project directory, run:

```powershell
dotnet publish .\MazloExecutor.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o .\publish
```

Give the recipient `publish\MazloExecutor.exe`. The app manifest requests administrator permission, so Windows displays a UAC prompt at launch. See `MazloExecutor_Publish_Instructions.txt` for details.
