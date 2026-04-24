echo on
set msbuild="%MSBUILD_EXE_LOCATION%"
%msbuild% %CD%\..\..\OpenDrawingsAndRunMacro_InstallerClass\OpenDrawingsAndRunMacro_InstallerClass.csproj /t:Rebuild /p:Configuration=Debug
PAUSE