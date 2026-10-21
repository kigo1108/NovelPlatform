@echo off
title Novel Platform - Service Manager
color 0B
:menu
cls
echo ===================================================
echo   KHOI NGUON TRUYEN - SERVICE MANAGER
echo ===================================================
echo.
echo   [1] Bat cac dich vu (Redis, MinIO, Ngrok)
echo   [2] Tat cac dich vu (Redis, MinIO, Ngrok)
echo   [3] Kiem tra trang thai
echo   [0] Thoat
echo.
set /p choice="Chon chuc nang (0-3): "

if "%choice%"=="1" goto start_services
if "%choice%"=="2" goto stop_services
if "%choice%"=="3" goto check_status
if "%choice%"=="0" exit
goto menu

:start_services
echo.
echo [1/3] Dang kiem tra va khoi dong Redis...
tasklist /FI "IMAGENAME eq redis-server.exe" 2>NUL | find /I /N "redis-server.exe">NUL
if "%ERRORLEVEL%"=="0" (
    echo - Redis dang chay roi!
) else (
    echo - Dang bat Redis tren cong 6379...
    start "Redis Server" /MIN "C:\D\workandlearn\KhoiNguonTruyen\mino\redis\redis-server.exe"
)

echo.
echo [2/3] Dang kiem tra va khoi dong MinIO...
tasklist /FI "IMAGENAME eq minio.exe" 2>NUL | find /I /N "minio.exe">NUL
if "%ERRORLEVEL%"=="0" (
    echo - MinIO dang chay roi!
) else (
    echo - Dang bat MinIO...
    set MINIO_ROOT_USER=minioadmin
    set MINIO_ROOT_PASSWORD=minioadmin
    start "MinIO Server" /MIN "C:\D\workandlearn\KhoiNguonTruyen\mino\minio.exe" server "C:\D\workandlearn\KhoiNguonTruyen\mino\data" --console-address ":9001"
)

echo.
echo [3/3] Dang kiem tra va khoi dong Ngrok (Port 5049)...
tasklist /FI "IMAGENAME eq ngrok.exe" 2>NUL | find /I /N "ngrok.exe">NUL
if "%ERRORLEVEL%"=="0" (
    echo - Ngrok dang chay roi!
) else (
    echo - Dang bat Ngrok tren cong 5049...
    start "Ngrok Tunnel (5049)" ngrok http 5049
)

echo.
echo XONG! TAT CA DICH VU DA DUOC KHOI DONG.
echo (Web UI Ngrok: http://127.0.0.1:4040)
pause
goto menu

:stop_services
echo.
echo Dang tat Redis...
taskkill /F /IM redis-server.exe /T > NUL 2>&1
echo Dang tat MinIO...
taskkill /F /IM minio.exe /T > NUL 2>&1
echo Dang tat Ngrok...
taskkill /F /IM ngrok.exe /T > NUL 2>&1
echo.
echo TAT CA DICH VU DA DUNG!
pause
goto menu

:check_status
echo.
echo [TRANG THAI REDIS]
tasklist /FI "IMAGENAME eq redis-server.exe" | find "redis-server.exe" > NUL
if "%ERRORLEVEL%"=="0" (echo - Status: RUNNING) else (echo - Status: STOPPED)

echo.
echo [TRANG THAI MINIO]
tasklist /FI "IMAGENAME eq minio.exe" | find "minio.exe" > NUL
if "%ERRORLEVEL%"=="0" (echo - Status: RUNNING) else (echo - Status: STOPPED)

echo.
echo [TRANG THAI NGROK]
tasklist /FI "IMAGENAME eq ngrok.exe" | find "ngrok.exe" > NUL
if "%ERRORLEVEL%"=="0" (echo - Status: RUNNING) else (echo - Status: STOPPED)
echo.
pause
goto menu
