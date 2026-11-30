@echo off
title Free Crosshair - remove Game Bar widget
powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "Get-AppxPackage FreeCrosshair.GameBarWidget | Remove-AppxPackage; Write-Host 'Free Crosshair widget removed.'"
pause
