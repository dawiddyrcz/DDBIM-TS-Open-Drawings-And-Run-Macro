echo on
devenv "%CD%\..\..\OpenDrawingsAndRunMacro_Setup\OpenDrawingsAndRunMacro_Setup.vdproj" /build Debug
explorer "%CD%\..\..\OpenDrawingsAndRunMacro_Setup\Debug\"
PAUSE