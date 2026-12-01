# Changelog

<!--
All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).
-->

### [1.0.0] - 2022-05-31
 - This is the first release of *com.pixovr.apexunitysdk*.

### [1.0.1] - 2022-06-03
 - Updates the Newtonsoft.Json dependency to the latest version and rebuilt TinCan.Net along side it.
 - Make changes to the Sample to fix UI orientation.
 - Added new changes to the README to reflect info for building with various versions of Unity.

### [1.0.2] - 2022-06-04
 - Added **SendSessionEvent** to allow sending events during a session.
 - Updated documentation for **SendSessionEvent**.
 - Added static properties to ApexSystem.

### [1.0.3] - 2022-06-07
 - Created Extension which simplifies adding extension data for xAPI.
 - Added Context Extension parameter to **JoinSession**.
 - Added Result and Context Extension parameters to **CompleteSession**.
 - Added the missing Statement to **SendSessionEvent**.
 - Changed the platform variable to reflect the actual platform.
 - Added deviceId and deviceModel to any event within the statement context.

### [1.0.4] - 2022-06-08
 - Exception catching for Extension.
 - Fixed incorrect IRIs within **JoinSession**, **SendEvent** and **CompleteSession**.
 - Fixed incorrect IRIs within the Sample provided.
 - Added documentation to point to xAPI spec and TinCan.NET documentation.

### [1.0.5] - 2022-07-19
 - Removed custom event name being passed into the SendSessionEvent function.
 - Added support to create an Extension from a jobject.
 - Merge any existing extensions from the SendSessionEvent context.

### [1.0.6] - 2022-11-28
 - Adds error checking to ensure an instance is created if there is not an existing instance.

### [1.0.7] - 2023-02-17
 - Determine LessonStatus is passed or failed based on the reported result success instead of result completion.

### [1.1.0] - 2023-04-13
 - Adds Pin SSO, to use on https://apex.pixovr.com/authenticate.
 - Makes sure that the module version matches the required pattern.
 
### [1.1.1] - 2023-04-14
 - Wraps the Ping call with an exception to handle when there is no connection.
 - Adds SendSimpleSessionEvent to allow sending a custom session event simply.
 - Adds a constructor to Extension to accept a Dictionary<string, string>.
 - Sets the execution order of the ApexSystem to -50 to execute before other scripts.

 ### [1.1.2] - 2023-05-08
 - Added module access check on user login.
 - Added passing score to logged in user property on successful login.

 ### [1.1.3] - 2023-06-07
 - Added logic to calculate the scaled score when scaled score is invalid, or set to 0 when the score is not 0.
 - Added the SDK version to the context extension when event API calls are made.
 - Removed the need for a password when using One-Time Login codes.
 - Fixed the Sample project for the package.
 - Added the minimum passing score in sample project 'Current User' display.
 - Added example of the Request Authorization Pin functionality to the sample project.

  ### [1.2.0] - 2024-01-11
 - Added the ability to change what platform server an application points to at runtime, through the **ChangePlatformServer** function.
 - Separates the Login and User Module Access Verification steps to allow a Login to happen on its own.
 - Added **CheckModuleAccess** which verifies the users access to a given module.
 - Added **GetCurrentUserModules** and **GetUserModules** which returns all of the module id's that the user can access.

 ### [1.4.0] - 2024-06-21
 - Fixes a bug with **PlatformTargetServer** when playing in editor, it would reset the value back to the first selectable value.
 - Adds **GetAuthenticationToken** to get any authentication token that is passed in via **OpenURL** call to open the application.
 - Adds **LoginWithToken** to allow login with an authentication token.
 - Adds **ReturnToHub** to return the user to either the Hub Application or Training Academy depending on the endpoint.
 - Adds **GetModulesList** to get a list of all modules accessible to the users organization.

 ### [1.4.1] - 2024-08-02
 - Fixes a bug that could allow developers to not check for user's ability to access a module before starting a session.
 
 ### [1.4.2] - 2024-08-23
 - Implements functionality from ManageXR to integrate with the device management platform.
 - Adds a custom AndroidManifest XML that implements the basics permissions for ManageXR.

 ### [1.5.3] - 2025-01-24
 - Removes **ReturnToHub** and replaces it with **ExitApplication**.
 - Adds the **ReturnTarget** property. This value is read in when another application launches the current application. Can also be set to allow **ExitApplication** to launch another application.
 - **ExitApplication** will also now exit the application back to the headset's dashboard when no return target is provided.
 - Adds **optionalParameter** to allow entirely custom strings of data to be sent to another application.
 - Fixes the issue that occurs when launching between Unity and Unreal Engine applications and the application didn't completely quit.

 ### [1.5.4] - 2025-02-03
 - Ensures all data is captured when deeplinking after changes to deeplink url from HubApp.
 - Adds a custom AAR to ensure required permissions are added build.

 ### [1.6.0] - 2025-03-07
 - Adds support for Windows.
 - Add launguage support when fetching modules for a user.

 ### [1.6.1] - 2025-03-07
 - Fixes a dependency issue for versions of unity older than 6000.
 - Remove the outdated Samples to prevent crashing on launch of the Unity Editor.

 ### [1.6.5] - 2025-06-16
 - A users Organization info now contains the Logo url, primary and secondary hex colors.
 - Changes the AndroidManifest.xml's default entry point to use the UnityPlayerGameActivity as UnityPlayerActivity was deprecated in 6000.
 - Fixes an issue when the user launched the app with another app but does not have proper access to that module.


 ### [1.6.6] - 2025-06-17
 - Fix to the file names used for the Setup script.

 ### [1.6.7] - 2025-11-03
 - Added more logging.
 - Aligned variable usage to prevent errors.
 - Removes use of old API url.

### [1.9.1] - 2026-09-14
 - Converts remaining event-based ApexSystem APIs to success/failure callbacks.
 - Removes obsolete UnityEvent-based login, user, module, authorization-code, Quick ID user, and assisted-login events and all unused event classes from ApexEvents.cs.
 - **GetUserMetricsForCurrentUsersOrg** success callback is now `Action<HttpResponseMessage, UserMetricsResponse>` to match the rest of the SDK.

### [2.0.0] - 2026-09-14
 - Adds the vendor-neutral analytics provider abstraction with **IApexAnalyticsProvider**, **ApexAnalytics**, **ApexTrackedObject**, and **ApexAnalyticsSettings**.
 - Adds analytics hooks for ApexSystem login, session, event, completion, pause, and quit lifecycle points.
 - **QuickIDLogin** now completes like the other login paths: sets `CurrentUser`, runs the module-access check, and fires analytics identification.
 - Rolls the 1.9.1 callback conversion and event removals into the 2.0 breaking release.
 - Adds the built-in PixoVR compact telemetry provider, configurable sinks, pose sampling, and module-facing analytics components.
 - Adds pluggable gaze sources, a head gaze source, and an isolated OpenXR eye-gaze source stub.

### [Unreleased]
 - Added **ApexUtils.SDKSourceHash**, a SHA-256 of the SDK Runtime sources, sent as `sdkSourceHash` in the session's join data alongside `sdkVersion`. It changes whenever ApexSystem or any code it compiles against changes, independent of the package version.
 - The editor regenerates the hash automatically when the package is embedded or local. Outside Unity, run `python3 "Tools~/source_hash.py" --write`. CI fails if the committed hash is stale.
 - **The SDK runs on apex-sdk-core.** Every platform call, the session heartbeat and telemetry now run in the native apex-sdk-core library (v0.2.0; Windows x64 and Android arm64 binaries in `Plugins/`), shared with the Unreal plugin. C# makes no network calls. Minimum Unity version: 2021.3 LTS.
 - Breaking: success and failure callbacks receive an **ApexResponse** (error, HTTP status, message) in place of `HttpResponseMessage`.
 - Breaking: session calls take JSON data instead of xAPI statements (the platform still receives xAPI statements by default, see below). **JoinSession**`(scenarioId, sessionData)` sends the scenario, module and device details; **SendSessionEvent**`(action, targetObject, eventData)` replaces `SendSimpleSessionEvent` and the `Statement` overload; **CompleteSession**`(sessionData, resultData)` sends the score and result. `*WithRawData` variants send module-defined bytes. TinCan.NET and the xAPI types are removed.
 - Breaking: removed `GetUser`/`GetCurrentUser` (the platform deprecated the endpoint; the user comes with the login), the reporting queries (`GetUserMetricsForCurrentUsersOrg`, `GetDevicesForOrg`, `GetSesssionHistory`), `ApexAPIHandler` and `OnPlatformResponse`.
 - Breaking: models expose properties instead of public fields; the module list uses the core's schema (`Module.Name`, `IconUrl`, `Distributor`, `Languages`, `Player`, `Versions[].Platforms` as names); `PlatformPlayer` and its downloads use PascalCase; enums are renamed `EPlatformServer`, `EAPIPlatformServer`, `EWebPlatformServer`, `ETelemetrySinkType` with UPPER_CASE values; endpoint constants are `k`-prefixed.
 - The PixoVR telemetry provider forwards to the core, which builds and sends the packets (same format; the scenario now travels in the join data, linked through `r`). The HTTP sink is sent by the core; log and file sinks still write in C#.
 - Added **Logout**, **SessionId**, **CoreVersion**, **IsCoreAvailable** and a settable **DeviceSerialNumber** (ManageXR's serial reaches the core when it arrives).
 - Fixed: login success callbacks ran twice when the module-access check was on; they now run once, after the check.
 - Fixed: desktop launch arguments (`-pixotoken value`) were read with empty names, and **OpenApplication** refused every non-empty path.
 - Added **GetModulesPage**`(platformName, pageIndex, pageSize, lifecycles, sortOrder, refresh)`: the first call fetches the module list once, later pages, filters and sort orders reuse it until logout, the next login, **GetModulesList** or `refresh`. Sort by platform order, name, ID or newest version (**EModuleSortOrder**).
 - Added module version lifecycles: **ModuleVersion.Lifecycle** (`Id`, `Name`, `Stage`) and the **EModuleLifecycle** flags `RELEASED`, `DEVELOPMENT`, `QA`, `UAT` and `OTHER` (any other lifecycle name). Pages return `RELEASED` unless asked for more; Archived versions are never returned. **OrgModuleDownload** carries the lifecycle name in `Status` and the flag in `Lifecycle`.
 - **GetModulesList** leaves out Archived versions and modules with no version for the platform.
 - Added **Send xAPI Session Events** (Project Settings > PixoVR) and **ApexSystem.SendXapiSessionEvents**, **on by default**: sessions send the xAPI statements the 1.x SDK sent (built by the core, without TinCan), until the platform's new session route is live. Turn it off to send the module's data in the new format. **SendSessionStatement**`(JObject)` sends a module-built statement, as `SendSessionEvent(Statement)` did.
 - Added the Quick Start sample (Package Manager > Samples).
 - Code style: the package follows the company style in AGENTS.md, checked in CI by `Tools~/StyleCheck`. Serialized fields were renamed with `FormerlySerializedAs`, so scenes and assets keep their values.
 - Fixed: on Android with GameActivity (the default entry point since Unity 6) the native core failed to load ("dlopen failed: library libapex_core.so not found"), so every platform call failed. `System.loadLibrary` now runs inside a Java `Runnable`, so it searches the app's libraries.
