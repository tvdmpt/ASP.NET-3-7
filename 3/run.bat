@echo off
chcp 65001 >nul
title ShopApp — Магазин на ASP.NET Core

echo ========================================
echo  Запуск приложения ShopApp
echo ========================================
echo.

cd /d "%~dp0ShopApp"

:: Проверка наличия SQL Server LocalDB
echo [Проверка] SQL Server LocalDB...
SqlLocalDB.exe info MSSQLLocalDB >nul 2>&1
if %errorlevel% neq 0 (
    echo [!] SQL Server LocalDB (MSSQLLocalDB) не найден!
    echo.
    echo Установите LocalDB одним из способов:
    echo.
    echo   Способ 1 - Скачать установщик:
    echo     https://aka.ms/sqllocaldb
    echo     (выберите SqlLocalDB.msi или SQLExprSysInst.msi)
    echo.
    echo   Способ 2 - Через Visual Studio Installer:
    echo     Запустите Visual Studio Installer ^> Изменить ^>
    echo     Отдельные компоненты ^> SQL Server LocalDB
    echo.
    echo   Способ 3 - Через winget:
    echo     winget install "SQL Server 2022 LocalDB"
    echo.
    echo После установки запустите этот батник снова.
    pause
    exit /b 1
)

:: Запуск LocalDB, если остановлен
SqlLocalDB.exe start MSSQLLocalDB >nul
echo [OK] SQL Server LocalDB запущен
echo.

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
