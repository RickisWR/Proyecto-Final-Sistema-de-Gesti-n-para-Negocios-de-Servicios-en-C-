@echo off
title Instalador de Base de Datos - SoporteTecnicoDB
echo ============================================================
echo   CONFIGURACION DE BASE DE DATOS (MICROSOFT SQL SERVER)
echo ============================================================
echo.
set /p SERVIDOR="Escribe tu instancia SQL (presiona Enter para 'localhost'): "
if "%SERVIDOR%"=="" set SERVIDOR=localhost

echo.
echo [1/2] Creando base de datos y tablas (schema.sql)...
sqlcmd -S "%SERVIDOR%" -E -i "%~dp0schema.sql"
if %errorlevel% neq 0 (
    echo.
    echo [ERROR] No se pudo conectar a SQL Server en '%SERVIDOR%'.
    echo Verifica que el servicio de SQL Server este iniciado.
    pause
    exit /b 1
)

echo [2/2] Insertando catalogos y datos iniciales (seed.sql)...
sqlcmd -S "%SERVIDOR%" -E -i "%~dp0seed.sql"

echo.
echo ============================================================
echo   BASE DE DATOS 'SoporteTecnicoDB' INSTALADA CON EXITO
echo ============================================================
pause