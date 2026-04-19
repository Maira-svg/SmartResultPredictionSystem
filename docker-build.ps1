Write-Host "========================================" -ForegroundColor Cyan
Write-Host "DOCKER BUILD AND RUN" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan
Write-Host "Building Docker image..." -ForegroundColor Yellow
docker build -t smart-result-prediction:latest ..
Write-Host "`nDocker images:" -ForegroundColor Green
docker images
Write-Host "`nTo run the container:" -ForegroundColor Yellow
Write-Host "docker run -it --rm smart-result-prediction:latest" -ForegroundColor White
