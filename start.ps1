# Script de inicio rápido para ideaMe
# Ejecuta ambos proyectos simultáneamente

Write-Host "?? Iniciando ideaMe..." -ForegroundColor Cyan
Write-Host ""

# Iniciar Backend API
Write-Host "?? Iniciando Backend API en http://localhost:5000..." -ForegroundColor Green
Start-Process pwsh -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\RedSocial.Api'; Write-Host '=== BACKEND API ===' -ForegroundColor Yellow; dotnet run"

# Esperar 3 segundos para que la API inicie
Start-Sleep -Seconds 3

# Iniciar Frontend Blazor
Write-Host "?? Iniciando Frontend Blazor en http://localhost:5001..." -ForegroundColor Green
Start-Process pwsh -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\RedSocial.Client'; Write-Host '=== FRONTEND BLAZOR ===' -ForegroundColor Yellow; dotnet run"

Write-Host ""
Write-Host "? Aplicación ideaMe iniciándose..." -ForegroundColor Green
Write-Host ""
Write-Host "URLs disponibles:" -ForegroundColor Cyan
Write-Host "  - Frontend: http://localhost:5001" -ForegroundColor White
Write-Host "  - Backend API: http://localhost:5000" -ForegroundColor White
Write-Host "  - Swagger: http://localhost:5000/swagger" -ForegroundColor White
Write-Host ""
Write-Host "?? Tiempo Real Activado con SignalR" -ForegroundColor Green
Write-Host ""
Write-Host "Para detener, cierra las ventanas de PowerShell que se abrieron." -ForegroundColor Yellow
