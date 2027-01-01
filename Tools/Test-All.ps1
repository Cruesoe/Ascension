$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$failures = New-Object System.Collections.Generic.List[string]

if (-not (Test-Path (Join-Path $root '1.7\Assemblies\Ascension.dll'))) { $failures.Add('1.7\Assemblies\Ascension.dll is missing') }
[xml]$about = [IO.File]::ReadAllText((Join-Path $root 'About\About.xml'))
$versions = @($about.ModMetaData.supportedVersions.li)
if ($versions.Count -ne 1 -or $versions[0] -ne '1.7') { $failures.Add("About.xml supportedVersions should list only 1.7, not $($versions -join ', ')") }
$incompatible = @($about.ModMetaData.incompatibleWith.li)
foreach ($id in 'cruesoe.research.inflation', 'cruesoe.research.unified', 'ferny.noderesearch', 'ferny.pacingmanager', 'ferny.progressioncore') { if ($incompatible -notcontains $id) { $failures.Add("About.xml incompatibleWith does not list $id") } }

# Every def Ascension defines carries its prefix
$ownTypes = 'ResearchProjectDef', 'ThingDef', 'Ascension.Quests.QuestHoldDef'
$gateways = @{}
foreach ($file in Get-ChildItem (Join-Path $root 'Common') -Recurse -Filter '*.xml' | Where-Object { $_.FullName -match '\\Defs\\' }) {
    [xml]$x = [IO.File]::ReadAllText($file.FullName)
    foreach ($def in $x.Defs.ChildNodes) {
        if ($def.NodeType -ne 'Element' -or $ownTypes -notcontains $def.get_Name()) { continue }
        $name = $def.SelectSingleNode('defName').InnerText
        if (-not $name.StartsWith('Asc_')) { $failures.Add("$($file.Name): $name lacks the Asc_ prefix") }
        $gateway = $def.SelectSingleNode("modExtensions/li[@Class='Ascension.Eras.GatewayExtension']/targetLevel")
        if ($gateway) { $gateways[$gateway.InnerText] = $name }
    }
    foreach ($hold in $x.SelectNodes('//holds/li')) {
        if ($hold.era -notin 'Neolithic', 'Medieval', 'Industrial', 'Spacer', 'Ultra', 'Archotech') { $failures.Add("$($file.Name): $($hold.quest) is held until unknown era '$($hold.era)'") }
    }
}
# Each gateway is named after the era it completes
$completes = @{ Neolithic = 'Animal'; Medieval = 'Neolithic'; Industrial = 'Medieval'; Spacer = 'Industrial'; Ultra = 'Spacer'; Archotech = 'Ultra' }
foreach ($era in $completes.Keys) {
    if ($gateways[$era] -ne "Asc_$($completes[$era])Mastery") { $failures.Add("No gateway into $era named Asc_$($completes[$era])Mastery") }
}

# A file at the same path in two load folders replaces the other
[xml]$loadFolders = [IO.File]::ReadAllText((Join-Path $root 'LoadFolders.xml'))
$owner = @{}
foreach ($li in $loadFolders.SelectNodes('/loadFolders/v1.7/li')) {
    $folder = Join-Path $root ($li.InnerText.Trim().TrimStart('/'))
    if (-not (Test-Path $folder)) { $failures.Add("LoadFolders.xml lists missing folder $($li.InnerText)"); continue }
    foreach ($file in Get-ChildItem $folder -Recurse -File -Include '*.xml' | Where-Object { $_.FullName.Substring($folder.Length) -match '^\\(Defs|Patches)\\' }) {
        $rel = $file.FullName.Substring($folder.Length).ToLowerInvariant()
        if ($owner.ContainsKey($rel) -and $owner[$rel] -ne $li.InnerText) { $failures.Add("$rel is in both $($owner[$rel]) and $($li.InnerText)") }
        $owner[$rel] = $li.InnerText
    }
}

# Patches apply from the last folder to the first: Before must run first of all patches and After last
$patching = @($loadFolders.SelectNodes('/loadFolders/v1.7/li') | ForEach-Object { $_.InnerText.Trim('/', ' ') } | Where-Object { Test-Path (Join-Path $root "$_\Patches") })
if ($patching[0] -ne 'Common/After' -or $patching[-1] -ne 'Common/Before') { $failures.Add('LoadFolders.xml: Common/After must be the first folder with patches and Common/Before the last') }

# Translation keys use the mod's prefix
[xml]$keys = [IO.File]::ReadAllText((Join-Path $root 'Languages\English\Keyed\Ascension.xml'))
foreach ($k in $keys.LanguageData.ChildNodes) { if ($k.NodeType -eq 'Element' -and -not $k.get_Name().StartsWith('Ascension_')) { $failures.Add("Translation key $($k.get_Name()) lacks the Ascension_ prefix") } }

$code = (Get-ChildItem (Join-Path $root 'Source') -Recurse -Filter '*.cs' | Where-Object { $_.FullName -notmatch '\\obj\\' } | ForEach-Object { [IO.File]::ReadAllText($_.FullName) }) -join "`n"
foreach ($k in $keys.LanguageData.ChildNodes) {
    if ($k.NodeType -ne 'Element') { continue }
    $short = $k.get_Name() -replace '^Ascension_', '' -replace '^(EraLine_|Quest_).+$', '$1'
    if (-not $code.Contains("""Ascension_$short""") -and -not $code.Contains("Get(""$short""")) { $failures.Add("Translation key $($k.get_Name()) is not used") }
}

# Every held quest in a loaded folder has a name
foreach ($li in $loadFolders.SelectNodes('/loadFolders/v1.7/li')) {
    $defs = Join-Path $root "$($li.InnerText.Trim('/', ' '))\Defs\QuestHoldDefs"
    if (-not (Test-Path $defs)) { continue }
    foreach ($file in Get-ChildItem $defs -Recurse -Filter '*.xml') {
        foreach ($quest in ([xml][IO.File]::ReadAllText($file.FullName)).SelectNodes('//holds/li/quest')) {
            if (-not $keys.LanguageData.SelectSingleNode("Ascension_Quest_$($quest.InnerText)")) { $failures.Add("$($file.Name): $($quest.InnerText) has no Ascension_Quest_ name") }
        }
    }
}

# Masteries can't wait for research that needs a techprint, a grav engine, a mechanitor or content the difficulty hides
foreach ($member in 'TechprintCount', 'requireGravEngineInspected', 'requiresMechanitor', 'requiredAnalyzed', 'hideWhen') { if (-not $code.Contains("project.$member")) { $failures.Add("The masteries' required projects no longer check $member") } }

# Tribals' rituals stay on while its gateway isn't loaded, and the descriptions don't promise it
foreach ($file in Get-ChildItem (Join-Path $root 'Source\Eras\Tribals') -Filter 'Patch_*.cs') {
    if (-not [IO.File]::ReadAllText($file.FullName).Contains('GatewaysReplaceRituals')) { $failures.Add("$($file.Name) doesn't check that the Animal gateway is loaded") }
}
if (-not $loadFolders.SelectSingleNode("//li[@IfModActive='OskarPotocki.VFE.Tribals']")) {
    foreach ($file in 'About\About.xml', 'README.md', 'Docs\steam-description.txt') {
        if ([IO.File]::ReadAllText((Join-Path $root $file)) -match 'Expanded - Tribals') { $failures.Add("$file mentions Tribals, whose folder isn't loaded") }
    }
}

# The game gives this quest once, on inspecting the engine
if ((Get-ChildItem (Join-Path $root 'Common') -Recurse -Filter '*QuestHolds*.xml' | Select-String -SimpleMatch '<quest>GravEngine</quest>')) { $failures.Add('The GravEngine quest is held') }

if ($failures.Count) { $failures | ForEach-Object { Write-Host "FAIL: $_" }; throw "$($failures.Count) check(s) failed" }
"Test-All: $($gateways.Count) gateways, all checks passed"
