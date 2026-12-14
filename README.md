This is a Unity plugin which implements the Apex API.

Communication to the Apex Server uses REST https JSON requests which follow the xAPI Standard.

xAPI Spec: https://github.com/adlnet/xAPI-Spec

Documentation here: https://docs.pixovr.com/ApexSDK-Unity/

Please make sure to run setup at the start of a new project. Setup can be found in the menu under PixoVR > Setup.

## SDK source hash

`ApexUtils.SDKSourceHash` is a SHA-256 of every `.cs` and `.asmdef` file under `Runtime/` (excluding the generated files). It is sent as `sdk_source_hash` with every xAPI statement, so you can tell whether two builds contain identical SDK code regardless of the version number.

The value lives in `Runtime/SDK/ApexSourceHashGenerated.cs`. When the package is embedded or local, the Unity editor regenerates it after every script reload. When editing outside Unity, run `python3 "Tools~/source_hash.py" --write` before committing; the `Validate SDK source hash` workflow fails if it is stale.

## Debug logging

At runtime the SDK does not write to the Unity console by default (editor-only build and setup tooling still reports its own problems). Its diagnostic warnings and errors (failed requests, missing login, invalid session event data, websocket failures, file I/O errors and so on) go through `ApexLog`, whose methods are marked `[Conditional("PIXOVR_APEX_DEBUG")]`: unless that symbol is defined, the compiler removes the calls and their arguments entirely.

To turn them on while debugging, add `PIXOVR_APEX_DEBUG` to **Project Settings > Player > Other Settings > Scripting Define Symbols** for the target platform. Leave it out of release builds.

Failures are still reported to your code through the `failure` callbacks whether or not the symbol is defined.
