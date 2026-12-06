param(
    [string]$ManagedDirectory = $env:CSII_MANAGEDPATH,
    [string]$Compiler = $env:CSC_PATH
)
$ErrorActionPreference = 'Stop'
if (-not $Compiler -or -not (Test-Path -LiteralPath $Compiler)) {
    throw 'Pass -Compiler with the path to a .NET Framework-compatible Roslyn csc.exe, or set CSC_PATH.'
}
$build = Join-Path $PSScriptRoot 'build'
$raw = Join-Path $build 'raw'
$package = Join-Path $build 'package'
New-Item -ItemType Directory -Force -Path $raw,$package | Out-Null

$project = [xml](Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'FollowZMouse.csproj'))
$version = $project.Project.PropertyGroup.Version
$assemblyVersion = $project.Project.PropertyGroup.AssemblyVersion
$fileVersion = $project.Project.PropertyGroup.FileVersion
$versionSource = Join-Path $raw 'AssemblyInfo.cs'
@"
using System.Reflection;
[assembly: AssemblyTitle("GPT's Select to Center by X_Bean_X")]
[assembly: AssemblyCompany("X_Bean_X")]
[assembly: AssemblyProduct("GPT's Select to Center by X_Bean_X")]
[assembly: AssemblyVersion("$assemblyVersion")]
[assembly: AssemblyFileVersion("$fileVersion")]
[assembly: AssemblyInformationalVersion("$version")]
"@ | Set-Content -LiteralPath $versionSource

$references = @(
    'mscorlib','netstandard','System','System.Core','System.Memory','Game','Colossal.Core',
    'Colossal.Logging','Colossal.IO.AssetDatabase','Colossal.UI','Colossal.UI.Binding','Colossal.Localization',
    'Unity.InputSystem','UnityEngine.CoreModule','Unity.Burst','Unity.Collections','Unity.Entities','Unity.Mathematics'
) | ForEach-Object {
    $path = Join-Path $ManagedDirectory ($_ + '.dll')
    if (-not (Test-Path -LiteralPath $path)) { throw "Missing reference: $path" }
    $path
}
$dll = Join-Path $raw 'FollowZMouse.dll'
$arguments = @('/nologo','/nostdlib+','/target:library','/langversion:latest','/optimize+','/deterministic+',
    '/debug:portable',('/out:' + $dll)) +
    @($references | ForEach-Object { '/reference:' + $_ }) +
    @($versionSource) +
    @(Get-ChildItem -LiteralPath $PSScriptRoot -Filter '*.cs' | Sort-Object Name | ForEach-Object FullName)
& $Compiler @arguments
if ($LASTEXITCODE) { throw 'Compile failed.' }

Copy-Item -LiteralPath $dll,(Join-Path $raw 'FollowZMouse.pdb') -Destination $package -Force
$post = @('PostProcess',(Join-Path $package 'FollowZMouse.dll'),'-u',$env:CSII_UNITYMODPROJECTPATH) +
    @($references | ForEach-Object { '-r'; $_ }) + @('-p','Windows','-d','-v')
& $env:CSII_MODPOSTPROCESSORPATH @post *> (Join-Path $build 'postprocess.log')
if ($LASTEXITCODE) { throw 'Official post-processing failed. See build/postprocess.log.' }

Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'ui\GPTSelectToCenterToolbar.mjs'),
    (Join-Path $PSScriptRoot 'ui\GPTSelectToCenterToolbar.png') -Destination $package -Force
Write-Output "Select to Center $version compiled and post-processed."
