#Requires -Version 7.0
$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath (Split-Path $PSScriptRoot)
$commit = git rev-parse HEAD
if ($LASTEXITCODE -or $commit -notmatch '^[a-f0-9]{40}$') { throw 'Cannot identify the source commit.' }
if (git status --porcelain --untracked-files=normal) { throw 'Package a clean checkout.' }
if ($LASTEXITCODE) { throw 'Cannot verify checkout.' }

$project = 'desktop/PageFortyTwo'
$version = ([xml](Get-Content "$project/PageFortyTwo.csproj" -Raw)).Project.PropertyGroup.Version
if ($version -notmatch '^[0-9]+\.[0-9]+\.[0-9]+(-[a-zA-Z0-9.-]+)?$') { throw 'Invalid project version.' }
$out = New-Item -ItemType Directory -Path "dist/$commit"
$publish = Join-Path $out.FullName 'publish'
dotnet publish $project -c Release -r win-x64 --self-contained false -p:DebugType=None -o $publish
if ($LASTEXITCODE) { throw 'Windows publish failed.' }

$expected = @(
    'PageFortyTwo.exe', 'PageFortyTwo.dll', 'PageFortyTwo.deps.json', 'PageFortyTwo.runtimeconfig.json',
    'START-HERE.txt', 'LICENSE.txt', 'DotNet-AppHost-LICENSE.txt', 'Fluent-Icons-LICENSE.txt',
    'PageFortyTwo.Storage.dll', 'Microsoft.Data.Sqlite.dll', 'SQLite-NOTICES.txt',
    'SQLitePCLRaw.batteries_v2.dll', 'SQLitePCLRaw.core.dll', 'SQLitePCLRaw.provider.e_sqlite3.dll', 'e_sqlite3.dll'
)
if (Compare-Object $expected (Get-ChildItem $publish -Force).Name -CaseSensitive) {
    throw 'Unexpected or missing files in the publish directory.'
}
$readme = Join-Path $publish 'START-HERE.txt'
$text = Get-Content $readme -Raw
$tag = "/archive/refs/tags/v$version.zip"
if (!$text.Contains($tag) -or !$text.Contains("Windows desktop v$version")) {
    throw 'Update START-HERE.txt to match the project version.'
}
Set-Content $readme $text.Replace($tag, "/archive/$commit.zip") -NoNewline -Encoding utf8

$name = "PageFortyTwo-$version-win-x64.zip"
$zip = Join-Path $out.FullName $name
[System.IO.Compression.ZipFile]::CreateFromDirectory($publish, $zip)
$archive = [System.IO.Compression.ZipFile]::OpenRead($zip)
try {
    if (Compare-Object $expected $archive.Entries.FullName -CaseSensitive) {
        throw 'Unexpected or missing files in the Windows package.'
    }
    if ($archive.Entries.Where({ $_.Length -eq 0 })) { throw 'Empty package entry.' }
} finally {
    $archive.Dispose()
}
$hash = (Get-FileHash $zip -Algorithm SHA256).Hash.ToLowerInvariant()
Set-Content (Join-Path $out.FullName 'SHA256SUMS.txt') "$hash  $name" -Encoding ascii
Write-Output "Windows candidate for $commit in $out"
