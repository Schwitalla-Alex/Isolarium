# Glossar

**Abbild (Systemabbild)**
: Eine Kopie des laufenden Windows als virtuelle Festplatte (VHDX), erstellt mit Disk2vhd. Daraus lässt sich eine VM anlegen.

**Checkpoint**
: Ein festgehaltener Zustand einer VM, zu dem Sie später zurückkehren können – wie ein Sicherungspunkt. Kein Ersatz für eine Datensicherung.

**Default Switch**
: Ein virtueller Switch, den Windows mit Hyper-V automatisch anlegt. Darüber gelangen VMs über die Verbindung Ihres Rechners ins Internet.

**Disk2vhd**
: Kostenloses Programm von Microsoft (Sysinternals), das ein laufendes Windows in eine VHDX-Datei kopiert.

**Export (Hyper-V-Export)**
: Eine Sicherung einer VM samt Festplatten und Checkpoints in einem Ordner, angelegt mit „Exportieren“ im Hyper-V-Manager.

**Freigabe**
: Ein Ordner oder Laufwerk Ihres Rechners, das die Sandbox sehen darf. Standardmäßig nur lesbar.

**Gastsystem**
: Das Betriebssystem, das in einer VM läuft – im Unterschied zu Ihrem eigenen Windows, dem *Host*.

**Generation**
: Bauart einer Hyper-V-VM. Generation 2 (UEFI) für alle aktuellen Systeme, Generation 1 (BIOS) nur für sehr alte. Lässt sich nach dem Anlegen nicht mehr ändern.

**Hyper-V**
: Die in Windows 11 Pro, Enterprise und Education eingebaute Technik für virtuelle Maschinen.

**Hyper-V-Administratoren**
: Eine Benutzergruppe von Windows. Ihre Mitglieder dürfen Hyper-V steuern, ohne Administrator zu sein.

**ISO-Datei**
: Abbild einer Installations-DVD, zum Beispiel von Windows oder Linux. Dient als Installationsmedium einer VM.

**Profil (Sandbox-Profil)**
: Die gespeicherten Einstellungen einer Sandbox als `.wsb`-Datei.

**qemu-img**
: Werkzeug aus dem freien Programm QEMU, das Festplatten von VirtualBox und VMware umwandelt.

**Sandbox (Windows Sandbox)**
: Ein frisches, abgeschottetes Windows, das beim Beenden spurlos verschwindet.

**Secure Boot (Sicherer Start)**
: Schutz, der beim Start der VM nur signierte Startprogramme zulässt.

**SmartScreen**
: Schutzfunktion von Windows, die vor unbekannten, nicht signierten Programmen warnt.

**Switch (virtueller Switch)**
: Ein virtueller Netzwerkverteiler in Hyper-V, über den VMs ins Netzwerk gelangen.

**TPM (virtuelles TPM)**
: Ein Sicherheitsbaustein, den Windows 11 voraussetzt. Hyper-V stellt ihn der VM virtuell bereit.

**UAC (Benutzerkontensteuerung)**
: Die Rückfrage von Windows, bevor ein Programm mit Administratorrechten startet.

**Übernahme (aus VirtualBox oder VMware)**
: Eine VM aus VirtualBox oder VMware nach Hyper-V holen: Isolarium wandelt ihre Festplatten mit qemu-img in VHDX um und legt eine neue VM mit den gelesenen Werten an. Die Quelle wird nur gelesen.

**VHDX**
: Dateiformat für virtuelle Festplatten in Hyper-V. Eine *dynamisch wachsende* VHDX belegt nur so viel Platz wie ihr Inhalt.

**VM (virtuelle Maschine)**
: Ein vollständiger Computer, der als Programm auf Ihrem Rechner läuft.

**winget**
: Die Paketverwaltung von Windows, mit der Isolarium auf Wunsch Disk2vhd oder qemu-img installiert.

**.wsb-Datei**
: Konfigurationsdatei der Windows Sandbox. Ein Doppelklick startet die Sandbox mit diesen Einstellungen.
