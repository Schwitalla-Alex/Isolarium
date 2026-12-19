# Windows Sandbox {#windows-sandbox}

Windows Sandbox je čerstvý, prázdny Windows v okne. Všetko, čo v ňom urobíte, po ukončení zmizne – programy, súbory, nastavenia. Preto je vhodný na otvorenie súboru z neznámeho zdroja alebo na vyskúšanie programu bez toho, aby ste zmenili svoj vlastný Windows.

V aplikácii Isolarium na to vytvárate **profily sandboxu**. Profil určuje, ktoré priečinky vášho počítača smie sandbox vidieť, či smie na internet a koľko pamäte dostane. Profily sa ukladajú ako súbor `.wsb` a dajú sa spustiť aj dvojitým kliknutím v Prieskumníkovi.

![Vybratý profil sandboxu v prehľade s jeho podrobnosťami.](../images/en/06-sandbox-details.png)

1. **Spustiť** (Start) – skontroluje profil a spustí sandbox.
2. **Upraviť** (Edit) – otvorí profil na úpravu (rovnako ako dvojité kliknutie na profil).

Podrobnosti vpravo ukazujú zdieľané priečinky, prístup na internet, pamäť, zapnuté zariadenia, prípadný príkaz po prihlásení a umiestnenie súboru profilu.

## Vytvorenie a úprava profilu {#creating-and-editing-a-profile}

Vyberte **Nový** › **Sandbox** › **Nový profil …** alebo vyberte existujúci profil a kliknite na **Upraviť**.

![Profil sandboxu s dvoma zdieľanými priečinkami.](../images/en/07-sandbox-profil.png){width=13cm}

**Názov profilu** – pod týmto názvom sa profil zobrazí v prehľade.

**Zdieľané priečinky** – priečinky vášho počítača, ktoré sa v sandboxe zobrazia na pracovnej ploche:

1. **Pridať priečinok …** (Add folder …) sprístupní priečinok.
2. **Pridať jednotku …** (Add drive …) sprístupní celú jednotku, aj jednotku USB alebo sieťovú jednotku. Sieťové jednotky sa pripájajú cez svoju cestu na serveri.
3. **Prístup na zápis** (Write access) – nové zdieľané priečinky sú vždy **iba na čítanie**: programy v sandboxe môžu súbory otvoriť, ale nie zmeniť ani odstrániť. Políčko začiarknite iba tam, kde sandbox skutočne musí zapisovať, napríklad pre priečinok na výsledky. Isolarium upozorní na každý zdieľaný priečinok s prístupom na zápis.

Ikonou koša odstránite zdieľaný priečinok. Súbory na vašom počítači pritom zostanú nezmenené.

**Nastavenia** – **Prístup na internet** (sandbox smie na internet a do siete; pre zdieľané priečinky to nie je potrebné) a **Pamäť (MB)**.

**Rozšírené** – rozbalí ďalšie nastavenia:

![Rozšírené nastavenia profilu sandboxu.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Nastavenie | Význam | Predvolené |
|---|---|---|
| **Schránka** | kopírovanie a vkladanie medzi vaším počítačom a sandboxom | zapnuté |
| **Tlačiareň** | tlačiarne vášho počítača v sandboxe | vypnuté |
| **Mikrofón**, **Kamera** | programy v sandboxe ich smú používať | vypnuté |
| **Grafická karta (vGPU)** | rýchlejšie, ale menej izolované | vypnuté |
| **Príkaz po prihlásení** | program, ktorý sa po spustení automaticky spustí. Súbor musí byť v zdieľanom priečinku a musí byť zadaný svojou cestou *v sandboxe*. Ak pole zostane prázdne, v Prieskumníkovi sa otvorí prvý zdieľaný priečinok. | prázdne |

V dolnej časti dialógového okna je **Výsledok kontroly** (číslo 2 na obrázku: **Skontrolovať znova** (Check again)). Tlačidlom **Uložiť** uložíte profil, tlačidlom **Uložiť a spustiť** sandbox hneď spustíte.

## Kontrola pred spustením {#the-check-before-starting}

Isolarium kontroluje profil pri každej zmene, pri pripojení alebo odpojení jednotky a každých desať sekúnd – bez toho, aby okno pritom zamrzlo.

- Hlásenia typu **Chyba** zablokujú spustenie, napríklad zdieľaný priečinok, ktorý už neexistuje, odpojená sieťová jednotka, nedostupný server, viac pamäte, než má počítač, alebo nastavenie, ktoré blokuje skupinová politika. Každé hlásenie uvádza, ako chybu odstrániť.
- Hlásenia typu **Upozornenie** povolia spustenie po potvrdení, napríklad pri prístupe na zápis do zdieľaného priečinka, na sieťovú jednotku alebo na jednotku USB.

## Kým sandbox beží {#while-the-sandbox-is-running}

Naraz môže bežať vždy iba **jeden** sandbox. Stavový riadok aplikácie Isolarium zobrazuje spustený sandbox a ponúka **Zastaviť** a **Otvoriť okno**.

> **Poznámka:** Zatvorením okna sandboxu sa sandbox neukončí – beží ďalej na pozadí a zaberá pamäť. Na ukončenie vyberte **Zastaviť** v stavovom riadku alebo **Vypnúť** na paneli akcií. Všetky programy a zmeny v sandboxe sa pritom stratia; zdieľané priečinky na vašom počítači sa zachovajú.

## Pridanie existujúceho profilu {#adding-an-existing-profile}

Ak už máte súbor `.wsb` (napríklad od niekoho z vášho tímu), prevezmete ho pomocou ponuky **Nový** › **Sandbox** › **Pridať existujúci profil (.wsb) …**.

![Existujúci súbor .wsb sa pred prevzatím skontroluje.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium súbor najprv skontroluje: formát, neznáme položky, zdieľané priečinky a príkaz po prihlásení. Dávajte pozor najmä na zdieľané priečinky s prístupom na zápis a na príkaz po prihlásení – oboje by malo pochádzať z dôveryhodného zdroja. Tlačidlom **Pridať** sa súbor skopíruje bez zmeny do priečinka profilov aplikácie Isolarium; originál zostane, aký je.

> **Tip:** Bez novej verzie Windows Sandbox (príkaz `wsb.exe`) spúšťa Isolarium profily pomocou súboru `.wsb`. Sandbox sa potom dá ukončiť iba cez jeho vlastné okno. Aktuálny Windows 11 obsahuje novú verziu.
