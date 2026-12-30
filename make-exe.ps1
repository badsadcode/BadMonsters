# Makes a version to try: a folder with BadMonsters.exe that needs nothing installed.
#   ./make-exe.ps1
# It always goes to the folder exe of this project, over the one before. Close the app first.
# The few libraries beside the EXE belong to it. Packed into it, they would be unpacked to the user's temp folder at every start.
param([string]$Out = "$PSScriptRoot/exe")
dotnet publish "$PSScriptRoot/src/BadMonsters.App" -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:DebugType=none -o $Out -v q
Get-ChildItem $Out -Filter *.pdb | Remove-Item
if ($LASTEXITCODE -eq 0) { Get-ChildItem $Out | Select-Object Name, @{ n = 'MB'; e = { [math]::Round($_.Length / 1MB, 1) } } }
