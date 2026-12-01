# Convert block-style namespaces to file-scoped namespaces.
# Usage: .\convert-namespaces.ps1 [-Only <file>]
param(
    [string]$Only
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path

$files = @(Get-ChildItem $root -Recurse -Filter *.cs -File | Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' })
if ($Only) { $files = @($files | Where-Object { $_.FullName -like ('*' + $Only) }) }

# Block namespace opening: name on its own line, '{' on the following line
$openPattern = '(?m)^(namespace[ \t]+[\w.]+)[ \t]*(?://.*)?[ \t]*\r?\n[ \t]*\{[ \t]*'
# 'namespace { ' on the SAME line (must not exist for conversion)
$sameLinePattern = '(?m)^\s*namespace[ \t]+[\w.]+[ \t]+\{'
# Nested namespace right after opening brace (must not exist)
$nestedPattern = '(?m)^namespace[ \t]+[\w.]+[ \t]*\r?\n[ \t]*\{[ \t]*\r?\n[ \t]*namespace[ \t]'

$converted = 0
$problems = @()
$skipped = 0

foreach ($f in $files) {
    $path = $f.FullName
    $bytes = [System.IO.File]::ReadAllBytes($path)
    $hasBom = ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF)
    $raw = [System.Text.Encoding]::UTF8.GetString($bytes)
    if ($hasBom) { $raw = $raw.Substring(1) }

    if (-not ([regex]::IsMatch($raw, $openPattern))) { $skipped++; continue }

    # --- validation ---
    $nsCount = [regex]::Matches($raw, '(?m)^\s*namespace\s').Count
    $lines = $raw -split "`n"
    $lastNonEmpty = ''
    foreach ($l in ($lines | Where-Object { $_.Trim() } | Select-Object -Last 1)) { $lastNonEmpty = $l.Trim() }
    if ($nsCount -ne 1)          { $problems += "$path (ns count = $nsCount)"; continue }
    if ($lastNonEmpty -ne '}')  { $problems += "$path (last non-empty line: '$lastNonEmpty')"; continue }
    if ([regex]::IsMatch($raw, $sameLinePattern)) { $problems += "$path (same-line brace)"; continue }
    if ($raw -match $nestedPattern)               { $problems += "$path (nested namespace)"; continue }
    if ($raw -match '(?m)^\s*global\s+using')    { $problems += "$path (global using)"; continue }

    # --- convert ---
    $new = [regex]::Replace($raw, $openPattern, '$1;')
    $idx = $new.LastIndexOf('}')
    if ($idx -lt 0) { $problems += "$path (no closing brace)"; continue }
    $new = $new.Remove($idx, 1)
    $new = $new.TrimEnd(" `r`n") + "`n"

    [System.IO.File]::WriteAllText($path, $new, [System.Text.UTF8Encoding]::new($hasBom))
    $converted++
    Write-Output "OK   $path"
}

Write-Output ''
Write-Output "CONVERTED : $converted"
Write-Output "SKIPPED   : $skipped (already file-scoped or no match)"
Write-Output "PROBLEMS  : $($problems.Count)"
$problems | ForEach-Object { Write-Output "  $_" }