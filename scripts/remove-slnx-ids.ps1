# remove-slnx-ids.ps1
[Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)

Get-ChildItem -Recurse -Filter *.slnx | ForEach-Object {
    [xml]$xml = Get-Content $_.FullName -Raw

    # Remove Id from Project
    $projectNodes = $xml.SelectNodes('//Project[@Id]')
    foreach ($node in $projectNodes) {
        $node.RemoveAttribute('Id')
    }

    # Remove Id from Folder
    $folderNodes = $xml.SelectNodes('//Folder[@Id]')
    foreach ($node in $folderNodes) {
        $node.RemoveAttribute('Id')
    }

    $xml.Save($_.FullName)
    Write-Host "✅ Removed Ids from $($_.FullName)"
}
