# ADB Browser Manager prototype

A Windows profile manager that launches the pinned Chromium build with a separate local `--user-data-dir` for each profile.

Build with the .NET 8 SDK on Windows using `dotnet publish src/manager/ADB.Browser.Manager.csproj -c Release -r win-x64 --self-contained true`.

Data locations:
- `%LOCALAPPDATA%\ADB Browser\profiles.json`
- `%LOCALAPPDATA%\ADB Browser\profiles\<profile-id>\`
- `%LOCALAPPDATA%\ADB Browser\manager-settings.json`

This is an initial functional profile-manager prototype, not the final custom Chromium browser shell. Chromium currently supplies the tab strip and address bar. The next stage is to integrate profile management into Chromium native UI and apply ADB branding and localization to Chromium resources.
