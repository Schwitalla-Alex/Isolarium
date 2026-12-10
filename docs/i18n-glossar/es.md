## Spanisch (es)

Zielvariante: Spanisch (Spanien, es-ES). Grundlage ist das Grundglossar [`docs/i18n-glossar.md`](../i18n-glossar.md)
(Deutsch → Englisch); die Texte entstehen maschinell aus den englischen `*.en.resx`. Wo Englisch und Spanisch sich
unterscheiden, gilt diese Datei.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Durchgehend **„tú“** (informell, direkt): „Elige otra carpeta.“, „Escribe un nombre para la VM.“ Wie der Microsoft-Styleguide für es-ES. Kein „usted“, kein „por favor“ in jeder Meldung. Possessiva entsprechend („tu cuenta de usuario“). |
| Knöpfe und Menüs | **Infinitiv** („Iniciar“, „Crear VM“, „Volver a comprobar“). Anweisungen in Meldungen im Imperativ mit „tú“ („Detén primero el espacio aislado.“). Der englische Lösungsvorschlag „To fix:“ heißt einheitlich „Solución:“. |
| Verbformen | Spanien: Pretérito perfecto für gerade Geschehenes („No se ha podido iniciar la VM.“, „Se ha cancelado la conversión.“), nicht das lateinamerikanische Indefinido. |
| Groß-/Kleinschreibung | Satzschreibung (*sentence case*): nur das erste Wort groß („Crear punto de control“). Großgeschrieben nur Eigen- und Produktnamen sowie der Featurename „Espacio aislado de Windows“. „internet“ klein (RAE). |
| Anführungszeichen | « » ohne Leerzeichen innen: «Detener». Verschachtelt: «… “…” …». Gerades `"` nur, wo das Zeichen selbst gemeint ist (Liste unzulässiger Zeichen). |
| Frage- und Ausrufezeichen | Immer mit öffnendem Zeichen: „¿Quieres eliminar la VM «{name}»?“. |
| Auslassung | Wie im Original „ …“ (U+2026 mit Leerzeichen davor) an Knöpfen und Statusmeldungen („Examinar …“, „Iniciando …“), damit alle Sprachen gleich aussehen. |
| Platzhalter, Apostroph | Namen unverändert (`{name}`, `{count}`), Reihenfolge frei. Ein Apostroph kommt im Spanischen kaum vor; falls doch, nur typografisch ’ – ein gerades `'` macht in ICU den Rest zum Literal. |
| Mehrzahl (CLDR) | Kategorien **one / many / other** in jeder `plural`-Auswahl. `one` = genau 1 („# punto de control“). `many` gilt für große runde Zahlen (1 000 000 …) und hat dieselbe Form wie `other`. `other` für alles andere inkl. 0. Zusätzliche Auswahlen aus dem Englischen (z. B. `=0 {}`) bleiben. |
| Zahlen, Datum, Größen | Nie im Text, nur über Platzhalter (Kultur der Oberfläche). Prozent mit Leerzeichen: „{percent} %“ (RAE/Microsoft es-ES). |
| Genus | Viele Sätze brauchen Kongruenz („la VM“, „el espacio aislado“, „la imagen“, „el punto de control“). Bei Platzhaltern unbekannten Geschlechts Konstruktionen ohne Artikel wählen. Zustände in Spalten im Maskulinum („Desactivado“, „Guardado“ – wie der Hyper-V-Manager). |
| Abkürzungen | z. B. → „p. ej.“; ca. → „aprox.“ bzw. „unos“; Kennung/ID → „id.“. Sparsam verwenden. |
| Tastenkürzel `_` | Genau ein `_` je Text, wo das Englische eins hat. Menü „+ Nuevo“: oberste Ebene „_Máquina virtual“ (M), „_Espacio aislado“ (E), „_Imagen del sistema“ (I); Untermenü VM „_Crear nueva …“ (C), „_Importar exportación de Hyper-V …“ (I), „Migrar desde _VirtualBox/VMware …“ (V); Espacio aislado „_Nuevo perfil …“ (N), „Agregar perfil _existente (.wsb) …“ (E); Imagen „_Crear nueva …“ (C), „Agregar imagen _existente …“ (E). „Crear nueva“ passt für VM und Imagen (beide feminin). |
| Länge | Spanisch ist etwa 20–30 % länger als Englisch. Knöpfe möglichst kurz (Infinitiv ohne Artikel: „Crear VM“, „Copiar ruta“), Spaltenköpfe knapp („Actividad“ statt „Tiempo de actividad“, „Gen.“). |
| Rechtschreibung | Aktuelle RAE-Norm: „solo“ ohne Akzent, „este/ese“ ohne Akzent. Spanien: „equipo“ für den Computer (Microsoft), „archivo“ (nicht „fichero“), „ratón“. |
| Emojis und Zeichen | ❤ ✓ ⚠ ▸ → • · usw. unverändert an derselben Stelle. |

### Tasten

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | Windows es-ES |
| Umschalt | Shift | Mayús | |
| Alt | Alt | Alt | |
| Eingabetaste | Enter | Entrar | Microsoft-Styleguide |
| Esc | Esc | Esc | |
| Entf | Del | Supr | |
| F5 | F5 | F5 | |
| Doppelklick | double-click | doble clic | „haciendo doble clic en él“ |

### Nicht übersetzt

- Produkt- und Dienstnamen wie im Grundglossar: Isolarium, Hyper-V, Windows, VirtualBox, VMware, QEMU, `qemu-img`,
  Disk2vhd, Sysinternals Suite, PowerShell, `winget`, `vmconnect`, `Compare-VM`, `Export-VM`, `Convert-VHD`,
  BitLocker, GitHub, PayPal, Ko-fi, Google Pay, Apple Pay, Apache License 2.0.
- „Default Switch“, Ordnernamen aus Hyper-V-Exporten („Virtual Machines“, „Snapshots“), Elementnamen der `.wsb`-Datei
  („Configuration“, „MemoryInMB“, „HostFolder“, „LogonCommand“), Vorlagenname „Microsoft UEFI Certificate Authority“.
- Formate und Kürzel: VHDX, VHD, VDI, VMDK, ISO, OVA, OVF, `.wsb`, `.vmcx`, UEFI, BIOS, TPM, NTFS, FAT32, exFAT, vGPU,
  UNC, UAC, IBAN, SEPA, BIC, MB, GB.
- Beschriftungen in Disk2vhd („Use Vhdx“, „Use Volume Shadow Copy“, „VHD File name“, „Create“, „Completed“) – das
  Programm ist nur englisch; ebenso „Snapshot Manager“ in VMware.
- Pfade, Befehle, Dateinamen, Dateifilter-Muster (`*.vhdx;*.vhd`), Kennungen in Platzhaltern.

### Begriffe

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| virtuelle Maschine (VM) | virtual machine (VM) | máquina virtual (VM) | f.: „la VM“, Mehrzahl „las VM“ (Abkürzung ohne -s) |
| Checkpoint | checkpoint | punto de control | m.; Mehrzahl „puntos de control“ |
| Checkpoint anwenden | apply checkpoint | aplicar el punto de control | Knopf „Aplicar“; „revertir la VM al punto de control“ in Erklärungen |
| Sandbox (Eintrag) | sandbox | espacio aislado | m.; Windows es-ES; Mehrzahl „espacios aislados“; klein |
| Windows Sandbox (Feature) | Windows Sandbox | Espacio aislado de Windows | Featurename, groß „Espacio“ |
| Sandbox-Profil | sandbox profile | perfil de espacio aislado | m. |
| Freigabe (Ordner für die Sandbox) | shared folder | carpeta compartida | f.; „compartir“ als Verb |
| Startbefehl (nach der Anmeldung) | logon command | comando de inicio de sesión | m.; nach der Anmeldung = „después de iniciar sesión“ |
| Systemabbild | system image | imagen del sistema | f. |
| Abbild (VHDX eines Systems) | image | imagen | f.; „Crear VM desde imagen“ |
| Festplatte (virtuelle) | hard disk | disco duro | m.; „disco duro virtual“ |
| Differenzplatte | differencing disk | disco de diferenciación | m.; übergeordnet „disco primario“ |
| Snapshot (VirtualBox/VMware) | snapshot | instantánea | f.; nur für VirtualBox/VMware, Hyper-V hat „punto de control“ |
| Volume | volume | volumen | m.; Mehrzahl „volúmenes“ |
| Laufwerk | drive | unidad | f. |
| Netzlaufwerk | network drive | unidad de red | f.; „asignada“ für gemappt |
| Generation 1/2 | generation | generación | f.; „generación 2“ klein im Satz |
| Arbeitsspeicher | memory | memoria | f. |
| Arbeitsspeicher beim Start | startup memory | memoria de inicio | f. |
| dynamischer Arbeitsspeicher | dynamic memory | memoria dinámica | f. |
| Prozessor | processor | procesador | m. |
| Sicherer Start | Secure Boot | arranque seguro | m.; klein im Satz, Feldname „Arranque seguro“ |
| virtueller Switch | virtual switch | conmutador virtual | m.; „conmutador“ allein im Satz; „Default Switch“ bleibt |
| Netzwerkkarte | network adapter | adaptador de red | m. |
| Integrationsdienste | integration services | servicios de integración | m. Pl. |
| Hyper-V-Administratoren (Gruppe) | Hyper-V Administrators | Administradores de Hyper-V | Gruppenname wie in Windows es-ES |
| Starten | start | iniciar | Knopf „Iniciar“; Booten des Gastes „arrancar“ |
| Herunterfahren | shut down | apagar | Knopf „Apagar“ (sauber herunterfahren) |
| Ausschalten | turn off | desactivar | Knopf „Desactivar“ (wie Hyper-V-Manager, „como desenchufarla“) |
| Anhalten | pause | pausar | Status „En pausa“ |
| Fortsetzen | resume | reanudar | |
| Verbinden (Konsole) | connect | conectar | |
| Aktualisieren | refresh | actualizar | |
| Laufzeit | uptime | tiempo de actividad | Spaltenkopf kurz „Actividad“ |
| Übersicht | overview | información general | wie Windows es-ES |
| Übernahme (aus VirtualBox/VMware) | adopt | migrar / migración | „Migrar desde VirtualBox/VMware …“ |
| Import (Hyper-V-Export) | import | importar | „Importar exportación de Hyper-V“ |
| Umwandlung | conversion | conversión | f. |
| Prüfung | check | comprobación | f.; Knopf „Comprobar“, „Volver a comprobar“ |
| Schreibzugriff / nur lesbar | write access / read-only | acceso de escritura / solo lectura | „de solo lectura“ als Attribut |
| Zwischenablage | clipboard | portapapeles | m., unveränderlich |
| Isolarium unterstützen | Support Isolarium | Apoyar Isolarium | |
| Überweisung | bank transfer | transferencia bancaria | f.; Verwendungszweck „Concepto“ |
| Übersetzungsfehler melden | Report a translation error | Informar de un error de traducción | |

### Weitere Begriffe der Oberfläche

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| Computer (dieser) | computer | equipo | Microsoft es-ES („este equipo“) |
| Löschen / Entfernen (aus der Liste) | delete / remove | eliminar / quitar | „Quitar entrada“ lässt die Datei stehen |
| Hinzufügen | add | agregar | Microsoft es-ES |
| Durchsuchen | browse | examinar | „Examinar …“ |
| Speicherort | location | ubicación | f. |
| Zielordner | destination/target folder | carpeta de destino | f. |
| Quelle | source | origen | m. |
| Gastbetriebssystem | guest operating system | sistema operativo invitado | m. |
| Benutzerkontensteuerung | UAC | Control de cuentas de usuario (UAC) | kurz „solicitud de UAC“ |
| Gruppenrichtlinie | Group Policy | directiva de grupo | f. |
| Explorer | File Explorer | Explorador de archivos | |
| Windows-Features aktivieren oder deaktivieren | Turn Windows features on or off | Activar o desactivar las características de Windows | wie Windows es-ES |
| Papierkorb | Recycle Bin | Papelera de reciclaje | |
| Warnung / Fehler / Info | warning / error / info | advertencia / error / información | |
