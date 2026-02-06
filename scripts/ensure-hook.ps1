$gitHooksPath = git rev-parse --git-path hooks 2>$null
if ($LASTEXITCODE -ne 0) {
    exit 0
}
$hookTarget = Join-Path $gitHooksPath "pre-commit"
$fragmentPath = Join-Path $PSScriptRoot "git-hooks\pre-commit-fragment.ps1"
if (-not (Test-Path $hookTarget)) {
    Copy-Item $fragmentPath $hookTarget
}
