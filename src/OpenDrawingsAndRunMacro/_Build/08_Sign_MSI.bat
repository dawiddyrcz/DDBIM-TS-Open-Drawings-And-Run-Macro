echo on
signtool sign /n "%CODE_SIGN_CERT_NAME%" /t http://time.certum.pl/ /fd sha256 /v^
 "..\..\OpenDrawingsAndRunMacro_Setup\Debug\*.msi"
 explorer "%CD%\..\..\OpenDrawingsAndRunMacro_Setup\Debug\"
PAUSE