# Systemkrav {#system-requirements}

| Krav | Forklaring |
|---|---|
| Windows 11 **Pro**, **Enterprise** eller **Education**, 64-biters | Windows 11 **Home** inneholder verken Hyper-V eller Windows Sandbox. Isolarium kan riktignok installeres der, men er først til nytte etter en oppgradering. |
| **Hyper-V** aktivert | for virtuelle maskiner, kontrollpunkter, overføring og import |
| **Windows Sandbox** aktivert | for sandkasseprofiler; helst den nye versjonen med kommandoen `wsb.exe`, som følger med et oppdatert Windows 11 |
| Administratorrettigheter **eller** medlemskap i gruppen **«Hyper-V-administratorer»** | Gruppen anbefales: Da starter Isolarium uten forespørsel fra brukerkontokontrollen (se kapittelet [Første oppstart og rettigheter](#first-start-and-permissions)). |
| Minne og diskplass | Hver VM og hver sandkasse trenger eget minne (minst 4 GB for Windows 11 som gjest) og plass til de virtuelle harddiskene sine. |

Det er **ikke** nødvendig å installere .NET – alt Isolarium trenger, er inkludert i nedlastingen.

## Slå på Hyper-V og Windows Sandbox {#turning-on-hyper-v-and-windows-sandbox}

Installasjonsprogrammet for Isolarium viser deg i systemkontrollen om Hyper-V og Windows Sandbox allerede er aktivert (se kapittelet [Installasjon](#installation)). Hvis noe mangler, slår du det på slik:

1. Åpne Start-menyen, og skriv **Aktiver eller deaktiver Windows-funksjoner**.
2. Merk av for **Hyper-V** (med alle underpunkter) og/eller **Windows Sandbox**.
3. Klikk på **OK**, og start datamaskinen på nytt hvis Windows ber deg om det.

> **Merknad:** Hyper-V trenger en virtualiseringsfunksjon i prosessoren som må være slått på i datamaskinens BIOS eller UEFI («VT-x» hos Intel, «SVM» eller «AMD-V» hos AMD). På de fleste nyere datamaskiner er den allerede aktiv. Hvis Windows ikke tilbyr Hyper-V, kan håndboken til datamaskinen eller IT-avdelingen hjelpe deg videre.

På jobbdatamaskiner kan gruppepolicyer sperre Hyper-V eller sandkassen. Isolarium viser da en merknad; dette kan bare IT-avdelingen endre.
