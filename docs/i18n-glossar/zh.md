## Chinesisch, vereinfacht (zh)

Verbindliche Begriffe und Regeln für die chinesische Oberfläche von Isolarium (vereinfachte Schriftzeichen, Festland,
neutrale Kultur `zh` = 中文（简体）, wie in StudyScope). Grundlage sind `docs/i18n-glossar.md` und das chinesische
Glossar von StudyScope (Anrede, Satzzeichen, Leerraum, Zählwörter). Übersetzt wird aus der englischen Fassung
(`*.en.resx`), der deutsche Text klärt die Bedeutung; Vorbild sind der Microsoft-Styleguide für Chinesisch
(vereinfacht) sowie Windows 11 und der Hyper-V-Manager in zh-CN. Die Texte sind maschinell übersetzt und nicht von
Muttersprachlern durchgesehen. Traditionelle Systeme (zh-TW, zh-HK, zh-MO, zh-Hant) bekommen Englisch; 中文（简体）
lässt sich von Hand wählen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | „你“ wie im Microsoft-Styleguide und in Windows 11 (nicht „您“). Meldungen bevorzugt unpersönlich („无法启动虚拟机。“, „文件不存在。“). „请“ nur in Anweisungen („请选择其他文件夹。“), nicht in jeder Meldung. „To fix:“ heißt einheitlich „解决方法：“. |
| Knöpfe und Menübefehle | Knappe Verben bzw. Verb + Objekt wie im Hyper-V-Manager: „启动“, „关机“, „关闭“, „暂停“, „恢复“, „连接“, „编辑“, „删除“, „刷新“, „新建虚拟机“. Überschriften, Reiter, Spalten als Substantiv („概述“, „检查点“, „状态“). Laufende Vorgänge mit „正在…“ + „…“: „正在启动…“, „正在检查…“. Abgeschlossen mit „已…“: „已删除检查点。“. Fragen in Dialogtiteln: „删除虚拟机“{name}”？“. |
| Satzzeichen | Im chinesischen Text **vollbreit**: ，。：；！？（）、. Kein Leerzeichen vor oder nach vollbreiten Satzzeichen. „、“ zwischen gleichrangigen Wörtern. Lateinische Zeichen bleiben in Pfaden, Befehlen, Dateifiltern, Listen unzulässiger Zeichen und Kennungen. Klammern im Satz immer vollbreit （…）; halbbreit nur für Tastenkürzel „(_V)“. |
| Anführungszeichen | “…” (U+201C/U+201D), verschachtelt ‘…’. Namen von Knöpfen, Menüs, Dateien, VMs in “…”. Nie gerades `"` im Fließtext (nur in Listen unzulässiger Zeichen); kein gerades `'` (ICU-Literal). |
| Leerraum (Microsoft-Regel) | **Ein halbbreites Leerzeichen** zwischen chinesischen Zeichen und lateinischen Wörtern, Ziffern oder Platzhaltern: „Hyper-V 管理器“, „{count} 个检查点“, „Windows 功能“. **Kein** Leerzeichen neben vollbreiten Satzzeichen, zwischen Zahl und „%“ und innerhalb lateinischer Kennungen. |
| Auslassung | „…“ (U+2026) **direkt am Wort**, ohne Leerzeichen (wie Windows und StudyScope; abweichend vom Original mit „ …“): „浏览…“, „正在检查…“. Steht ein Tastenkürzel dabei, kommt es davor: „新建(_C)…“. |
| Tastenkürzel `_` | Wie in Windows zh-CN **hinter dem Text** in halbbreiten Klammern mit dem lateinischen Großbuchstaben aus dem Englischen: „虚拟机(_V)“, „沙盒(_S)“, „系统映像(_I)“; Untermenü VM „新建(_C)…“, „导入 Hyper-V 导出(_I)…“, „从 VirtualBox/VMware 迁移(_V)…“; Sandbox „新建配置文件(_N)…“, „添加现有配置文件（.wsb）(_E)…“; Abbild „新建(_C)…“, „添加现有映像(_E)…“; Beschriftung „配置文件名称(_P)“. Genau ein `_` je Text. |
| Zahlen | Nur über Platzhalter (`{count}`, `#`), Format über die Kultur. Einheiten lateinisch („MB“, „GB“) mit Leerzeichen nach der Zahl. |
| Einzahl/Mehrzahl (CLDR zh) | Nur die Kategorie **`other`** (`=0`/`=1` zusätzlich erlaubt): `{count, plural, other {# 个检查点}}`. Zählwort in die Phrase: 台 (虚拟机: „# 台虚拟机“), 个 (检查点、文件、文件夹、磁盘、处理器、错误、警告、配置文件、快照), 块 (硬盘: „# 块磁盘“ – einheitlich „个磁盘“ verwenden), 天 („# 天“), 项 (Einträge, Prüfungen). |
| Abkürzungen | Ausschreiben: z. B. → „例如“; ca. → „约“; höchstens → „最多“; mindestens → „至少“. |
| Tastennamen | Lateinisch wie im chinesischen Windows: Ctrl, Shift, Alt, Enter, Esc, Delete, F5; Leertaste „空格键“; Kombinationen wie im Original. |
| Pfeile, Menüpfade | „→“ in Menüpfaden des Originals wird zu „›“ („帮助 › …“). Symbole ✓ ⚠ ❤ • · ▸ an derselben Stelle wie im Original. |
| Platzhalter, ICU | Namen und Anzahl unverändert, Reihenfolge frei; `select`/`plural`-Struktur erhalten. Namen (`{name}`, `{file}`, `{path}`, `{switch}`, `{vm}`) in “…” oder nach Doppelpunkt. |
| Steuerzeichen | Keine Bidi- oder Steuerzeichen, keine geschützten Leerzeichen oder Bindestriche (Microsoft YaHei UI hat U+2011 nicht). |
| Länge | Chinesisch ist meist kürzer als Englisch; Knöpfe und Spalten knapp („代“, „处理器“, „CPU 使用率“). |
| Schrift | Die App schreibt in Segoe UI; chinesische Zeichen kommen über den Schriftersatz von WPF aus Microsoft YaHei UI (siehe `docs/Entscheidungen.md`, „Welle 4“). |

### Tasten

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | 空格键 | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| F5 | F5 | F5 | „重新加载列表 (F5)“ – im Satz „（F5）“ |
| Doppelklick | double-click | 双击 | |

### Nicht übersetzt

- Produkt- und Dienstnamen: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`, Disk2vhd, Sysinternals
  Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`, BitLocker, GitHub, PayPal, Ko-fi,
  Google Pay, Apple Pay, Google Drive, Apache License 2.0, VMware Tools, VirtualBox Guest Additions, Microsoft.
- „Default Switch“; Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, EFI,
  MBR, GPT, NTFS, exFAT, FAT32, UNC, UAC, vGPU, IBAN, BIC, SEPA, MB, GB.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“), die
  Ordner „Virtual Machines“ (Hyper-V-Export) und „Snapshots“ (VirtualBox).
- Elementnamen der `.wsb`-Datei („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), die Secure-Boot-Vorlagen
  „Microsoft Windows“ und „Microsoft UEFI Certificate Authority“.
- Pfade, Befehle, Dateinamen und Kennungen in Platzhaltern; Beispielpfad „C:\Users\WDAGUtilityAccount\Desktop\…“.
- **Namen, die Isolarium außerhalb der App speichert** (Vorschlag „Neue virtuelle Maschine“, Checkpoint-Name, Ordner auf
  dem Desktop der Sandbox `Desktop_*`): übersetzen; Zeichen, die in Dateinamen verboten sind, vermeiden.

### Begriffe

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | 虚拟机 | Zählwort 台; auf engen Knöpfen nie „VM“ allein |
| Checkpoint | checkpoint | 检查点 | wie Hyper-V-Manager zh-CN |
| Checkpoint anwenden | apply checkpoint | 应用检查点 | Knopf „应用“ |
| Sandbox (Eintrag) | sandbox | 沙盒 | |
| Windows Sandbox (Feature) | Windows Sandbox | Windows 沙盒 | wie im chinesischen Windows |
| Sandbox-Profil | sandbox profile | 沙盒配置文件 | kurz „配置文件“ |
| Freigabe (Ordner für die Sandbox) | shared folder | 共享文件夹 | |
| Startbefehl (nach der Anmeldung) | logon command | 登录命令 | |
| Systemabbild | system image | 系统映像 | |
| Abbild (VHDX eines Systems) | image | 映像 | |
| Festplatte (virtuelle) | hard disk | 硬盘 | „虚拟硬盘“; kurz „磁盘“ |
| Differenzplatte | differencing disk | 差异磁盘 | |
| Snapshot (VirtualBox/VMware) | snapshot | 快照 | |
| Volume | volume | 卷 | |
| Laufwerk | drive | 驱动器 | optisch „光驱“, USB „USB 驱动器“ |
| Netzlaufwerk | network drive | 网络驱动器 | „映射的网络驱动器“ |
| Generation 1/2 | generation | 代 | „第 1 代“, „第 2 代虚拟机“; Spalte und Feld „代“ wie Hyper-V (nicht „代数“ = Algebra) |
| Arbeitsspeicher | memory | 内存 | |
| Arbeitsspeicher beim Start | startup memory | 启动内存 | |
| dynamischer Arbeitsspeicher | dynamic memory | 动态内存 | |
| Prozessor | processor | 处理器 | „逻辑处理器“ |
| Prozessorlast | CPU usage | CPU 使用率 | |
| Sicherer Start | Secure Boot | 安全启动 | |
| virtueller Switch | virtual switch | 虚拟交换机 | Typen „外部 / 内部 / 专用“ |
| Netzwerkkarte | network adapter | 网络适配器 | |
| Integrationsdienste | integration services | 集成服务 | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Hyper-V Administrators | Gruppenname wie im chinesischen Windows – bitte prüfen; im Satz „“Hyper-V Administrators”组“ |
| Starten | start | 启动 | Status „正在启动…“ |
| Herunterfahren | shut down | 关机 | wie Hyper-V-Manager; Status „正在关机…“ |
| Ausschalten | turn off | 关闭 | wie Hyper-V-Manager (sofort, wie Stecker ziehen) – Tooltip erklärt den Unterschied |
| Anhalten | pause | 暂停 | |
| Fortsetzen | resume | 恢复 | |
| Verbinden (Konsole) | connect | 连接 | „连接…“ |
| Aktualisieren | refresh | 刷新 | |
| Laufzeit | uptime | 运行时间 | |
| Übersicht | overview | 概述 | |
| Übernahme (aus VirtualBox/VMware) | adopt | 迁移 | „从 VirtualBox/VMware 迁移“ |
| Import (Hyper-V-Export) | import | 导入 | „导入 Hyper-V 导出“ |
| Umwandlung | conversion | 转换 | |
| Prüfung | check | 检查 | Knopf „重新检查“ |
| Schreibzugriff / nur lesbar | write access / read-only | 写入权限 / 只读 | |
| Zwischenablage | clipboard | 剪贴板 | |
| Isolarium unterstützen | Support Isolarium | 支持 Isolarium | |
| Überweisung | bank transfer | 银行转账 | |
| Übersetzungsfehler melden | Report a translation error | 报告翻译错误 | |

Weitere feste Formen:

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| Neu | New | 新建 | Knopf „+ 新建“ |
| Bearbeiten | Edit | 编辑 | |
| Löschen / Eintrag entfernen | Delete / Remove entry | 删除 / 移除条目 | |
| Erneut prüfen | Check again | 重新检查 | |
| Beenden (Sandbox) | Stop | 停止 | |
| Hilfe | Help | 帮助 | |
| Abbrechen / Schließen / OK | Cancel / Close / OK | 取消 / 关闭 / 确定 | |
| Durchsuchen … | Browse … | 浏览… | |
| Gruppenrichtlinie | Group Policy | 组策略 | |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | 启用或关闭 Windows 功能 | wie Windows zh-CN |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Hyper-V 管理工具 | |
| Hyper-V-Manager | Hyper-V Manager | Hyper-V 管理器 | |
| Datei-Explorer | File Explorer | 文件资源管理器 | |
| Desktop | desktop | 桌面 | |
| Papierkorb | Recycle Bin | 回收站 | |
| UAC-Abfrage | UAC prompt | UAC 提示 | |
| Firmware | firmware | 固件 | |
| Gastbetriebssystem | guest operating system | 来宾操作系统 | |
| Kennung (ID) | ID | ID | „使用新 ID 复制“ |
| Kein Netzwerk | No network | 无网络 | |
| Ohne Installationsmedium | No installation media | 无安装介质 | |
| Fehler / Warnung / Info | Error / Warning / Info | 错误 / 警告 / 信息 | |
| Tag (Laufzeit) | day | 天 | |
| Datei / Ordner | file / folder | 文件 / 文件夹 | |
| Konto (Benutzer) | account | 帐户 | Benutzerkonten wie in Windows („用户帐户控制“, „将我的帐户添加到…“) |
| Konto (Geld) | account | 账户 | Bank- und PayPal-Konto im Spendenfenster („账户持有人“, „PayPal 账户“); nie für Benutzerkonten |
| Pfad | path | 路径 | |
| Spende / spenden | donation / donate | 捐赠 | |
