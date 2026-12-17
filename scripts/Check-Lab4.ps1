$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
function Invoke-Dotnet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet failed: $args" }
}
Invoke-Dotnet restore
Invoke-Dotnet build -c Release --no-restore
$root = Join-Path (Get-Location) ('TestResults/Lab4-' + (Get-Date -Format 'yyyyMMdd-HHmmssfff'))
$before = Join-Path $root 'before'
$after = Join-Path $root 'after'
Write-Host "`nBASELINE: original six tests on refactored code"
Invoke-Dotnet test ShopSystem.Tests/ShopSystem.Tests.csproj -c Release --no-build --filter 'FullyQualifiedName~OrderProcessorTests' --logger 'trx;LogFileName=tests.trx' --collect 'XPlat Code Coverage' --settings coverage.runsettings --results-directory $before
& "$PSScriptRoot/Show-Coverage.ps1" -Results $before
Write-Host "`nAFTER: full test suite on the same code"
Invoke-Dotnet test ShopSystem.Tests/ShopSystem.Tests.csproj -c Release --no-build --logger 'trx;LogFileName=tests.trx' --collect 'XPlat Code Coverage' --settings coverage.runsettings --results-directory $after
& "$PSScriptRoot/Show-Coverage.ps1" -Results $after -RequireFull
Write-Host "`nPERFORMANCE: Release, 3 runs"
Invoke-Dotnet run --project ShopSystem.Performance -c Release --no-build
Write-Host "`nCoverage files: $root"
