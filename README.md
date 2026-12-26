<p align="center">
    <img src="docs/images/icon.png" width="96" alt="ConnectFlyout icon">
</p>

<h1 align="center">
    ConnectFlyout
</h1>

<p align="center">
    A Windows 11 tray app that controls Sony headphones from a native WinUI flyout.
</p>

<p align="center">
    <a href="https://apps.microsoft.com/detail/9NK3C5R2HK5Z">
        <img src="https://get.microsoft.com/images/en-us%20dark.svg" width="200" alt="Get it from Microsoft">
    </a>
</p>

| Headphones | WF-1000XM6 | WH-1000XM4 |
| :---: | :---: | :---: |
| ![The flyout's headphone list](docs/images/flyout-picker.png) | ![The WF-1000XM6 page in the flyout](docs/images/flyout-wf-1000xm6.png) | ![The WH-1000XM4 page in the flyout](docs/images/flyout-wh-1000xm4.png) |

## Tested & Supported headphones:

- WF-1000XM
- WH-1000XM4
- WH-1000XM5
- WH-XB900N

In theory, since we're using [sony-device-center](https://github.com/marconvcm/sony-device-center) from [marconvcm](https://github.com/marconvcm), the headphones supported there should work here. If not, open an issue and I'll investigate

## Keyboard Shortcuts

Switch noise modes from anywhere in Windows. Win+F10 is Noise canceling, Win+F11 Ambient sound, Win+F6 Noise control off and Win+F9 opens the flyout. Change or clear each one in Settings > Shortcuts. Two more start off: Play on this PC and Play on <the other device's name> move the audio between the connected devices on headphones that can switch. Each scene can have a shortcut too, in the Scenes section of that page or on the scene's own card in Settings > Scenes; scenes start without one. If the mode or scene is already on, the PC plays a short sound in the headphones.

## Renaming Headphones

Settings > Devices has a card per pair of headphones. Expand it to name them (shown in the app only; type a name and select Save, or clear the box and save to go back to the Windows name), set the equalizer, DSEE and the other sound options, turn Speak-to-Chat, Adaptive volume and Voice guidance on or off, set Auto power-off and the Connection mode, and use Disconnect app control, which lets another device, like the Sony app on a phone, control them. The Connect button in the card header asks Windows to connect the headphones while they're paired but not connected. Reorder headphones opens a page where you drag them into the order the flyout and this page use.

## Using The Sony App Too

The headphones let one app control them at a time. When the Sony app on your phone connects, they drop this app's link, and ConnectFlyout leaves them alone instead of taking them straight back. Open the flyout or press a shortcut and it takes control again; the phone app reconnects the next time you open it. Disconnect app control in Settings > Devices still hands them over until you select Reconnect.

## Scenes

Scenes are the buttons below Noise control in the flyout. Settings > Scenes shows one card per scene: expand it to change the name, pick an icon from a searchable list, set the noise control mode, ambient level and Focus on voice, hide it from the flyout, or delete it. The switch in the card header is on while the connected headphones are in that scene; turn it on to apply the scene, off to turn noise control off. Changes save as you make them. Add scene opens a page where you fill in a new one and Save or Cancel. Reset to defaults brings back Focus, Office and Aware. Reorder scenes opens a page where you drag them into the order the flyout shows.

## Flyout Controls

Settings > General > Flyout controls has a switch for each optional part of the flyout: the Ambient sound slider and Focus on voice, the scene buttons, the Playback section, and the Equalizer and DSEE rows. All are on by default. A part you turn off stays on its Settings page. Playback has no Settings page, so turn it off only if you don't switch devices from the flyout.

## Hiding The Tray Icon

Settings > General can hide the tray icon, always or until your headphones connect. The app keeps running. Opening ConnectFlyout from the Start menu while the icon is hidden opens Settings or the flyout, whichever you pick there, so you can always get back in.

## Installing

Install it from the [Microsoft Store](https://apps.microsoft.com/detail/9NK3C5R2HK5Z). That's the preferred way: the Store keeps it up to date for you.

> Rather not use the Store? The MSI installer is still supported. Grab it from the [Releases](https://github.com/artistro08/ConnectFlyout/releases) page. It installs just for you with no admin prompt.

## Building From Source

### Prerequisites

- Windows 11 22H2 or newer
- Visual Studio 2026 with these workloads and components:
  - Desktop development with C++ (plus the ARM64 build tools)
  - .NET desktop development
  - Windows App SDK C# and C++ templates

You can install Visual Studio with everything in one go:

```powershell
winget install --id Microsoft.VisualStudio.Community --exact --override "--wait --passive --add Microsoft.VisualStudio.Workload.NativeDesktop --add Microsoft.VisualStudio.Workload.ManagedDesktop --add Microsoft.VisualStudio.ComponentGroup.WindowsAppSDK.Cs --add Microsoft.VisualStudio.ComponentGroup.WindowsAppSDK.Cpp --add Microsoft.VisualStudio.Component.VC.Tools.ARM64 --add Microsoft.VisualStudio.Component.Windows11SDK.26100 --includeRecommended"
```

### Building

Build everything and run the tests:

```powershell
.\scripts\Build.ps1
```

XM4 tests are left out by default; add `-IncludeXm4` to run them.

To close a running copy cleanly first (it lets go of the headphones properly, which a killed process can't):

```powershell
.\src\ConnectFlyout.App\bin\x64\Debug\net10.0-windows10.0.26100.0\win-x64\ConnectFlyout.exe --quit
```

To test against real headphones, set their Bluetooth address first. The hardware tests are skipped without it:

```powershell
$env:SONY_TEST_XM6_ADDRESS = "AC:80:0A:12:34:56"
.\scripts\Build.ps1
```

### Packaging

1. Once, from an elevated PowerShell, create and trust the signing certificate:

    ```powershell
    .\scripts\New-DevCertificate.ps1
    ```

   The script also builds and runs the UI tests in `src\ConnectFlyout.App.UITests`. They load the app's real views on the view models' test fakes inside a WinUI window that opens for about twenty seconds, so they need a signed-in desktop session.

2. Build the signed MSIX packages only:

    ```powershell
    .\scripts\Build-Package.ps1
    ```

    Or build every release file (MSIX and MSI, x64 and ARM64, plus the certificate) into `artifacts\release`:

    ```powershell
    .\scripts\Build-Release.ps1 -Version 1.1.0.0
    ```

### Publishing

Publish a GitHub release with the files from `artifacts\release` attached, and [store.yml](.github/workflows/store.yml) submits its two `.msix` files to the Microsoft Store. Tag it with the version's first three numbers (`v1.1.0` for `1.1.0.0`). Pre-releases are never sent.

## License

MIT, see [LICENSE](LICENSE). The Bluetooth protocol code is based on [sony-device-center](https://github.com/marconvcm/sony-device-center) and the shortcut picker is ported from [PowerToys](https://github.com/microsoft/PowerToys), both MIT; their notices are in [LICENSE-THIRD-PARTY](LICENSE-THIRD-PARTY).

## Disclaimer

ConnectFlyout is an independent, unofficial app. It's in no way affiliated with, associated with, authorized by, or endorsed by Sony Group Corporation or any of its subsidiaries.

Sony, the Sony logo, and all Sony product names (including WF-1000XM, WH-1000XM and WH-XB900N) are trademarks or registered trademarks of Sony Group Corporation. They're used here only to say which headphones the app works with, and all rights to them belong to Sony.
