using System.Management.Automation.Runspaces;

namespace Isolarium.HyperV;

/// <summary>
/// PowerShell-Skripte für den Hyper-V-Zugriff. Werte werden immer als Parameter übergeben,
/// nie in den Skripttext eingesetzt.
/// </summary>
internal static class HyperVScripts
{
    /// <summary>Hilfsfunktionen, die in jedem Runspace des Pools vorhanden sind.</summary>
    public static IEnumerable<SessionStateFunctionEntry> Functions =>
    [
        new("ConvertTo-HvmVmInfo", """
            process {
                [pscustomobject]@{
                    Id                   = $_.Id
                    Name                 = $_.Name
                    State                = $_.State.ToString()
                    Generation           = $_.Generation
                    ProcessorCount       = $_.ProcessorCount
                    MemoryAssigned       = $_.MemoryAssigned
                    MemoryStartup        = $_.MemoryStartup
                    DynamicMemoryEnabled = $_.DynamicMemoryEnabled
                    MemoryMinimum        = $_.MemoryMinimum
                    MemoryMaximum        = $_.MemoryMaximum
                    Uptime               = $_.Uptime
                    CPUUsage             = $_.CPUUsage
                    Path                 = $_.Path
                    Version              = $_.Version
                    Notes                = $_.Notes
                    ParentSnapshotId     = $_.ParentSnapshotId
                }
            }
            """),

        new("Get-HvmVm", """
            param([Guid]$Id)
            $vm = Get-VM -Id $Id -ErrorAction SilentlyContinue
            if (-not $vm) {
                Write-Error -Category ObjectNotFound -Message "Die VM mit der Id $Id wurde nicht gefunden."
            }
            $vm
            """),

        new("Get-HvmCheckpoint", """
            param($VM, [Guid]$CheckpointId)
            $snapshot = Get-VMSnapshot -VM $VM | Where-Object Id -eq $CheckpointId
            if (-not $snapshot) {
                Write-Error -Category ObjectNotFound -Message "Der Checkpoint mit der Id $CheckpointId wurde nicht gefunden."
            }
            $snapshot
            """),

        // Festplattendateien einer VM: angehängte Platten (auch aus Checkpoints) und die
        // Kette der Checkpoint-Differenzdateien (*.avhdx) bis zur eigentlichen Platte.
        // Übergeordnete Platten, die keine Checkpoint-Dateien sind (z. B. eine gemeinsam
        // genutzte Basis-VHDX), werden bewusst NICHT aufgenommen.
        new("Get-HvmDiskFiles", """
            param($VM)
            $drives = @(Get-VMHardDiskDrive -VM $VM)
            foreach ($snapshot in @(Get-VMSnapshot -VM $VM)) {
                $drives += @(Get-VMHardDiskDrive -VMSnapshot $snapshot)
            }
            $files = foreach ($drive in $drives) {
                if ($null -ne $drive.DiskNumber -or -not $drive.Path) { continue }  # Passthrough-Datenträger
                $path = $drive.Path
                while ($path) {
                    $path
                    if ([IO.Path]::GetExtension($path) -ne '.avhdx') { break }
                    $path = (Get-VHD -Path $path).ParentPath
                }
            }
            $files | Sort-Object -Unique
            """),
    ];

    /// <summary>Warnungen und Fehler aus den Hyper-V-Admin-Protokollen ab einem Zeitpunkt.</summary>
    public const string GetRecentEvents = """
        param([datetime]$Since)
        $filter = @{
            LogName   = 'Microsoft-Windows-Hyper-V-VMMS-Admin', 'Microsoft-Windows-Hyper-V-Worker-Admin'
            StartTime = $Since
            Level     = 1, 2, 3
        }
        Get-WinEvent -FilterHashtable $filter -ErrorAction SilentlyContinue |
            Sort-Object TimeCreated |
            Select-Object -First 30 |
            ForEach-Object {
                [pscustomobject]@{
                    Time    = $_.TimeCreated
                    Id      = $_.Id
                    Level   = $_.LevelDisplayName
                    LogName = ($_.LogName -replace '^Microsoft-Windows-Hyper-V-', '')
                    Message = $_.Message
                }
            }
        """;

    public const string GetHostInfo = """
        Get-VMHost | ForEach-Object {
            [pscustomobject]@{
                ComputerName          = $_.ComputerName
                VirtualMachinePath    = $_.VirtualMachinePath
                VirtualHardDiskPath   = $_.VirtualHardDiskPath
                LogicalProcessorCount = $_.LogicalProcessorCount
                MemoryCapacity        = $_.MemoryCapacity
            }
        }
        """;

    public const string GetVirtualMachines = "Get-VM | ConvertTo-HvmVmInfo";

    public const string GetSwitches = """
        Get-VMSwitch | ForEach-Object {
            [pscustomobject]@{ Id = $_.Id; Name = $_.Name; SwitchType = $_.SwitchType.ToString() }
        }
        """;

    public const string Start = "param([Guid]$Id) Start-VM -VM (Get-HvmVm -Id $Id)";

    // Wichtig: Stop-VM -Force schaltet die VM HART aus, wenn im Gast der Integrationsdienst
    // zum Herunterfahren fehlt. Deshalb wird er vorher geprüft (Id ist sprachunabhängig).
    // -Force selbst verhindert nur Rückfragen; Anwendungen im Gast haben bis zu fünf Minuten zum Speichern.
    public const string ShutDown = """
        param([Guid]$Id)
        $vm = Get-HvmVm -Id $Id
        $ic = Get-VMIntegrationService -VM $vm | Where-Object { $_.Id -like '*9F8233AC-BE49-4C79-8EE3-E7E1985B2077' }
        if (-not $ic -or -not $ic.Enabled -or $ic.PrimaryOperationalStatus.ToString() -ne 'Ok') {
            Write-Error -Category InvalidOperation -Message 'Der Integrationsdienst zum Herunterfahren ist im Gastsystem nicht verfügbar.'
        }
        Stop-VM -VM $vm -Force
        """;

    public const string TurnOff = "param([Guid]$Id) Stop-VM -VM (Get-HvmVm -Id $Id) -TurnOff -Force";

    public const string Pause = "param([Guid]$Id) Suspend-VM -VM (Get-HvmVm -Id $Id)";

    public const string Resume = "param([Guid]$Id) Resume-VM -VM (Get-HvmVm -Id $Id)";

    public const string GetDiskFiles = "param([Guid]$Id) Get-HvmDiskFiles -VM (Get-HvmVm -Id $Id)";

    public const string DeleteVm = """
        param([Guid]$Id, [bool]$DeleteDiskFiles)
        $vm = Get-HvmVm -Id $Id
        $files = @()
        if ($DeleteDiskFiles) { $files = @(Get-HvmDiskFiles -VM $vm) }

        $state = $vm.State.ToString()
        if ($state -like 'Running*' -or $state -like 'Paused*') {
            Stop-VM -VM $vm -TurnOff -Force
        }
        Remove-VM -VM $vm -Force

        $deleted = [Collections.Generic.List[string]]::new()
        $failed = [Collections.Generic.List[string]]::new()
        foreach ($file in $files) {
            # Hyper-V gibt die Dateien nach dem Entfernen u. U. erst mit kurzer Verzögerung frei.
            for ($try = 1; $try -le 10; $try++) {
                try {
                    if (Test-Path -LiteralPath $file) { Remove-Item -LiteralPath $file -Force -ErrorAction Stop }
                    $deleted.Add($file)
                    break
                } catch {
                    if ($try -eq 10) { $failed.Add("$file – $($_.Exception.Message)") }
                    else { Start-Sleep -Milliseconds 500 }
                }
            }
        }
        [pscustomobject]@{ Deleted = $deleted.ToArray(); Failed = $failed.ToArray() }
        """;

    public const string CreateVm = """
        param(
            [string]$Name, [string]$Path, [int]$Generation,
            [long]$MemoryStartupBytes, [bool]$DynamicMemory, [long]$MemoryMinimumBytes, [long]$MemoryMaximumBytes,
            [int]$ProcessorCount,
            [string]$DiskMode, [string]$NewVhdPath, [long]$NewVhdSizeBytes, [string]$ExistingVhdPath,
            [string]$SwitchName, [string]$IsoPath,
            [bool]$SecureBoot, [string]$SecureBootTemplate, [bool]$EnableTpm, [bool]$AutomaticCheckpoints,
            [bool]$NoNetworkAdapter, [string[]]$AdditionalVhdPaths)

        $newVm = @{ Name = $Name; Generation = $Generation; MemoryStartupBytes = $MemoryStartupBytes }
        # Ohne -Path legt Hyper-V die Konfiguration im eigenen Standardspeicherort ab.
        if ($Path) { $newVm.Path = $Path }
        if ($SwitchName -and -not $NoNetworkAdapter) { $newVm.SwitchName = $SwitchName }
        switch ($DiskMode) {
            'New'      { $newVm.NewVHDPath = $NewVhdPath; $newVm.NewVHDSizeBytes = $NewVhdSizeBytes }
            'Existing' { $newVm.VHDPath = $ExistingVhdPath }
            default    { $newVm.NoVHD = $true }
        }

        $vm = New-VM @newVm
        try {
            Set-VMProcessor -VM $vm -Count $ProcessorCount
            # Hyper-V schaltet automatische Checkpoints für neue VMs ein – hier immer ausdrücklich setzen.
            Set-VM -VM $vm -AutomaticCheckpointsEnabled $AutomaticCheckpoints
            # "Kein Netzwerk": New-VM legt immer eine Netzwerkkarte an – hier wieder entfernen.
            if ($NoNetworkAdapter) { Get-VMNetworkAdapter -VM $vm | Remove-VMNetworkAdapter }

            # Weitere Platten (übernommene VM): Generation 1 hat ab Werk keinen SCSI-Controller.
            foreach ($extra in @($AdditionalVhdPaths | Where-Object { $_ })) {
                if ($Generation -eq 1) {
                    if (-not (Get-VMScsiController -VM $vm)) { Add-VMScsiController -VM $vm }
                    Add-VMHardDiskDrive -VM $vm -ControllerType SCSI -Path $extra
                } else {
                    Add-VMHardDiskDrive -VM $vm -Path $extra
                }
            }

            if ($DynamicMemory) {
                Set-VMMemory -VM $vm -DynamicMemoryEnabled $true -MinimumBytes $MemoryMinimumBytes `
                    -StartupBytes $MemoryStartupBytes -MaximumBytes $MemoryMaximumBytes
            } else {
                Set-VMMemory -VM $vm -DynamicMemoryEnabled $false -StartupBytes $MemoryStartupBytes
            }

            $dvd = $null
            if ($IsoPath) {
                if ($Generation -eq 2) {
                    $dvd = Add-VMDvdDrive -VM $vm -Path $IsoPath -Passthru
                } else {
                    # Generation 1 bringt bereits ein DVD-Laufwerk mit (IDE 1:0) und startet zuerst davon.
                    $dvd = Get-VMDvdDrive -VM $vm | Select-Object -First 1
                    if ($dvd) { Set-VMDvdDrive -VMDvdDrive $dvd -Path $IsoPath }
                    else { Add-VMDvdDrive -VM $vm -Path $IsoPath }
                }
            }

            if ($Generation -eq 2) {
                if ($SecureBoot) {
                    Set-VMFirmware -VM $vm -EnableSecureBoot On -SecureBootTemplate $SecureBootTemplate
                } else {
                    Set-VMFirmware -VM $vm -EnableSecureBoot Off
                }
                if ($EnableTpm) {
                    Set-VMKeyProtector -VM $vm -NewLocalKeyProtector
                    Enable-VMTPM -VM $vm
                }
                if ($dvd) { Set-VMFirmware -VM $vm -FirstBootDevice $dvd }
            }

            Get-VM -Id $vm.Id | ConvertTo-HvmVmInfo
        }
        catch {
            # Aufräumen: halb angelegte VM und die eben erzeugte VHDX wieder entfernen.
            $err = $_
            Remove-VM -VM $vm -Force -ErrorAction SilentlyContinue
            if ($DiskMode -eq 'New' -and $NewVhdPath -and (Test-Path -LiteralPath $NewVhdPath)) {
                Remove-Item -LiteralPath $NewVhdPath -Force -ErrorAction SilentlyContinue
            }
            throw $err
        }
        """;

    /// <summary>VHD → dynamische VHDX. Convert-VHD liest die Quelle nur.</summary>
    public const string ConvertVhd = """
        param([string]$Path, [string]$DestinationPath)
        if (Test-Path -LiteralPath $DestinationPath) {
            Write-Error -Category ResourceExists -Message "Die Datei $DestinationPath gibt es schon."
        }
        Convert-VHD -Path $Path -DestinationPath $DestinationPath -VHDType Dynamic
        """;

    /// <summary>Parameter für Compare-VM je nach Importart (gemeinsam für Prüfen und Importieren).</summary>
    private const string CompareParameters = """
        $compare = @{ Path = $Path }
        if ($Mode -eq 'CopyWithNewId') {
            $compare.Copy = $true
            $compare.GenerateNewId = $true
            $compare.VirtualMachinePath = $VmPath
            $compare.SnapshotFilePath = $VmPath
            $compare.SmartPagingFilePath = $VmPath
            $compare.VhdDestinationPath = $VhdPath
        } else {
            $compare.Register = $true
        }
        $report = Compare-VM @compare
        # Nicht $adapters nennen: PowerShell unterscheidet keine Groß-/Kleinschreibung, das würde den Parameter $Adapters überschreiben.
        $planAdapters = @(Get-VMNetworkAdapter -VM $report.VM)
        """;

    public const string CompareImport = """
        param([string]$Path, [string]$Mode, [string]$VmPath, [string]$VhdPath)
        """ + CompareParameters + """

        # Der Bericht enthält eigene Kopien der Adapter-Objekte – Zuordnung über die Id.
        # 33012 = Switch nicht gefunden; SwitchName ist dann leer, der Name steht nur in der Meldung.
        function Get-HvmAdapterIndex($source) {
            for ($i = 0; $i -lt $planAdapters.Count; $i++) {
                if ($source -and $source.Id -and $source.Id -eq $planAdapters[$i].Id) { return $i }
            }
            -1
        }
        $missing = @{}
        foreach ($issue in $report.Incompatibilities) {
            $index = Get-HvmAdapterIndex $issue.Source
            if ($index -ge 0 -and $issue.MessageId -eq 33012) {
                $name = if ($issue.Message -match '["„“»]([^"„“”«»]+)["“”«]') { $Matches[1] } else { $null }
                $missing[$index] = $name
            }
        }
        [pscustomobject]@{
            Name       = $report.VM.Name
            Id         = $report.VM.Id
            Generation = $report.VM.Generation
            Adapters   = @(for ($i = 0; $i -lt $planAdapters.Count; $i++) {
                [pscustomobject]@{
                    Index         = $i
                    Name          = $planAdapters[$i].Name
                    SwitchName    = if ($missing.ContainsKey($i)) { $missing[$i] } else { $planAdapters[$i].SwitchName }
                    SwitchMissing = $missing.ContainsKey($i)
                }
            })
            Issues     = @($report.Incompatibilities | ForEach-Object {
                $index = Get-HvmAdapterIndex $_.Source
                [pscustomobject]@{
                    MessageId    = [long]$_.MessageId
                    Message      = $_.Message
                    AdapterIndex = if ($index -ge 0) { $index } else { $null }
                }
            })
        }
        """;

    public const string ImportVm = """
        param([string]$Path, [string]$Mode, [string]$VmPath, [string]$VhdPath, [string[]]$Adapters, [string]$NewName)
        """ + CompareParameters + """

        for ($i = 0; $i -lt $planAdapters.Count; $i++) {
            $choice = if ($Adapters -and $i -lt $Adapters.Count) { $Adapters[$i] } else { 'keep:' }
            if ($choice -eq 'remove:') {
                Remove-VMNetworkAdapter -VMNetworkAdapter $planAdapters[$i]
            } elseif ($choice.StartsWith('connect:')) {
                Connect-VMNetworkAdapter -VMNetworkAdapter $planAdapters[$i] -SwitchName $choice.Substring(8)
            }
        }

        $report = Compare-VM -CompatibilityReport $report
        if ($report.Incompatibilities.Count -gt 0) {
            $text = ($report.Incompatibilities | ForEach-Object { "$($_.MessageId): $($_.Message)" }) -join [Environment]::NewLine
            Write-Error -Category InvalidOperation -Message "Der Import ist so nicht möglich:$([Environment]::NewLine)$text"
        }

        $vm = Import-VM -CompatibilityReport $report
        if ($NewName -and $NewName -ne $vm.Name) { Rename-VM -VM $vm -NewName $NewName }
        Get-VM -Id $vm.Id | ConvertTo-HvmVmInfo
        """;

    public const string GetCheckpoints = """
        param([Guid]$Id)
        Get-VMSnapshot -VM (Get-HvmVm -Id $Id) | ForEach-Object {
            [pscustomobject]@{
                Id               = $_.Id
                Name             = $_.Name
                CreationTime     = $_.CreationTime
                ParentSnapshotId = $_.ParentSnapshotId
                SnapshotType     = $_.SnapshotType.ToString()
            }
        }
        """;

    public const string CreateCheckpoint = "param([Guid]$Id, [string]$Name) Checkpoint-VM -VM (Get-HvmVm -Id $Id) -SnapshotName $Name";

    public const string ApplyCheckpoint = """
        param([Guid]$Id, [Guid]$CheckpointId)
        $snapshot = Get-HvmCheckpoint -VM (Get-HvmVm -Id $Id) -CheckpointId $CheckpointId
        Restore-VMSnapshot -VMSnapshot $snapshot -Confirm:$false
        """;

    public const string DeleteCheckpoint = """
        param([Guid]$Id, [Guid]$CheckpointId)
        $snapshot = Get-HvmCheckpoint -VM (Get-HvmVm -Id $Id) -CheckpointId $CheckpointId
        Remove-VMSnapshot -VMSnapshot $snapshot -Confirm:$false
        """;
}
