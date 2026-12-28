<#
.SYNOPSIS
Small wrapper around ilspycmd for reading From The Depths assemblies.

.EXAMPLES
# List classes containing a name in one assembly
.\tools\decompile.ps1 -Dll Ftd.dll -Find Blueprint

# List all enums in Ftd.dll
.\tools\decompile.ps1 -Dll Ftd.dll -Kind e

# Decompile one type to stdout
.\tools\decompile.ps1 -Dll Ftd.dll -Type Blueprint

# Decompile one type including IL
.\tools\decompile.ps1 -Dll Ftd.dll -Type WorldSpecificationFactionDesign -Il

# Decompile a whole assembly into a project folder (don't commit the output)
.\tools\decompile.ps1 -Dll Ftd.dll -ProjectOut .\Decompiled\Ftd

# Override the managed DLL folder if the game is installed elsewhere
$env:FTD_MANAGED = 'C:\Program Files (x86)\Steam\steamapps\common\From The Depths\From_The_Depths_Data\Managed'
.\tools\decompile.ps1 -Dll Ftd.dll -Find ItemDefinition
#>
param(
    [Parameter(Mandatory = $true)]
    [string]$Dll,

    [string]$Type,

    [string]$Find,

    [ValidateSet('c', 'i', 's', 'd', 'e')]
    [string]$Kind = 'c',

    [switch]$Il,

    [string]$ProjectOut
)

$ErrorActionPreference = 'Stop'

$managed = $env:FTD_MANAGED
if ([string]::IsNullOrWhiteSpace($managed)) {
    $managed = 'D:\SteamLibrary\steamapps\common\From The Depths\From_The_Depths_Data\Managed'
}

$ilspy = $null
$cmd = Get-Command ilspycmd.cmd -ErrorAction SilentlyContinue
if ($cmd) {
    $ilspy = $cmd.Source
} else {
    $candidate = Join-Path $env:USERPROFILE '.dotnet\tools\ilspycmd.cmd'
    if (Test-Path $candidate) { $ilspy = $candidate }
}
if (-not $ilspy) {
    throw "ilspycmd not found. Install it with: dotnet tool install -g ilspycmd"
}

$dllPath = if ([System.IO.Path]::IsPathRooted($Dll)) { $Dll } else { Join-Path $managed $Dll }
if (-not (Test-Path $dllPath)) {
    throw "Assembly not found: $dllPath (set FTD_MANAGED to your Managed folder)"
}

if (-not [string]::IsNullOrWhiteSpace($ProjectOut)) {
    & $ilspy -p -o $ProjectOut $dllPath
    exit $LASTEXITCODE
}

if (-not [string]::IsNullOrWhiteSpace($Type)) {
    $args = @('-t', $Type)
    if ($Il) { $args += '-il' }
    $args += $dllPath
    & $ilspy @args
    exit $LASTEXITCODE
}

$list = & $ilspy -l $Kind $dllPath
if (-not [string]::IsNullOrWhiteSpace($Find)) {
    $list = $list | Select-String -Pattern $Find
}
$list
