@ECHO OFF
SETLOCAL

SET "ROOT_DIR=%~dp0"
PUSHD "%ROOT_DIR%"

SET "CONNECTION=Host=127.0.0.1;Port=5432;Database=developer_evaluation;Username=developer;Password=ev@luAt10n"

WHERE dotnet >NUL 2>NUL
IF ERRORLEVEL 1 (
  ECHO [ERROR] dotnet nao encontrado no PATH.
  POPD
  EXIT /B 1
)

dotnet ef --version >NUL 2>NUL
IF ERRORLEVEL 1 (
  ECHO [INFO] dotnet-ef nao encontrado. Instalando ferramenta global...
  dotnet tool install --global dotnet-ef
  IF ERRORLEVEL 1 (
    ECHO [ERROR] Falha ao instalar dotnet-ef.
    POPD
    EXIT /B 1
  )
)

ECHO [INFO] Aplicando migrations no banco PostgreSQL local...
dotnet ef database update ^
  --project src/Ambev.DeveloperEvaluation.ORM ^
  --startup-project src/Ambev.DeveloperEvaluation.WebApi ^
  --connection "%CONNECTION%"

IF ERRORLEVEL 1 (
  ECHO [ERROR] Falha ao aplicar migrations.
  POPD
  EXIT /B 1
)

ECHO [OK] Migrations aplicadas com sucesso.
POPD
EXIT /B 0
