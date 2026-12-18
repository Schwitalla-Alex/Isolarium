# Systemkrav {#system-requirements}

| Krav | Forklaring |
|---|---|
| Windows 11 **Pro**, **Enterprise** eller **Education**, 64-bit | Windows 11 **Home** indeholder hverken Hyper-V eller Windows Sandbox. Isolarium kan godt installeres der, men er først til nytte efter en opgradering. |
| **Hyper-V** slået til | til virtuelle maskiner, kontrolpunkter, overførsel og import |
| **Windows Sandbox** slået til | til sandkasseprofiler; helst den nye version med kommandoen `wsb.exe`, som følger med et opdateret Windows 11 |
| Administratorrettigheder **eller** medlemskab af gruppen **»Hyper-V-administratorer«** | Gruppen anbefales: Så starter Isolarium uden forespørgsel fra Kontrol af brugerkonti (se kapitlet [Første start og rettigheder](#first-start-and-permissions)). |
| Hukommelse og diskplads | Hver VM og hver sandkasse har brug for sin egen hukommelse (til Windows 11 som gæst mindst 4 GB) og plads til sine virtuelle harddiske. |

Det er **ikke** nødvendigt at installere .NET – alt, hvad Isolarium har brug for, er med i downloaden.

## Slå Hyper-V og Windows Sandbox til {#turning-on-hyper-v-and-windows-sandbox}

Om Hyper-V og Windows Sandbox allerede er slået til, viser installationsprogrammet til Isolarium dig i systemkontrollen (se kapitlet [Installation](#installation)). Hvis noget mangler, slår du det til sådan:

1. Åbn menuen Start, og skriv **Slå Windows-funktioner til eller fra**.
2. Markér **Hyper-V** (med alle underpunkter) og/eller **Windows Sandbox**.
3. Klik på **OK**, og genstart computeren, hvis Windows beder dig om det.

> **Bemærk:** Hyper-V kræver en virtualiseringsfunktion i processoren, som skal være slået til i computerens BIOS eller UEFI (hos Intel »VT-x«, hos AMD »SVM« eller »AMD-V«). På de fleste nyere computere er den allerede aktiv. Hvis Windows ikke tilbyder Hyper-V, kan vejledningen til din computer eller din it-afdeling hjælpe dig videre.

På firmacomputere kan gruppepolitikker spærre Hyper-V eller sandkassen. Isolarium viser så en bemærkning; det kan kun ændres af din it-afdeling.
