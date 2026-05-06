# DDBIM Open Drawings And Run Macro

A Tekla Structures plugin that opens every selected drawing one by one and runs a chosen drawing macro on each of them.

[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![Tekla](https://img.shields.io/badge/Tekla_Structures-20.0_--_21.1_and_2016_--_2099-orange)](https://www.tekla.com/)

![Screenshot](docs/screenshot1.png)
![Screenshot](docs/screenshot2.png)

## Overview

Running a macro on dozens or hundreds of drawings by hand is slow and error-prone — you have to open each drawing, run the macro, save, close, and move on. This plugin automates that loop: select the drawings you want, pick a macro, hit Run, and the plugin processes every drawing for you while showing live progress.

## Features

- Batch-process any number of selected drawings in one go
- Auto-detects drawing macros from `XS_MACRO_DIRECTORY/drawings/` (and the model-local `macros/drawings/` folder on Tekla 2024+)
- Works with both recorded macros and hand-coded `.cs` macros
- Live progress bar with estimated time remaining and a cancel button
- DPI-aware UI that renders correctly on scaled and high-DPI monitors
- Compatible with Tekla Structures 20.0 - 21.1 (super old versions, .msi installer) and 2016 - 2026+ (new versions, TSEP installer)

## Requirements

- Tekla Structures with valid license
- Windows 10, 11 with .NET Framework 4.8
- At least one drawing macro placed in your macro directory

## Installation

**Tekla Warehouse (recommended):** install the extension from Tekla Warehouse. Close all Tekla Strucutres programs before install.

[Open in Tekla Warehouse](https://warehouse.tekla.com/#/packages/7f546e83-e3b5-4019-90dd-70dc8271dce0)


## Usage

1. Open a Tekla Structures model.
2. Open the Drawing list (or Document Manager).
3. Select one or more drawings you want to process.
4. From the Applications & components catalog, run **"Open drawings and run macro 2"**.
5. Pick a macro from the list and click **Run**.
6. Watch the progress bar — click **Cancel** at any time to stop after the current drawing. Cancelation can take couple of seconds. Don't panic.

## Writing your own macro

The plugin runs any standard Tekla drawing macro. Place your `.cs` macro file in:

- `XS_MACRO_DIRECTORY/drawings/` (the global macro folder), or
- `<your model>/macros/drawings/` (model-local, Tekla 2024+ only)

Macros can be recorded with Tekla's built-in macro recorder or written by hand against the Tekla Open API. See the [Tekla Recording Macros](https://support.tekla.com/video/recording-macros) for details.

## Building from source

1. Clone the repository:
   ```
   git clone https://github.com/dawiddyrcz/DDBIM-TS-Open-Drawings-And-Run-Macro.git
   ```
2. Open `src/Open-Drawings-And-Run-Macro-Solution.sln` in **Visual Studio 2022**.
3. Restore NuGet packages and build the solution in **Debug** mode.

Build, signing, and packaging scripts (TSEP creation, MSI build, install/uninstall helpers for individual Tekla versions) live in `src/OpenDrawingsAndRunMacro/_Build/`.

## Project structure

```
src/
├── Open-Drawings-And-Run-Macro-Solution.sln
├── OpenDrawingsAndRunMacro/                   WinForms application (the UI)
├── OpenDrawingsAndRunMacro_Plugin/            Tekla plugin DLL that launches the app
├── OpenDrawingsAndRunMacro_InstallerClass/    MSI custom action for legacy Tekla 20.x / 21.x installer. 
└── OpenDrawingsAndRunMacro_Setup/             MSI installer for old Tekla 20.x / 21.x. 
```

## License

Released under the [MIT License](LICENSE) — © Dawid Dyrcz.

## See also

Maybe you will like my other plugins like:

Alternative for [Tekla raling s77](https://ddbim.com/industrial-handrail-plugin/) - create complex ralings for industrial steel structures. 

[Tekla grating](https://ddbim.com/advanced-platform-grating-plugin/) plugin - create platform gratings and stairs with 3 clicks. 
