# Virtuálne počítače {#virtual-machines}

Virtuálny počítač (VM) je úplný počítač, ktorý beží ako program na vašom počítači. Má vlastnú pamäť, vlastné procesory a vlastný pevný disk – *súbor VHDX* na vašom skutočnom pevnom disku. Čo sa deje vo virtuálnom počítači, zostáva vo virtuálnom počítači.

## Vytvorenie nového virtuálneho počítača {#creating-a-new-vm}

Vyberte **Nový** › **Virtuálny počítač** › **Vytvoriť nový …**. Otvorí sa dialógové okno **Nový virtuálny počítač**.

![Dialógové okno „Nový virtuálny počítač“ po kliknutí na „Predvoľby pre Windows 11“.](../images/en/04-neue-vm.png){width=13cm}

1. **Názov** (Name) – názov virtuálneho počítača, napríklad „Windows 11 Test“. Zobrazí sa v prehľade a v Správcovi technológie Hyper-V.
2. **Predvoľby pre Windows 11** (Windows 11 defaults) – jedným kliknutím nastaví všetky hodnoty, ktoré Windows 11 potrebuje ako hosťovský systém: generácia 2, 4 GB pamäte, 2 procesory, pevný disk 64 GB, zabezpečené spustenie a virtuálny modul TPM. Sieť zostane zámerne vypnutá, aby sa virtuálny počítač nedostal do siete neúmyselne.
3. **Vytvoriť VM** (Create VM) – vytvorí virtuálny počítač. Tlačidlo je aktívne až vtedy, keď sú všetky údaje správne.

Ďalšie časti dialógového okna:

| Časť | Význam |
|---|---|
| **Umiestnenie** | Kam Hyper-V ukladá súbory virtuálneho počítača. Možnosť **Predvolené** prevezme priečinok z nastavení Hyper-V. Isolarium hneď skontroluje, či do neho vaše konto smie zapisovať. |
| **Generácia** | **Generácia 2 (UEFI, odporúčané)** pre všetky aktuálne systémy; **Generácia 1** iba pre veľmi staré operačné systémy. Generáciu neskôr už nemožno zmeniť. |
| **Pamäť a procesor** | Pamäť pri spustení v MB a počet procesorov. Pomocou možnosti **Použiť dynamickú pamäť** vracia virtuálny počítač nepoužívanú pamäť počítaču. |
| **Pevný disk** | vytvoriť nový VHDX (rastie až s obsahom), použiť existujúci alebo zatiaľ žiadny |
| **Kontrolné body** | Možnosť **Automatické kontrolné body** vytvorí pri každom spustení bod obnovenia (predvolene: vypnuté). |
| **Sieť a inštalácia** | virtuálny *prepínač* pre sieť a **Inštalačné médium**, väčšinou súbor ISO systému Windows alebo Linux |
| **Zabezpečenie** | **Zabezpečené spustenie** so šablónou „Microsoft Windows“ alebo – pre mnohé systémy Linux – „Microsoft UEFI Certificate Authority“ a k tomu **Virtuálny modul TPM** (potrebný pre Windows 11) |

Chybné zadania Isolarium hneď označí a vysvetlí, čo treba zmeniť.

> **Tip:** Ak má mať virtuálny počítač sieť, vyberte v časti **Sieť** „Default Switch“. Virtuálny počítač sa tak dostane na internet cez váš počítač bez toho, aby bol viditeľný vo firemnej sieti.

## Spustenie, pripojenie a ukončenie virtuálneho počítača {#starting-connecting-to-and-stopping-a-vm}

Vyberte virtuálny počítač v zozname. Panel akcií potom ponúka:

| Tlačidlo | Účinok |
|---|---|
| **Spustiť** | zapne virtuálny počítač |
| **Ukončiť** | riadne vypne operačný systém vo virtuálnom počítači (ako „Štart“ › „Vypnúť“) |
| **Vypnúť** | okamžite vypne virtuálny počítač – ako vytiahnutie zástrčky. Neuložené údaje vo virtuálnom počítači sa stratia, preto sa Isolarium opýta. |
| **Pozastaviť** / **Pokračovať** | zmrazí virtuálny počítač, resp. ho nechá bežať ďalej |
| **Pripojiť** | otvorí okno virtuálneho počítača (obrazovka, klávesnica, myš) |
| **Odstrániť** | odstráni virtuálny počítač (pozrite nižšie) |

Dvojité kliknutie na virtuálny počítač tiež otvorí jeho okno.

## Kontrolné body {#checkpoints}

*Kontrolný bod* zachytí stav virtuálneho počítača – ako bod obnovenia. Vytvorte ho pred aktualizáciou alebo experimentom; ak sa niečo pokazí, vrátite sa k nemu.

Kontrolné body vybratého virtuálneho počítača sa zobrazujú vpravo v časti **Kontrolné body** ako strom (pozrite si obrázok prehľadu). Poznámka „Aktuálny stav virtuálneho počítača vychádza z tohto bodu“ ukazuje, z ktorého kontrolného bodu virtuálny počítač práve pokračuje.

- **Vytvoriť** – vytvorí nový kontrolný bod; Isolarium sa opýta na názov.
- **Použiť** – vráti virtuálny počítač do vybratého kontrolného bodu. Všetky zmeny od posledného kontrolného bodu sa pritom stratia. Ak chcete zachovať aktuálny stav, najprv vytvorte nový kontrolný bod.
- **Odstrániť** – odstráni vybratý kontrolný bod. Aktuálny stav virtuálneho počítača sa zachová, ale k tomuto kontrolnému bodu sa už nebudete môcť vrátiť.

> **Poznámka:** Kontrolné body nenahrádzajú zálohovanie údajov. Sú uložené vedľa pevného disku virtuálneho počítača a stratia sa spolu s ním.

## Odstránenie virtuálneho počítača {#deleting-a-vm}

Vyberte virtuálny počítač a na paneli akcií kliknite na **Odstrániť**.

![Pred odstránením sa Isolarium opýta; bez začiarknutia sa pevné disky zachovajú.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium odstráni virtuálny počítač a jeho kontrolné body z Hyper-V. **Virtuálne pevné disky sa zachovajú**, pokiaľ výslovne nezačiarknete políčko **Natrvalo odstrániť aj virtuálne pevné disky**. Dialógové okno potom presne ukáže, ktoré súbory sa odstránia – natrvalo, nie do Koša. Ak virtuálny počítač ešte beží, pred odstránením sa vypne.

## Import exportu Hyper-V {#importing-a-hyper-v-export}

Virtuálny počítač, ktorý bol zálohovaný príkazom **Exportovať** v Správcovi technológie Hyper-V (napríklad na inom počítači), vrátite späť pomocou ponuky **Nový** › **Virtuálny počítač** › **Importovať export Hyper-V …**. Najprv vyberte priečinok exportu.

![Import exportu Hyper-V s kópiou, novým názvom a výberom siete.](../images/en/11-hyperv-import.png){width=13cm}

- **Kopírovať s novým ID (odporúča sa)** – súbory sa skopírujú do predvolených priečinkov Hyper-V. Export zostane nezmenený a dá sa importovať znova.
- **Zaregistrovať na mieste** – nič sa nekopíruje; virtuálny počítač beží priamo z priečinka exportu. Je to rýchle a šetrí miesto, ale priečinok sa potom nesmie presunúť ani odstrániť.

Ak názov už existuje, Isolarium navrhne voľný. Ak chýba prepínač, ku ktorému bol virtuálny počítač v exporte pripojený, vyberte v časti **Sieťové adaptéry** existujúci prepínač alebo „Bez siete“. Hyper-V pred importom skontroluje, či virtuálny počítač môže na tomto počítači bežať (**Kontrola (Compare-VM)**). Tlačidlom **Importovať** sa import začne; podľa veľkosti trvá niekoľko minút.
