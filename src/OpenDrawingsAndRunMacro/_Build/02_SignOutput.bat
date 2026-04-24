echo on
signtool sign /n "%CODE_SIGN_CERT_NAME%" /t http://time.certum.pl/ /fd sha256 /v^
	"..\bin\Debug\OpenDrawingsAndRunMacro.exe"^
	"..\..\OpenDrawingsAndRunMacro_Plugin\bin\Debug\OpenDrawingsAndRunMacro_Plugin.dll"
PAUSE