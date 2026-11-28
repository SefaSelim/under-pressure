$ErrorActionPreference='Stop'
$root='C:/Users/Selim/Desktop/Unity Projects/under-pressure'
$qa='C:/Users/Selim/AppData/Local/Temp/up_crew_1128/Stage'
New-Item -Force -ItemType Directory $qa | Out-Null
foreach ($part in @('Assets','ProjectSettings','Packages')) {
  robocopy "$root/$part" "$qa/$part" /E /R:1 /W:1 /NFL /NDL /NJH /NJS /NP | Out-Null
  if ($LASTEXITCODE -ge 8) { throw "Copy failed: $part" }
}
$proc=Start-Process -WindowStyle Hidden -FilePath 'C:/Program Files/Unity/Hub/Editor/6000.6.0f1/Editor/Unity.exe' -ArgumentList @('-batchmode','-nographics','-quit','-projectPath',$qa,'-logFile','C:/Users/Selim/AppData/Local/Temp/up_crew_1128/boot.log') -PassThru
$proc.Id