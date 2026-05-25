@echo off
chcp 65001 >nul
title ShopAdmin — Панель управления магазином

echo ========================================
echo  ShopAdmin — Административная панель
echo ========================================
echo.

cd /d "%~dp0ShopAdmin"

:: Проверка наличия SQL Server LocalDB
echo [Проверка] SQL Server LocalDB...
SqlLocalDB.exe info MSSQLLocalDB >nul 2>&1
if %errorlevel% neq 0 (
    echo [!] SQL Server LocalDB (MSSQLLocalDB) не найден!
    echo.
    echo Установите LocalDB одним из способов:
    echo.
    echo   Способ 1 - Через Visual Studio Installer:
    echo     Запустите Visual Studio Installer ^> Изменить ^>
    echo     Отдельные компоненты ^> SQL Server LocalDB
    echo.
    echo   Способ 2 - Через winget:
    echo     winget install "SQL Server 2022 LocalDB"
    echo.
    echo   Способ 3 - Скачать вручную:
    echo     https://aka.ms/sqllocaldb
    echo.
    echo После установки запустите батник снова.
    pause
    exit /b 1
)

:: Запуск LocalDB, если остановлен
SqlLocalDB.exe start MSSQLLocalDB >nul
echo [OK] SQL Server LocalDB запущен
echo.

:: Удаление старой БД, если нужно пересоздать (раскомментировать при необходимости)
:: if exist "Data\ShopAdminDb.mdf" del "Data\ShopAdminDb.mdf"

echo [1/3] Восстановление зависимостей NuGet...
dotnet restore
if %errorlevel% neq 0 (
    echo Ошибка при восстановлении зависимостей!
    pause
    exit /b 1
)
echo OK
echo.

echo [2/3] Сборка проекта...
dotnet build --no-restore
if %errorlevel% neq 0 (
    echo Ошибка при сборке проекта!
    pause
    exit /b 1
)
echo OK
echo.

echo [3/3] Запуск приложения...
echo.
echo Откройте в браузере: http://localhost:5000
echo ========================================
echo.

dotnet run --no-build
pause
