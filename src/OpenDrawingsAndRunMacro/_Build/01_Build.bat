echo on
set msbuild="%MSBUILD_EXE_LOCATION%"
set loglevel=m
rem loglevel  q[uiet], m[inimal], n[ormal], d[etailed], and diag[nostic].
del %CD%\..\..\OpenDrawingsAndRunMacro\bin\Debug\*.* /F /Q
del %CD%\..\..\OpenDrawingsAndRunMacro_Plugin\bin\Debug\*.* /F /Q
%msbuild% %CD%\..\..\OpenDrawingsAndRunMacro\OpenDrawingsAndRunMacro.csproj /t:Build /p:Configuration=Debug /v:%loglevel%
%msbuild% %CD%\..\..\OpenDrawingsAndRunMacro_Plugin\OpenDrawingsAndRunMacro_Plugin.csproj /t:Build /p:Configuration=Debug /v:%loglevel%
PAUSE