Write-Host "========================================" -ForegroundColor Cyan
Write-Host "BUILDING AND RUNNING THE APPLICATION" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan
Set-Location $PSScriptRoot\WindowsFormsApp
Write-Host "Building the project..." -ForegroundColor Yellow
dotnet build --verbosity quiet
if ($LASTEXITCODE -eq 0) {
    Write-Host "`nBuild successful! Running application...`n" -ForegroundColor Green
    dotnet run
} else {
    Write-Host "`nBuild failed! Please check errors above." -ForegroundColor Red
}
