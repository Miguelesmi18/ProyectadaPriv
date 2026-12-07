# =====================================================================
#  PROYECTADA · Servidor local de la web de estudio
#  Sirve la carpeta estudio/ y deja leer (solo leer) el código del repositorio.
#  Se arranca con iniciar.bat. Para pararlo: cerrar la ventana o pulsar Ctrl+C.
#  No necesita instalar nada: usa HttpListener, que viene con Windows.
# =====================================================================

$ErrorActionPreference = 'Stop'

$carpetaWeb = $PSScriptRoot
$raiz = (Resolve-Path (Join-Path $carpetaWeb '..')).Path

# Carpetas del repositorio que se pueden ver desde la web
$carpetasCodigo = @('api', 'desktop', 'mobile', 'database', 'docs', 'estudio')
# Archivos sueltos de la raíz que también se pueden ver
$archivosRaiz = @('README.md', 'GUIA_GIT.md', '.gitignore', '.gitattributes', '.editorconfig')
# Carpetas que nunca se recorren (compilados, cachés y configuración local)
$carpetasExcluidas = @('bin', 'obj', '.vs', '.gradle', 'build', '.idea', '.kotlin', 'node_modules', '.git', 'captures', '.cxx', '.claude')
# Rutas concretas que no se enseñan
$rutasExcluidas = @('docs/contexto/claude')
# Extensiones de texto que se pueden abrir
$extensiones = @('.cs', '.kt', '.kts', '.sql', '.md', '.json', '.xml', '.config', '.csproj', '.slnx', '.sln',
                 '.http', '.toml', '.properties', '.resx', '.settings', '.gradle', '.txt', '.ps1', '.bat',
                 '.html', '.css', '.js', '.pro', '.keep', '.gitignore')
# Archivos que nunca se enseñan aunque existan (secretos locales)
$nombresProhibidos = @('appsettings.Development.json', 'local.properties', 'secrets.json', 'CLAUDE.md', 'CLAUDE.local.md')

$tipos = @{
    '.html' = 'text/html; charset=utf-8'; '.css' = 'text/css; charset=utf-8'; '.js' = 'text/javascript; charset=utf-8'
    '.json' = 'application/json; charset=utf-8'; '.svg' = 'image/svg+xml'; '.png' = 'image/png'
    '.ico' = 'image/x-icon'; '.woff2' = 'font/woff2'; '.md' = 'text/plain; charset=utf-8'
}

$utf8 = New-Object System.Text.UTF8Encoding($false)

# ---------- Utilidades ----------

function RutaRelativa([string]$completa) {
    return $completa.Substring($raiz.Length).TrimStart('\', '/').Replace('\', '/')
}

function EsArchivoPermitido([string]$relativa) {
    $nombre = [System.IO.Path]::GetFileName($relativa)
    if ($nombresProhibidos -contains $nombre) { return $false }
    for ($i = 0; $i -lt $rutasExcluidas.Count; $i++) {
        if ($relativa.StartsWith($rutasExcluidas[$i])) { return $false }
    }
    $partes = $relativa.Split('/')
    for ($i = 0; $i -lt $partes.Count - 1; $i++) {
        if ($carpetasExcluidas -contains $partes[$i]) { return $false }
    }
    if ($partes.Count -eq 1) { return ($archivosRaiz -contains $nombre) }
    if (-not ($carpetasCodigo -contains $partes[0])) { return $false }
    $ext = [System.IO.Path]::GetExtension($nombre).ToLower()
    if ($ext -eq '' -and $nombre.StartsWith('.')) { $ext = $nombre.ToLower() }
    return ($extensiones -contains $ext) -or ($nombre -eq 'gradlew')
}

# Recorre una carpeta sin entrar en las excluidas
function RecorrerCarpeta([string]$carpeta, [System.Collections.ArrayList]$lista) {
    $entradas = Get-ChildItem -LiteralPath $carpeta -Force -ErrorAction SilentlyContinue
    for ($i = 0; $i -lt @($entradas).Count; $i++) {
        $e = @($entradas)[$i]
        if ($e.PSIsContainer) {
            if (-not ($carpetasExcluidas -contains $e.Name)) {
                $rel = RutaRelativa $e.FullName
                $excluida = $false
                for ($j = 0; $j -lt $rutasExcluidas.Count; $j++) {
                    if ($rel.StartsWith($rutasExcluidas[$j])) { $excluida = $true }
                }
                if (-not $excluida) { RecorrerCarpeta $e.FullName $lista }
            }
        }
        else {
            $rel = RutaRelativa $e.FullName
            if (EsArchivoPermitido $rel) {
                [void]$lista.Add([ordered]@{ ruta = $rel; bytes = $e.Length; modificado = $e.LastWriteTime.ToString('yyyy-MM-dd HH:mm') })
            }
        }
    }
}

function ListarArchivos() {
    $lista = New-Object System.Collections.ArrayList
    for ($i = 0; $i -lt $archivosRaiz.Count; $i++) {
        $p = Join-Path $raiz $archivosRaiz[$i]
        if (Test-Path -LiteralPath $p) {
            $f = Get-Item -LiteralPath $p -Force
            [void]$lista.Add([ordered]@{ ruta = $archivosRaiz[$i]; bytes = $f.Length; modificado = $f.LastWriteTime.ToString('yyyy-MM-dd HH:mm') })
        }
    }
    for ($i = 0; $i -lt $carpetasCodigo.Count; $i++) {
        $p = Join-Path $raiz $carpetasCodigo[$i]
        if (Test-Path -LiteralPath $p) { RecorrerCarpeta $p $lista }
    }
    return $lista
}

# Convierte una ruta relativa en completa comprobando que no se sale del repositorio
function RutaSegura([string]$relativa) {
    if ([string]::IsNullOrWhiteSpace($relativa)) { return $null }
    $limpia = $relativa.Replace('/', '\').TrimStart('\')
    $completa = [System.IO.Path]::GetFullPath((Join-Path $raiz $limpia))
    if (-not $completa.StartsWith($raiz, [System.StringComparison]::OrdinalIgnoreCase)) { return $null }
    if (-not (EsArchivoPermitido (RutaRelativa $completa))) { return $null }
    if (-not (Test-Path -LiteralPath $completa -PathType Leaf)) { return $null }
    return $completa
}

function Responder($ctx, [int]$estado, [string]$tipo, [byte[]]$bytes) {
    $r = $ctx.Response
    $r.StatusCode = $estado
    $r.ContentType = $tipo
    $r.Headers['Cache-Control'] = 'no-store'
    $r.ContentLength64 = $bytes.Length
    $r.OutputStream.Write($bytes, 0, $bytes.Length)
    $r.OutputStream.Close()
}

function ResponderTexto($ctx, [int]$estado, [string]$tipo, [string]$texto) {
    Responder $ctx $estado $tipo ($utf8.GetBytes($texto))
}

function ResponderJson($ctx, $objeto) {
    $json = ConvertTo-Json -InputObject $objeto -Depth 6 -Compress
    ResponderTexto $ctx 200 'application/json; charset=utf-8' $json
}

# ---------- Rutas de la "mini API" de la web ----------

function ApiBuscar($ctx) {
    $q = $ctx.Request.QueryString['q']
    $resultados = New-Object System.Collections.ArrayList
    if (-not [string]::IsNullOrWhiteSpace($q) -and $q.Length -ge 2) {
        $archivos = ListarArchivos
        $i = 0
        while ($i -lt $archivos.Count -and $resultados.Count -lt 400) {
            $rel = $archivos[$i].ruta
            if (-not $rel.StartsWith('estudio/')) {
                $lineas = [System.IO.File]::ReadAllLines((Join-Path $raiz $rel), $utf8)
                $n = 0
                while ($n -lt $lineas.Count -and $resultados.Count -lt 400) {
                    if ($lineas[$n].IndexOf($q, [System.StringComparison]::OrdinalIgnoreCase) -ge 0) {
                        $texto = $lineas[$n].Trim()
                        if ($texto.Length -gt 220) { $texto = $texto.Substring(0, 220) + '…' }
                        [void]$resultados.Add([ordered]@{ ruta = $rel; linea = $n + 1; texto = $texto })
                    }
                    $n++
                }
            }
            $i++
        }
    }
    ResponderJson $ctx $resultados
}

function ApiCambios($ctx) {
    $commits = New-Object System.Collections.ArrayList
    # Git escribe en UTF-8: si no se avisa, los acentos llegan mal
    [Console]::OutputEncoding = $utf8
    try {
        $salida = & git -C $raiz log -n 25 --name-only "--format=@@%h|%ad|%an|%s" --date=format:%Y-%m-%d 2>$null
        $actual = $null
        for ($i = 0; $i -lt @($salida).Count; $i++) {
            $l = [string]@($salida)[$i]
            if ($l.StartsWith('@@')) {
                $p = $l.Substring(2).Split('|', 4)
                $actual = [ordered]@{ hash = $p[0]; fecha = $p[1]; autor = $p[2]; mensaje = $p[3]; archivos = New-Object System.Collections.ArrayList }
                [void]$commits.Add($actual)
            }
            elseif ($l.Trim() -ne '' -and $actual -ne $null) {
                [void]$actual.archivos.Add($l.Trim())
            }
        }
    }
    catch { }
    $rama = ''
    try { $rama = [string](& git -C $raiz rev-parse --abbrev-ref HEAD 2>$null) } catch { }
    ResponderJson $ctx ([ordered]@{ rama = $rama; commits = $commits })
}

function Atender($ctx) {
    $ruta = [System.Uri]::UnescapeDataString($ctx.Request.Url.AbsolutePath)

    if ($ruta -eq '/api/estado') {
        ResponderJson $ctx ([ordered]@{ ok = $true; repositorio = [System.IO.Path]::GetFileName($raiz); hora = (Get-Date).ToString('HH:mm:ss') })
    }
    elseif ($ruta -eq '/api/archivos') {
        ResponderJson $ctx (ListarArchivos)
    }
    elseif ($ruta -eq '/api/archivo') {
        $completa = RutaSegura $ctx.Request.QueryString['ruta']
        if ($completa -eq $null) {
            ResponderTexto $ctx 404 'text/plain; charset=utf-8' 'No existe o no se puede abrir'
        }
        else {
            ResponderTexto $ctx 200 'text/plain; charset=utf-8' ([System.IO.File]::ReadAllText($completa, $utf8))
        }
    }
    elseif ($ruta -eq '/api/buscar') {
        ApiBuscar $ctx
    }
    elseif ($ruta -eq '/api/cambios') {
        ApiCambios $ctx
    }
    else {
        # Archivos de la propia web (estudio/)
        if ($ruta -eq '/') { $ruta = '/index.html' }
        $completa = [System.IO.Path]::GetFullPath((Join-Path $carpetaWeb ($ruta.TrimStart('/').Replace('/', '\'))))
        if ($completa.StartsWith($carpetaWeb, [System.StringComparison]::OrdinalIgnoreCase) -and (Test-Path -LiteralPath $completa -PathType Leaf)) {
            $ext = [System.IO.Path]::GetExtension($completa).ToLower()
            $tipo = $tipos[$ext]
            if ($tipo -eq $null) { $tipo = 'application/octet-stream' }
            Responder $ctx 200 $tipo ([System.IO.File]::ReadAllBytes($completa))
        }
        else {
            ResponderTexto $ctx 404 'text/plain; charset=utf-8' 'No encontrado'
        }
    }
}

# ---------- Arranque ----------

$listener = $null
$puerto = 5590
$arrancado = $false
while (-not $arrancado -and $puerto -le 5599) {
    try {
        $listener = New-Object System.Net.HttpListener
        $listener.Prefixes.Add("http://localhost:$puerto/")
        $listener.Start()
        $arrancado = $true
    }
    catch {
        $puerto++
    }
}
if (-not $arrancado) {
    Write-Host 'No se ha podido abrir ningún puerto entre 5590 y 5599.' -ForegroundColor Red
    exit 1
}

$url = "http://localhost:$puerto/"
Write-Host ''
Write-Host '  PROYECTADA · Web de estudio' -ForegroundColor Cyan
Write-Host '  Organiza. Colabora. Entrega.' -ForegroundColor Yellow
Write-Host ''
Write-Host "  Abierta en  $url"
Write-Host "  Código de   $raiz"
Write-Host '  Para cerrar: cierra esta ventana o pulsa Ctrl+C'
Write-Host ''

if ($env:PROYECTADA_SIN_NAVEGADOR -ne '1') { Start-Process $url }

try {
    while ($listener.IsListening) {
        # Se espera a trozos de medio segundo para que Ctrl+C funcione
        $pendiente = $listener.BeginGetContext($null, $null)
        while (-not $pendiente.AsyncWaitHandle.WaitOne(500)) { }
        $ctx = $listener.EndGetContext($pendiente)
        try {
            Atender $ctx
        }
        catch {
            try { ResponderTexto $ctx 500 'text/plain; charset=utf-8' ('Error: ' + $_.Exception.Message) } catch { }
        }
    }
}
finally {
    $listener.Stop()
    $listener.Close()
}
