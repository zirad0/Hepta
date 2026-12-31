$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$wi=New-Object -ComObject WindowsInstaller.Installer
$db=$wi.OpenDatabase((Join-Path $root 'build/Hepta.msi'),0)
function Read-MsiValue([string]$sql) {
    $view=$db.OpenView($sql)
    try {
        [void]$view.Execute()
        $record=$view.Fetch()
        if(!$record){throw "No result for $sql"}
        $record.StringData(1)
    } finally {[void]$view.Close()}
}
function Read-PropertyValue([string]$name){
    Read-MsiValue ('SELECT `Value` FROM `Property` WHERE `Property`='''+$name+'''')
}
if((Read-PropertyValue 'ProductVersion') -ne '1.1.0'){throw 'Incorrect version'}
if((Read-PropertyValue 'ProductCode') -ne '{AAA49BAB-F6E0-46C7-B026-A856688B42BC}'){throw 'Product identity mismatch'}
if((Read-PropertyValue 'UpgradeCode') -ne '{56167F75-F21A-4F83-AD87-E2A6C7253794}'){throw 'Upgrade identity mismatch'}
$max=Read-MsiValue 'SELECT `VersionMax` FROM `Upgrade` WHERE `ActionProperty`=''HEPTA_OLDPRODUCTS'''
$min=Read-MsiValue 'SELECT `VersionMin` FROM `Upgrade` WHERE `ActionProperty`=''HEPTA_OLDPRODUCTS'''
if([version]$max -ne [version]'1.1.0' -or [version]$min -ge [version]'1.0.0'){throw 'Upgrade interval mismatch'}
$previous=0
foreach($action in 'FindRelatedProducts','InstallInitialize','RemoveExistingProducts','InstallFiles','InstallFinalize'){
    $order=[int](Read-MsiValue ('SELECT `Sequence` FROM `InstallExecuteSequence` WHERE `Action`='''+$action+''''))
    if($order -le $previous){throw "Unexpected sequence for $action"}
    $previous=$order
}
'PASS MSI metadata, 1.0.0 upgrade interval and action order (static check only)'
