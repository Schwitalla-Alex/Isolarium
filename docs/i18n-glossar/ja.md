## Japanisch (ja)

Verbindliche Begriffe und Regeln für die japanische Oberfläche von Isolarium (Kultur `ja`). Grundlage sind
`docs/i18n-glossar.md` und das japanische Glossar von StudyScope (Stil, Katakana, Satzzeichen, Leerraum, Zählwörter).
Übersetzt wird aus der englischen Fassung (`*.en.resx`), der deutsche Text klärt die Bedeutung; Vorbild sind der
Microsoft-Styleguide für Japanisch sowie Windows 11 und der Hyper-V-Manager in ja-JP. Die Texte sind maschinell
übersetzt und nicht von Muttersprachlern durchgesehen.

### Grundregeln

| Thema | Regel |
|---|---|
| Stil | Sätze (Meldungen, Hinweise, Erklärungen) im höflichen です/ます-Stil („仮想マシンを起動できませんでした。“, „別のフォルダーを選択してください。“). Keine Anrede „あなた“; Subjekt weglassen. Kein übertriebenes Keigo. „To fix:“ heißt einheitlich „解決方法:“. |
| Knöpfe und Menübefehle | Knapp wie im Hyper-V-Manager, Substantiv bzw. Verbstamm ohne ます: „起動“, „シャットダウン“, „停止“, „一時停止“, „再開“, „接続“, „編集“, „削除“, „最新の情報に更新“, „仮想マシンの作成“. Überschriften, Reiter, Spalten als Substantiv („概要“, „チェックポイント“, „状態“). Laufende Vorgänge mit „…中…“: „起動中…“, „確認中…“. Fragen in Dialogtiteln: „仮想マシン「{name}」を削除しますか?“. |
| Katakana-Langvokal | Microsoft-Regel: ー am Wortende bei -er/-or/-ar/-y: コンピューター, ユーザー, フォルダー, サーバー, アダプター, フィルター, エクスプローラー. Ausnahmen wie Microsoft: メモリ, ライブラリ, ディレクトリ, エントリ, カテゴリ, プロセッサ, ドライバー (mit ー). |
| Satzzeichen | 、 und 。 (vollbreit). Fragezeichen und Ausrufezeichen wie in Windows 11 ja-JP halbbreit „?“/„!“. Doppelpunkt halbbreit „:“ bei Beschriftungen. Mittelpunkt „・“ für Aufzählungen von Begriffen. Schrägstrich „/“ halbbreit. Lateinische Zeichen bleiben in Pfaden, Befehlen, Dateifiltern, Listen unzulässiger Zeichen und Kennungen. |
| Klammern | Halbbreite Klammern ( ) wie in Windows ja-JP; im Satz mit halbbreitem Leerzeichen davor und danach, nicht vor Satzzeichen („チェックポイント (Compare-VM)“). Vollbreite （） nicht verwenden. |
| Anführungszeichen | 「…」, verschachtelt 『…』. Namen von Knöpfen, Menüs, Dateien, VMs in 「…」 (die Oberflächenelemente nicht in [ ], damit es mit den Platzhaltern einheitlich bleibt). Nie gerades `"` im Fließtext (nur in Listen unzulässiger Zeichen); kein gerades `'` (ICU-Literal). |
| Leerzeichen | Wie im Microsoft-Styleguide für Japanisch und im Hyper-V-Manager ja-JP **ein halbbreites Leerzeichen** zwischen japanischem Text und lateinischen Wörtern, Ziffern oder Platzhaltern („Hyper-V マネージャー“, „{count} 個のチェックポイント“, „第 2 世代“) – abweichend von StudyScope. **Kein** Leerzeichen neben vollbreiten Satzzeichen und 「」 („「{name}」を削除しますか?“), zwischen Zahl und „%“. Microsoft-Komposita aus zwei Katakana-Wörtern behalten das Leerzeichen („ハード ディスク“, „ネットワーク アダプター“, „セキュア ブート“, „システム イメージ“). |
| Auslassung | „…“ (U+2026) **direkt am Wort**, ohne Leerzeichen (wie Windows und StudyScope; abweichend vom Original mit „ …“): „参照…“, „確認中…“. Steht ein Tastenkürzel dabei, kommt es davor: „新規作成(_C)…“. |
| Tastenkürzel `_` | Wie in Windows ja-JP **hinter dem Text** in halbbreiten Klammern mit dem lateinischen Großbuchstaben aus dem Englischen: „仮想マシン(_V)“, „サンドボックス(_S)“, „システム イメージ(_I)“; Untermenü VM „新規作成(_C)…“, „Hyper-V エクスポートのインポート(_I)…“, „VirtualBox/VMware からの移行(_V)…“; Sandbox „新しいプロファイル(_N)…“, „既存のプロファイルを追加 (.wsb)(_E)…“; Abbild „新規作成(_C)…“, „既存のイメージを追加(_E)…“; Beschriftung „プロファイル名(_P)“. Genau ein `_` je Text. |
| Zahlen | Nur über Platzhalter und die Kultur `ja`. Einheiten lateinisch („MB“, „GB“). |
| Einzahl/Mehrzahl (CLDR ja) | Nur die Kategorie **`other`** (`=0`/`=1` zusätzlich erlaubt): `{count, plural, other {# 個のチェックポイント}}`. Zählwörter: 台 (仮想マシン: „# 台の仮想マシン“), 個 (チェックポイント、ディスク、プロセッサ、スナップショット), 件 (Fehler, Warnungen, Einträge, Prüfungen, Dateien), 日 („# 日“). |
| Abkürzungen | z. B. → „例:“ bzw. „たとえば“; ca. → „約“; höchstens → „最大“; mindestens → „最小“ bzw. „…以上“. |
| Tastennamen | Lateinisch wie im japanischen Windows: Ctrl, Shift, Alt, Enter, Esc, Delete, F5; Leertaste „Space キー“. Kombinationen wie im Original. |
| Pfeile, Menüpfade | „→“ in Menüpfaden des Originals wird zu „›“ („ヘルプ › …“). Symbole ✓ ⚠ ❤ • · ▸ an derselben Stelle wie im Original. |
| Platzhalter, ICU | Namen und Anzahl unverändert, Reihenfolge frei (Verb am Satzende); `select`/`plural`-Struktur erhalten. Namen (`{name}`, `{file}`, `{path}`, `{switch}`, `{vm}`) in 「…」. |
| Steuerzeichen | Keine Steuerzeichen, keine geschützten Leerzeichen. |
| Schrift | Die App schreibt in Segoe UI; japanische Zeichen kommen über den Schriftersatz von WPF aus Yu Gothic UI (siehe `docs/Entscheidungen.md`, „Welle 4“). |

### Tasten

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Space キー | |
| Eingabetaste | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| F5 | F5 | F5 | „一覧の再読み込み (F5)“ |
| Doppelklick | double-click | ダブルクリック | |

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

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | 仮想マシン | Zählwort 台; nie „VM“ allein |
| Checkpoint | checkpoint | チェックポイント | wie Hyper-V-Manager ja-JP |
| Checkpoint anwenden | apply checkpoint | チェックポイントの適用 | Knopf „適用“ |
| Sandbox (Eintrag) | sandbox | サンドボックス | |
| Windows Sandbox (Feature) | Windows Sandbox | Windows サンドボックス | wie im japanischen Windows |
| Sandbox-Profil | sandbox profile | サンドボックス プロファイル | kurz „プロファイル“ |
| Freigabe (Ordner für die Sandbox) | shared folder | 共有フォルダー | |
| Startbefehl (nach der Anmeldung) | logon command | ログオン コマンド | |
| Systemabbild | system image | システム イメージ | |
| Abbild (VHDX eines Systems) | image | イメージ | |
| Festplatte (virtuelle) | hard disk | ハード ディスク | „仮想ハード ディスク“; kurz „ディスク“ |
| Differenzplatte | differencing disk | 差分ディスク | |
| Snapshot (VirtualBox/VMware) | snapshot | スナップショット | |
| Volume | volume | ボリューム | |
| Laufwerk | drive | ドライブ | optisch „光学ドライブ“, USB „USB ドライブ“ |
| Netzlaufwerk | network drive | ネットワーク ドライブ | „割り当てられたネットワーク ドライブ“ |
| Generation 1/2 | generation | 世代 | „第 1 世代“, „第 2 世代の仮想マシン“; Spalte „世代“ |
| Arbeitsspeicher | memory | メモリ | |
| Arbeitsspeicher beim Start | startup memory | 起動メモリ | |
| dynamischer Arbeitsspeicher | dynamic memory | 動的メモリ | |
| Prozessor | processor | プロセッサ | „論理プロセッサ“ |
| Prozessorlast | CPU usage | CPU 使用率 | |
| Sicherer Start | Secure Boot | セキュア ブート | |
| virtueller Switch | virtual switch | 仮想スイッチ | Typen „外部 / 内部 / プライベート“ |
| Netzwerkkarte | network adapter | ネットワーク アダプター | |
| Integrationsdienste | integration services | 統合サービス | |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Hyper-V Administrators | Gruppenname wie im japanischen Windows – bitte prüfen; im Satz „「Hyper-V Administrators」グループ“ |
| Starten | start | 起動 | Status „起動中…“ |
| Herunterfahren | shut down | シャットダウン | Status „シャットダウン中…“ |
| Ausschalten | turn off | 停止 | wie Hyper-V-Manager ja-JP (sofort, wie Stecker ziehen) |
| Anhalten | pause | 一時停止 | |
| Fortsetzen | resume | 再開 | |
| Verbinden (Konsole) | connect | 接続 | „接続…“ |
| Aktualisieren | refresh | 最新の情報に更新 | in Spalten/Tooltips kurz „更新“ |
| Laufzeit | uptime | 稼働時間 | |
| Übersicht | overview | 概要 | |
| Übernahme (aus VirtualBox/VMware) | adopt | 移行 | „VirtualBox/VMware からの移行“ |
| Import (Hyper-V-Export) | import | インポート | „Hyper-V エクスポートのインポート“ |
| Umwandlung | conversion | 変換 | |
| Prüfung | check | チェック | Knopf „再チェック“ |
| Schreibzugriff / nur lesbar | write access / read-only | 書き込みアクセス / 読み取り専用 | |
| Zwischenablage | clipboard | クリップボード | |
| Isolarium unterstützen | Support Isolarium | Isolarium を支援 | |
| Überweisung | bank transfer | 銀行振込 | |
| Übersetzungsfehler melden | Report a translation error | 翻訳の誤りを報告 | |

Weitere feste Formen:

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| Neu | New | 新規 | Knopf „+ 新規“ |
| Bearbeiten | Edit | 編集 | |
| Löschen / Eintrag entfernen | Delete / Remove entry | 削除 / エントリの削除 | |
| Erneut prüfen | Check again | 再チェック | |
| Beenden (Sandbox) | Stop | 停止 | |
| Hilfe | Help | ヘルプ | |
| Abbrechen / Schließen / OK | Cancel / Close / OK | キャンセル / 閉じる / OK | |
| Durchsuchen … | Browse … | 参照… | |
| Gruppenrichtlinie | Group Policy | グループ ポリシー | |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Windows の機能の有効化または無効化 | wie Windows ja-JP |
| Hyper-V-Verwaltungstools | Hyper-V Management Tools | Hyper-V 管理ツール | |
| Hyper-V-Manager | Hyper-V Manager | Hyper-V マネージャー | |
| Datei-Explorer | File Explorer | エクスプローラー | |
| Desktop | desktop | デスクトップ | |
| Papierkorb | Recycle Bin | ごみ箱 | |
| UAC-Abfrage | UAC prompt | UAC のプロンプト | |
| Firmware | firmware | ファームウェア | |
| Gastbetriebssystem | guest operating system | ゲスト オペレーティング システム | kurz „ゲスト OS“ |
| Kennung (ID) | ID | ID | „新しい ID でコピー“ |
| Kein Netzwerk | No network | ネットワークなし | |
| Ohne Installationsmedium | No installation media | インストール メディアなし | |
| Fehler / Warnung / Info | Error / Warning / Info | エラー / 警告 / 情報 | |
| Tag (Laufzeit) | day | 日 | |
| Datei / Ordner | file / folder | ファイル / フォルダー | |
| Pfad | path | パス | |
| Spende / spenden | donation / donate | 寄付 | |
