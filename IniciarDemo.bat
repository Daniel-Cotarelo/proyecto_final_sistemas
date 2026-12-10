@echo off
rem ======================================================================
rem  SportReserve - arranque rapido de la demo
rem  1) Compila servidor y cliente   2) Arranca el servidor (puerto 5068)
rem  3) Abre Swagger en el navegador 4) Abre dos clientes
rem ======================================================================
chcp 65001 >nul
setlocal
cd /d "%~dp0SportReserve"

echo Compilando el servidor...
dotnet build "SportReserve.Servidor\SportReserve.Servidor.csproj" -v q -nologo || goto error
echo Compilando el cliente...
dotnet build "SportReserve.Cliente\SportReserve.Cliente.csproj" -v q -nologo || goto error

echo Arrancando el servidor en http://localhost:5068 ...
rem /D: se ejecuta desde la carpeta del servidor para que use su base de datos (Datos\sportreserve.db)
start "SportReserve - Servidor" /D "%cd%\SportReserve.Servidor" dotnet run --no-build --launch-profile http

echo Esperando a que el servidor responda...
powershell -NoProfile -Command "for($i=0;$i -lt 40;$i++){try{Invoke-WebRequest 'http://localhost:5068/api/instalaciones' -UseBasicParsing -TimeoutSec 2 | Out-Null; exit 0}catch{Start-Sleep -Milliseconds 750}}; exit 1"
if errorlevel 1 goto errorServidor

start "" "http://localhost:5068/swagger"
start "" "%cd%\SportReserve.Cliente\bin\Debug\net8.0-windows\SportReserve.Cliente.exe"
start "" "%cd%\SportReserve.Cliente\bin\Debug\net8.0-windows\SportReserve.Cliente.exe"
echo.
echo Listo. Cambia el usuario en uno de los clientes y pulsa Conectar.
echo Para parar el servidor, cierra la ventana "SportReserve - Servidor".
timeout /t 8 >nul
exit /b 0

:error
echo.
echo ERROR al compilar. Revisa los mensajes de arriba.
pause
exit /b 1

:errorServidor
echo.
echo El servidor no ha respondido. Mira la ventana "SportReserve - Servidor"
echo (puede que el puerto 5068 ya este en uso por otro servidor abierto).
pause
exit /b 1
