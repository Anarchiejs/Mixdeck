# Screenshots

The README shows the five images in this folder: `flyout.png`, `mixer.png`, `rules.png`, `settings.png`, `about.png`. They were taken on Windows 11 in demo mode, in English, with an empty data folder, so they hold no user name, machine name or personal audio-device name.

To take them again, start each view in demo mode with a clean data folder and the language set to English, then capture the window:

```powershell
$env:MIXDECK_DATA_DIR = "$env:TEMP\mixdeck-demo"
New-Item -ItemType Directory -Force $env:MIXDECK_DATA_DIR | Out-Null
'{ "schemaVersion": 1, "language": "en-US", "theme": "Dark" }' | Set-Content "$env:MIXDECK_DATA_DIR\settings.json"
dotnet run --project src/Mixdeck.App -c Release -- --demo --flyout
dotnet run --project src/Mixdeck.App -c Release -- --demo --page=Mixer
dotnet run --project src/Mixdeck.App -c Release -- --demo --page=Rules
dotnet run --project src/Mixdeck.App -c Release -- --demo --page=Settings
dotnet run --project src/Mixdeck.App -c Release -- --demo --page=About
```

In demo mode the status pill reads "Demo (simulated)" instead of "Connected".
