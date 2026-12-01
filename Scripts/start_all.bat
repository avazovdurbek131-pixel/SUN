@echo off
cd /d "%~dp0..\BackendServer"
call npm install
start http://localhost:8080
node src/server.js
pause
