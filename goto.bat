@echo off
:: goto.bat — jump to a workshop checkpoint tag
:: Usage: goto <tag>   e.g.  goto p1-02-spawn
::        goto          lists available tags

if "%~1"=="" (
    echo Available checkpoint tags:
    git tag --sort=version:refname
    exit /b 0
)

set TAG=%~1

git tag --sort=version:refname | findstr /x "%TAG%" >nul 2>&1
if errorlevel 1 (
    echo Error: tag '%TAG%' not found.
    echo.
    echo Available tags:
    git tag --sort=version:refname
    exit /b 1
)

echo Stashing local changes ^(if any^)...
git stash --include-untracked --quiet 2>nul

echo Checking out %TAG%...
git checkout "%TAG%" --detach

echo.
echo You are now at checkpoint: %TAG%
echo This is a detached HEAD — your stashed changes are safe.
echo To return to your branch: git checkout ^<branch-name^>
