# Systeemvereisten {#system-requirements}

| Vereiste | Toelichting |
|---|---|
| Windows 11 **Pro**, **Enterprise** of **Education**, 64-bits | Windows 11 **Home** bevat geen Hyper-V en geen Windows Sandbox. Isolarium kan daar wel worden geïnstalleerd, maar is pas na een upgrade nuttig. |
| **Hyper-V** ingeschakeld | voor virtuele machines, controlepunten, overname en import |
| **Windows Sandbox** ingeschakeld | voor sandboxprofielen; het best de nieuwe versie met de opdracht `wsb.exe`, die een actuele Windows 11 meebrengt |
| Administratorrechten **of** lidmaatschap van de groep **“Hyper-V-administrators”** | De groep wordt aanbevolen: dan start Isolarium zonder venster van Gebruikersaccountbeheer (zie het hoofdstuk [Eerste start en rechten](#first-start-and-permissions)). |
| Geheugen en schijfruimte | Elke VM en elke sandbox heeft eigen geheugen nodig (voor Windows 11 als gast minimaal 4 GB) en ruimte voor de virtuele harde schijven. |

Je hoeft .NET **niet** te installeren – alles wat Isolarium nodig heeft, zit in de download.

## Hyper-V en Windows Sandbox inschakelen {#turning-on-hyper-v-and-windows-sandbox}

Of Hyper-V en Windows Sandbox al zijn ingeschakeld, zie je in de systeemcontrole van de installatie van Isolarium (zie het hoofdstuk [Installatie](#installation)). Ontbreekt er iets, schakel het dan zo in:

1. Open het menu Start en typ **Windows-onderdelen in- of uitschakelen**.
2. Vink **Hyper-V** aan (met alle onderliggende onderdelen) en/of **Windows Sandbox**.
3. Klik op **OK** en start de computer opnieuw op als Windows daarom vraagt.

> **Opmerking:** Hyper-V heeft een virtualisatiefunctie van de processor nodig, die in het BIOS of UEFI van de computer moet zijn ingeschakeld (bij Intel “VT-x”, bij AMD “SVM” of “AMD-V”). Bij de meeste nieuwere computers is deze al actief. Als Windows Hyper-V niet aanbiedt, kun je de handleiding van je computer raadplegen of je IT-afdeling om hulp vragen.

Op bedrijfscomputers kan groepsbeleid Hyper-V of de sandbox blokkeren. Isolarium toont dan een melding; alleen je IT-afdeling kan dit wijzigen.
