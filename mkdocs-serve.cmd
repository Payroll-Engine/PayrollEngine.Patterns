@echo off
cd /d "%~dp0"
echo Starting MkDocs dev server...
echo http://localhost:8001
echo.
python -m mkdocs serve -a localhost:8001
