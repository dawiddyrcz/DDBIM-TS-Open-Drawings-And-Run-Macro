echo on
signtool sign /n "%CODE_SIGN_CERT_NAME%" /t http://time.certum.pl/ /fd sha256 /v^
 "..\..\OpenDrawingsAndRunMacro_InstallerClass\bin\Debug\OpenDrawingsAndRunMacro_InstallerClass.dll"
PAUSE