# Reinstall the template locally
Push-Location -Path ".\ServerMod.Template"
dotnet new uninstall SPT.ServerMod.Template *>$null
dotnet new install .
Pop-Location
Write-Host "Template installed."
