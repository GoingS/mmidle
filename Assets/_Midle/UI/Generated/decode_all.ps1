$files = @(
    @{json="response_tooltip.json"; png="UITooltip.png"},
    @{json="response_encounter.json"; png="UIEncounterFrame.png"},
    @{json="response_slot.json"; png="UISlot.png"},
    @{json="response_button.json"; png="UIButton.png"},
    @{json="response_healthbar.json"; png="UIHealthBar.png"}
)

$basePath = "E:\Projects\Midle\Assets\_Midle\UI\Generated"

foreach ($file in $files) {
    $jsonPath = Join-Path $basePath $file.json
    $pngPath = Join-Path $basePath $file.png

    if (Test-Path $jsonPath) {
        $json = Get-Content $jsonPath -Raw | ConvertFrom-Json
        $bytes = [System.Convert]::FromBase64String($json.image.base64)
        [System.IO.File]::WriteAllBytes($pngPath, $bytes)
        Write-Host "Saved $($file.png)"
    } else {
        Write-Host "Missing: $($file.json)"
    }
}
