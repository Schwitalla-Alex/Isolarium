# Riešenie problémov {#troubleshooting}

## Čítanie chybových hlásení {#reading-error-messages}

Ak sa niečo pokazí, Isolarium zobrazí hlásenie, ktoré zrozumiteľne vysvetlí príčinu a povie, čo môžete urobiť. Tlačidlom **Zobraziť podrobnosti** uvidíte navyše technický text a príslušné záznamy z denníka udalostí Hyper-V. Tlačidlo **Kopírovať** vloží všetko do schránky – praktické, keď hľadáte pomoc alebo hlásite chybu.

Neočakávané chyby Isolarium navyše zapisuje do súboru denníka v priečinku `%LOCALAPPDATA%\Isolarium\Logs`.

## Časté problémy a riešenia {#common-problems-and-solutions}

| Problém | Príčina a riešenie |
|---|---|
| Pri spustení sa zobrazí „Žiadne oprávnenie pre Hyper-V“. | Vaše konto nie je správcom ani členom skupiny „Správcovia technológie Hyper-V“ – alebo členstvo ešte neplatí. Raz sa odhláste zo systému Windows a znova sa prihláste. Pozrite si kapitolu [Prvé spustenie a práva](#first-start-and-permissions). |
| V prehľade sa nezobrazujú žiadne virtuálne počítače. | Hyper-V nie je zapnuté alebo Isolarium beží bez potrebných práv („Napriek tomu pokračovať“). Skontrolujte stavový riadok vľavo dole a kapitolu [Systémové požiadavky](#system-requirements). |
| Virtuálny počítač sa nespustí: „nedostatok pamäte“. | Znížte pamäť virtuálneho počítača, ukončite iné virtuálne počítače alebo sandbox, prípadne zatvorte programy náročné na pamäť. |
| Virtuálny počítač sa spustí, ale zobrazí iba „No operating system was loaded“, resp. sa nenaštartuje. | Nie je vložené inštalačné médium alebo zabezpečené spustenie nezodpovedá hosťovskému systému. Pre Linux vyberte šablónu „Microsoft UEFI Certificate Authority“ alebo zabezpečené spustenie vypnite. |
| Windows 11 sa vo virtuálnom počítači nedá nainštalovať („Tento počítač nespĺňa požiadavky“). | Virtuálny počítač potrebuje generáciu 2, zabezpečené spustenie, virtuálny modul TPM a aspoň 4 GB pamäte. Najjednoduchšie ho vytvoríte pomocou tlačidla **Predvoľby pre Windows 11**. |
| Virtuálny počítač nemá internet. | Nie je mu priradený žiadny prepínač. V Správcovi technológie Hyper-V alebo pri vytváraní vyberte v časti **Sieť** „Default Switch“. |
| Sandbox sa nespustí, profil zobrazuje chybu. | Prečítajte si výsledok kontroly v profile: väčšinou chýba zdieľaný priečinok, sieťová jednotka je odpojená alebo je nastavená príliš veľká pamäť. Odstráňte chybu a kliknite na **Skontrolovať znova**. |
| „Sandbox už je spustený … – najprv ho zastavte.“ | Windows povoľuje naraz iba jeden sandbox. Zastavte spustený sandbox pomocou tlačidla **Zastaviť** v stavovom riadku. |
| Okno sandboxu je zatvorené, ale počítač je stále pomalý. | Sandbox beží ďalej na pozadí. Ukončite ho pomocou tlačidla **Zastaviť** v stavovom riadku. |
| Obraz systému: „Disk2vhd je k dispozícii – Chyba“. | Disk2vhd nie je nainštalovaný. Kliknite na **Nainštalovať Disk2vhd (winget)** a potom na **Skontrolovať znova**. |
| Prevzatie: `.vdi` alebo `.vmdk` sa nedá skonvertovať. | Chýba nástroj qemu-img. Isolarium ponúkne inštaláciu; potom **Skontrolovať znova**. |
| Windows pri spustení hlási „Systém Windows ochránil váš počítač“. | Isolarium nie je digitálne podpísané. Pozrite si kapitolu [Inštalácia](#installation), časť o upozornení SmartScreen. |

## Nahlásenie chyby {#reporting-a-problem}

Ak nič z toho nepomôže, nahláste chybu, prosím, cez *Issues* projektu na GitHube (pozrite si kapitolu [Licencia, ochrana osobných údajov a kontakt](#license-privacy-and-contact)). Užitočné sú:

- verzia z ponuky **Pomocník** › **O aplikácii Isolarium**,
- čo ste urobili a čo sa namiesto toho stalo,
- text chybového hlásenia (tlačidlo **Kopírovať**).

> **Poznámka:** Chybové hlásenia a denníky môžu obsahovať mená používateľov, názvy počítačov alebo priečinkov. Pred zverejnením text skontrolujte a osobné údaje nahraďte. Na snímky obrazovky môžete Isolarium spustiť s parametrom `--screenshot`; potom tieto údaje samo nahradí zástupnými textami.
