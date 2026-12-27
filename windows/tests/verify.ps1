$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$stage=New-Item -ItemType Directory -Path (Join-Path $PSScriptRoot ('Epic-Verificar-'+[guid]::NewGuid().ToString('N')))
$report=Join-Path $PSScriptRoot 'Resultados.txt'
function Anotar([string]$texto){$texto;Add-Content -LiteralPath $report -Value $texto -Encoding UTF8}
function EjecutarPrueba($archivo,$argumento){
 $proc=Start-Process -FilePath $archivo -ArgumentList $argumento -WorkingDirectory (Split-Path $archivo) -WindowStyle Hidden -PassThru
 if(!$proc.WaitForExit(45000)){throw "Tiempo agotado en $argumento"}
 if($proc.ExitCode -ne 0){throw "Fallo en $argumento con salida $($proc.ExitCode)"}
 Anotar ("OK "+(Split-Path $archivo -Leaf)+" "+$argumento)
}
Set-Content $report -Value ('EPIC+ TV 1.0 | '+(Get-Date -Format 'yyyy-MM-dd HH:mm')) -Encoding UTF8
Copy-Item ..\dist\EpicPlus-1.0-Windows-x64-Setup.exe $stage
$setup=Join-Path $stage 'EpicPlus-1.0-Windows-x64-Setup.exe'
EjecutarPrueba $setup '--test'
EjecutarPrueba $setup '--test'
$dir=Join-Path $stage 'PruebaCompleta\Aplicacion'
$exe=Join-Path $dir EpicPlus.exe
foreach($f in 'EpicPlus.exe','EpicPlus.ico','epic.svg','Microsoft.Web.WebView2.Core.dll','Microsoft.Web.WebView2.WinForms.dll','WebView2Loader.dll'){
 if((Get-FileHash (Join-Path $dir $f)).Hash -ne (Get-FileHash (Join-Path '..\dist\portable' $f)).Hash){throw "Diferencia en $f"}
}
Anotar 'OK archivos instalados iguales a Portable'
$ws=New-Object -ComObject WScript.Shell
foreach($d in 'Inicio','Escritorio'){
 $l=$ws.CreateShortcut((Join-Path $stage "PruebaCompleta\$d\EPIC+ TV Desktop.lnk"))
 if($l.TargetPath -ne $exe -or $l.IconLocation.Replace(', ',',') -ne "$exe,0"){throw "Acceso no valido en $d"}
 Anotar "OK acceso e icono en $d de prueba"
}
Copy-Item saltos* $dir
EjecutarPrueba $exe '--test'
EjecutarPrueba $exe '--cine'
Get-Content (Join-Path $dir 'epic-test.txt') -Encoding UTF8|ForEach-Object {Anotar $_}
if(Get-Command node.exe -ErrorAction SilentlyContinue){
 Copy-Item ..\src\preferencia.js $stage
 Copy-Item test-pref.cjs $stage
 Push-Location $stage
 try{$result=& node.exe test-pref.cjs;if($LASTEXITCODE){throw 'Fallo de preferencias'};$result|ForEach-Object {Anotar $_}}finally{Pop-Location}
}else{Anotar 'Omitida prueba de preferencias por falta de Node.js'}
Anotar 'Fin de pruebas locales. No se evaluaron los servidores remotos.'
Write-Output ("Carpeta de prueba en tests/ " + $stage.Name)



