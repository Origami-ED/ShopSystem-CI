param(
    [Parameter(Mandatory=$true)][string]$Results,
    [switch]$RequireFull
)
$ErrorActionPreference = 'Stop'
$files = @(Get-ChildItem -LiteralPath $Results -Filter 'coverage.cobertura.xml' -Recurse)
$files = @($files | ForEach-Object { Get-FileHash -LiteralPath $_.FullName } | Group-Object Hash | ForEach-Object { Get-Item -LiteralPath $_.Group[0].Path })
if ($files.Count -ne 1) { throw "Expected one coverage file, found $($files.Count)." }
[xml]$xml = Get-Content -LiteralPath $files[0].FullName -Raw
$c = $xml.coverage
$lc = [int]$c.'lines-covered'; $lt = [int]$c.'lines-valid'
$bc = [int]$c.'branches-covered'; $bt = [int]$c.'branches-valid'
if ($lt -le 0 -or $bt -le 0) { throw 'Coverage report is empty.' }
Write-Host ('Line coverage:   {0}/{1} ({2:F2}%)' -f $lc,$lt,(100.0*$lc/$lt))
Write-Host ('Branch coverage: {0}/{1} ({2:F2}%)' -f $bc,$bt,(100.0*$bc/$bt))
if ($RequireFull -and ($lc -ne $lt -or $bc -ne $bt)) { throw 'Coverage is below 100%.' }

