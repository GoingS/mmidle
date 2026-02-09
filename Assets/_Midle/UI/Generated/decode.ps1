$json = Get-Content 'E:\Projects\Midle\Assets\_Midle\UI\Generated\response.json' -Raw | ConvertFrom-Json
$bytes = [System.Convert]::FromBase64String($json.image.base64)
[System.IO.File]::WriteAllBytes('E:\Projects\Midle\Assets\_Midle\UI\Generated\UIPanel_Frame.png', $bytes)
Write-Host "Saved UIPanel_Frame.png"
