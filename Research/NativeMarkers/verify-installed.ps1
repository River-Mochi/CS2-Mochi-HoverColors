# <copyright file="verify-installed.ps1" company="River-Mochi">
# Copyright (C) 2026 River-Mochi.
# Licensed under the GNU General Public License v3.0 or later,
# with the Cities: Skylines II Linking Exception.
# See LICENSE and LICENSE-EXCEPTION in the project root.
# Copyright and license notices MUST be preserved.
# ================= </copyright> ======================

param(
    [string]$ManagedPath = 'C:/SteamLibrary/steamapps/common/Cities Skylines II/Cities2_Data/Managed',
    [string]$OutputPath = "$PSScriptRoot/installed-api.json"
)

# Metadata inspection only: no compilation, mod deployment or game assembly execution.
$ErrorActionPreference = 'Stop'
Add-Type -Path (Join-Path $ManagedPath 'Colossal.Mono.Cecil.dll')
$targets = @{
    'Game' = @('Game.Rendering.RenderingSystem', 'Game.Rendering.PreCullingSystem',
        'Game.Rendering.BatchInstanceSystem', 'Game.Rendering.ManagedBatchSystem',
        'Game.Rendering.BatchManagerSystem', 'Game.Rendering.CustomBatch',
        'Game.Rendering.GroupData', 'Game.Rendering.BatchData', 'Game.Rendering.InstanceData',
        'Game.Rendering.UndergroundViewSystem', 'Game.Rendering.UndergroundPass',
        'Game.UI.InGame.DeveloperInfoUISystem', 'Game.Prefabs.PrefabSystem', 'Game.Prefabs.MeshType')
    'Colossal.Core' = @('Colossal.Rendering.ManagedBatch', 'Colossal.Rendering.ManagedBatches`1',
        'Colossal.Rendering.NativeBatchGroups`4', 'Colossal.Rendering.NativeBatchInstances`4',
        'Colossal.Rendering.NativeBatchPropertyAccessor', 'Colossal.Rendering.WriteableBatchDefaultsAccessor')
    'UnityEngine.CoreModule' = @('UnityEngine.Shader', 'UnityEngine.Material',
        'UnityEngine.MaterialPropertyBlock', 'UnityEngine.Mesh', 'UnityEngine.Texture',
        'UnityEngine.Rendering.ShaderPropertyType', 'UnityEngine.Rendering.MetadataValue')
    'Colossal.IO.AssetDatabase' = @('Colossal.IO.AssetDatabase.SurfaceAsset')
}
$result = foreach ($assemblyName in ($targets.Keys | Sort-Object)) {
    $path = Join-Path $ManagedPath "$assemblyName.dll"
    $assembly = [Colossal.Mono.Cecil.AssemblyDefinition]::ReadAssembly($path)
    try {
        $types = foreach ($typeName in $targets[$assemblyName]) {
            $type = $assembly.MainModule.Types | Where-Object FullName -EQ $typeName
            if ($null -eq $type) { throw "Missing installed type: $typeName" }
            @{
                name = $type.FullName
                public = $type.IsPublic
                methods = @($type.Methods | Where-Object {
                    $_.IsPublic -or $_.Name -in @('OnUpdate', 'CreateBatch', 'UpdateBatchInfo')
                } | ForEach-Object { @{ signature = $_.FullName; public = $_.IsPublic; static = $_.IsStatic } })
                properties = @($type.Properties | ForEach-Object {
                    @{ name = $_.Name; type = $_.PropertyType.FullName;
                       publicGet = ($null -ne $_.GetMethod -and $_.GetMethod.IsPublic);
                       publicSet = ($null -ne $_.SetMethod -and $_.SetMethod.IsPublic) }
                })
                fields = @($type.Fields | Where-Object IsPublic | ForEach-Object {
                    @{ name = $_.Name; type = $_.FieldType.FullName; value = $_.Constant }
                })
            }
        }
        @{
            path = $path
            sha256 = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
            mvid = $assembly.MainModule.Mvid.ToString()
            versions = @($assembly.CustomAttributes | Where-Object { $_.AttributeType.Name -match 'Version' } |
                ForEach-Object { @{ name = $_.AttributeType.Name; value = @($_.ConstructorArguments | ForEach-Object Value) } })
            types = @($types)
        }
    }
    finally { $assembly.Dispose() }
}
$json = ConvertTo-Json -InputObject @($result) -Depth 12
[IO.File]::WriteAllText($OutputPath, $json.Replace("`r`n", "`n") + "`n", [Text.UTF8Encoding]::new($false))
Write-Output "Verified $(@($result).Count) installed assemblies; evidence: $OutputPath"
