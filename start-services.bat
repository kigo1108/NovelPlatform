@echo off
echo ===================================================
echo   KHOI NGUON TRUYEN - KHOI DONG DICH VU NEN (BACKGROUND)
echo ===================================================

echo.
echo [1/2] Dang kiem tra va khoi dong Redis...
tasklist /FI "IMAGENAME eq redis-server.exe" 2>NUL | find /I /N "redis-server.exe">NUL
if "%ERRORLEVEL%"=="0" (
    echo - Redis dang chay roi!
) else (
    echo - Dang bat Redis tren cong 6379...
    start "Redis Server" /B /MIN "C:\D\workandlearn\KhoiNguonTruyen\mino\redis\redis-server.exe"
)

echo.
echo [2/2] Dang kiem tra va khoi dong MinIO...
tasklist /FI "IMAGENAME eq minio.exe" 2>NUL | find /I /N "minio.exe">NUL
if "%ERRORLEVEL%"=="0" (
    echo - MinIO dang chay roi!
) else (
    echo - Dang bat MinIO (localhost:9000, console: 9001)...
    set MINIO_ROOT_USER=minioadmin
    set MINIO_ROOT_PASSWORD=minioadmin
    start "MinIO Server" /B /MIN "C:\D\workandlearn\KhoiNguonTruyen\mino\minio.exe" server "C:\D\workandlearn\KhoiNguonTruyen\mino\data" --console-address ":9001"
)

echo.
echo ===================================================
echo XONG! TAT CA DICH VU DA CHAY NGAM.
echo Ban co the tat cua so nay va chay API binh thuong.
echo ===================================================
pause
