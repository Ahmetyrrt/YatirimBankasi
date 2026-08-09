<#
PowerShell script to sanitize repository before pushing to GitHub.
- Scans for common secrets
- Updates .gitignore
- Adds appsettings.example.json if missing
- Removes YatirimBankasi.Desktop/appsettings.json from git index (keeps local copy)
- Commits changes and optionally pushes

Run in repository root with PowerShell (run as normal user):
  pwsh ./scripts/sanitize_and_push.ps1
#>

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Run-Git {
    param([string[]]$Args)
    $psi = New-Object System.Diagnostics.ProcessStartInfo
    $psi.FileName = 'git'
    $psi.Arguments = $Args -join ' '
    $psi.RedirectStandardOutput = $true
    $psi.RedirectStandardError = $true
    $psi.UseShellExecute = $false
    $p = [System.Diagnostics.Process]::Start($psi)
    $out = $p.StandardOutput.ReadToEnd()
    $err = $p.StandardError.ReadToEnd()
    $p.WaitForExit()
    return @{ ExitCode = $p.ExitCode; StdOut = $out; StdErr = $err }
}

# 1) Ensure in git repo
$gitRootResult = Run-Git 'rev-parse --show-toplevel'
if ($gitRootResult.ExitCode -ne 0) {
    Write-Error "Not inside a git repository. Run this script from the repo root."
    exit 1
}
$repoRoot = $gitRootResult.StdOut.Trim()
Write-Host "Repository root: $repoRoot"
Set-Location $repoRoot

# 2) Scan for suspicious patterns
$patterns = @(
    'Tuna.Tuna_0505',
    'ayurt5264',
    '@gmail.com',
    'SMTP_PASS',
    'SMTP_USER',
    'DB_CONNECTION',
    'Password='
)

$hits = @()
foreach ($p in $patterns) {
    try {
        $res = Run-Git "grep -n --line-number --untracked -e `"$p`" -- ."
        if ($res.ExitCode -eq 0 -and $res.StdOut.Trim()) {
            $lines = $res.StdOut.Trim() -split "`n"
            $hits += $lines
        }
    } catch {
        # ignore
    }
}

if ($hits.Count -gt 0) {
    Write-Host "Potential secrets found in repository:" -ForegroundColor Yellow
    $hits | ForEach-Object { Write-Host $_ }
    $choice = Read-Host "Secrets found. Continue (will still remove appsettings.json from index) and commit? Type 'yes' to continue"
    if ($choice -ne 'yes') {
        Write-Host "Aborting. Fix secrets before pushing." -ForegroundColor Red
        exit 1
    }
} else {
    Write-Host "No obvious secrets found by quick scan." -ForegroundColor Green
}

# 3) Ensure .gitignore contains safe entries
$gitignorePath = Join-Path $repoRoot '.gitignore'
$gitignoreEntries = @('appsettings*.json','secrets.json','*.user','bin/','obj/','.idea/','.vs/')
if (-not (Test-Path $gitignorePath)) {
    Write-Host ".gitignore not found, creating." -ForegroundColor Cyan
    New-Item -Path $gitignorePath -ItemType File -Force | Out-Null
}
$existing = Get-Content $gitignorePath -ErrorAction SilentlyContinue
foreach ($entry in $gitignoreEntries) {
    if ($existing -notcontains $entry) {
        Add-Content -Path $gitignorePath -Value $entry
        Write-Host "Added $entry to .gitignore"
    }
}

# 4) Ensure appsettings.example.json exists
$examplePath = Join-Path $repoRoot 'appsettings.example.json'
if (-not (Test-Path $examplePath)) {
    $exampleJson = '{"ConnectionStrings":{"DefaultConnection":"Server=localhost;Database=YatirimBankasi;User=root;Password=YOUR_PASSWORD_HERE;"}}'
    Set-Content -Path $examplePath -Value $exampleJson
    Write-Host "Created appsettings.example.json"
}

# 5) Remove sensitive config from git index (keep local file)
$appsettingsRel = 'YatirimBankasi.Desktop/appsettings.json'
$appsettingsFull = Join-Path $repoRoot $appsettingsRel
if (Test-Path $appsettingsFull) {
    Write-Host "Backing up local appsettings.json to appsettings.json.bak" -ForegroundColor Yellow
    Copy-Item -Path $appsettingsFull -Destination "$appsettingsFull.bak" -Force

    Write-Host "Removing $appsettingsRel from git index (will keep local file)" -ForegroundColor Cyan
    $res = Run-Git "rm --cached --ignore-unmatch $appsettingsRel"
    if ($res.ExitCode -ne 0) { Write-Host $res.StdErr -ForegroundColor Red }
    else { Write-Host $res.StdOut }
} else {
    Write-Host "$appsettingsRel not present locally. Skipping git rm." -ForegroundColor DarkYellow
}

# 6) Stage changes and commit
Run-Git 'add .gitignore appsettings.example.json' | Out-Null
$commitMsg = 'Sanitize repo: remove sensitive config, add example and .gitignore'
$resCommit = Run-Git "commit -m `"$commitMsg`""
if ($resCommit.ExitCode -ne 0) {
    if ($resCommit.StdErr -match 'nothing to commit') { Write-Host 'No changes to commit.' }
    else { Write-Host $resCommit.StdErr -ForegroundColor Red }
} else {
    Write-Host $resCommit.StdOut -ForegroundColor Green
}

# 7) Push to remote (interactive)
$branchRes = Run-Git 'rev-parse --abbrev-ref HEAD'
$branch = $branchRes.StdOut.Trim()
$pushChoice = Read-Host "Push commits to origin/$branch now? (yes/no)"
if ($pushChoice -eq 'yes') {
    Write-Host "Pushing to origin/$branch..."
    $pushRes = Run-Git "push origin $branch"
    if ($pushRes.ExitCode -ne 0) { Write-Host $pushRes.StdErr -ForegroundColor Red }
    else { Write-Host $pushRes.StdOut -ForegroundColor Green }
} else {
    Write-Host "Skipped push. You can push manually with: git push origin $branch"
}

Write-Host "
DONE. If you need to remove secrets from git history, use BFG or git filter-repo. See README for guidance." -ForegroundColor Cyan
