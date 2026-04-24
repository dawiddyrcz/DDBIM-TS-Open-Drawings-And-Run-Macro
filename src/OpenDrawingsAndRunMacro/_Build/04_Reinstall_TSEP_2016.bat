echo on
set TEP_COMMAND="%TEKLA_2016_BINDIR%\TeklaExtensionPackage.TepAutoInstaller.exe" 2016.0 "%TEKLA_2016_ENVDIR%" 0
set extensionDir="%TEKLA_2016_ENVDIR%\Extensions\Installed\{DDBIM Open Drawings And Run Macro}*"
set extensionDir2="%TEKLA_2016_ENVDIR%\Extensions\Installed\{Dev DDBIM Open Drawings And Run Macro}*"
cd "C:\"
cd %extensionDir%
copy NUL "RemoveExtensionOnStartup"
cd %extensionDir2%
copy NUL "RemoveExtensionOnStartup"
cd "C:\"
%TEP_COMMAND%
PAUSE
copy "%userprofile%\Desktop\tsep-output\DDBIMOpenDrawingsAndRunMacro\tsep\*.tsep" "%TEKLA_2016_ENVDIR%\Extensions\To be installed\"
%TEP_COMMAND%
PAUSE