<#
    Crea las bases de datos de los microservicios y ejecuta los scripts en orden.

    Uso con SQL Server Express local (autenticación de Windows):
        .\database\inicializar.ps1

    Uso con el contenedor de docker-compose (autenticación SQL):
        .\database\inicializar.ps1 -Servidor "localhost,1433" -Usuario sa -Clave "Univ3rsidad#2026"
#>
param(
    [string]$Servidor = ".\SQLEXPRESS",
    [string]$Usuario,
    [string]$Clave,
    [switch]$SinDatosDeEjemplo
)

$ErrorActionPreference = "Stop"
$carpeta = $PSScriptRoot

$auth = @(if ($Usuario) { "-U", $Usuario, "-P", $Clave } else { "-E" })

function Invoke-Script([string]$baseDatos, [string]$archivo) {
    Write-Host "  -> $(Split-Path $archivo -Leaf)"
    & sqlcmd -S $Servidor @auth -d $baseDatos -b -f 65001 -i $archivo
    if ($LASTEXITCODE -ne 0) { throw "Falló la ejecución de $archivo" }
}

$bases = [ordered]@{
    "EstudiantesDB" = "estudiantes"
    "CursosDB"      = "cursos"
}

foreach ($base in $bases.Keys) {
    Write-Host "Preparando $base..."
    & sqlcmd -S $Servidor @auth -b -Q "IF DB_ID('$base') IS NULL CREATE DATABASE [$base];"
    if ($LASTEXITCODE -ne 0) { throw "No se pudo crear la base $base" }

    $scripts = Get-ChildItem (Join-Path $carpeta $bases[$base]) -Filter "*.sql" | Sort-Object Name
    foreach ($script in $scripts) {
        if ($SinDatosDeEjemplo -and $script.Name -like "*datos*") { continue }
        Invoke-Script $base $script.FullName
    }
}

Write-Host "Listo. Bases de datos creadas en $Servidor"
