param(
    [Parameter(Mandatory=$true)][string]$PreviewExe,
    [Parameter(Mandatory=$true)][string]$OutputDirectory,
    [int]$Width=1180,
    [int]$Height=730,
    [int]$FontSize=16,
    [string]$SceneList=(Join-Path $PSScriptRoot 'gallery-scenes.json')
)
$ErrorActionPreference='Stop'
$resolvedExe=(Resolve-Path -LiteralPath $PreviewExe).Path
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
$resolvedOutput=(Resolve-Path -LiteralPath $OutputDirectory).Path
$logDirectory=Join-Path $PSScriptRoot 'renders/gallery-logs'
New-Item -ItemType Directory -Path $logDirectory -Force | Out-Null
$env:WARDROBE_PREVIEW_WIDTH=[string]$Width
$env:WARDROBE_PREVIEW_HEIGHT=[string]$Height
$env:WARDROBE_PREVIEW_FONT_SIZE=[string]$FontSize
$scenes=Get-Content -LiteralPath $SceneList -Raw | ConvertFrom-Json
$completed=0
foreach($entry in $scenes){
    if($entry.scene -notmatch '^[a-z-]+$'){throw 'Invalid preview scene'}
    $imagePath=Join-Path $resolvedOutput ($entry.scene+'.png')
    $errorPath=Join-Path $logDirectory ($entry.scene+'.log')
    $process=Start-Process -FilePath $resolvedExe -ArgumentList @($entry.scene,('"'+$imagePath+'"')) -WindowStyle Hidden -PassThru -Wait -RedirectStandardError $errorPath
    if($process.ExitCode -ne 0){Get-Content -LiteralPath $errorPath -Tail 10;throw ('Preview failed: '+$entry.scene)}
    if(-not(Test-Path -LiteralPath $imagePath)){throw ('Missing capture: '+$entry.scene)}
    $completed++
    if($completed%5 -eq 0){Write-Output ("Captured $completed / $($scenes.Count)")}
}
Write-Output ("Captured all $completed views in $resolvedOutput")
