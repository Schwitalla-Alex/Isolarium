# Inštalácia {#installation}

Isolarium existuje v dvoch podobách. Obe nájdete na stránke vydaní projektu:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Súbor | Na čo slúži |
|---|---|
| `Isolarium-<Version>-Setup.exe` (aj ako `Isolarium-Setup.exe`) | **Inštalačný program (odporúča sa).** Jeden súbor, nainštaluje Isolarium iba pre vaše používateľské konto alebo pre všetkých používateľov počítača. |
| `Isolarium-<Version>-win-x64.zip` | **Bez inštalácie (prenosná verzia).** Rozbaliť a spustiť. |

Namiesto `<Version>` je v názve súboru číslo verzie, napríklad `0.3.0`.

## Kontrola stiahnutého súboru (odporúča sa) {#verifying-the-download-recommended}

Vedľa každého súboru je na stránke vydaní *kontrolný súčet* (SHA-256). Pomocou neho overíte, že súbor k vám prišiel úplný a nezmenený:

1. Otvorte priečinok so stiahnutým súborom v Prieskumníkovi.
2. Kliknite pravým tlačidlom myši na prázdne miesto v priečinku a vyberte **Otvoriť v termináli**.
3. Napíšte nasledujúci príkaz (s názvom vášho súboru) a stlačte kláves Enter:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Porovnajte zobrazený dlhý reťazec znakov (*hash*) s hodnotou na stránke vydaní alebo v súbore `….sha256`. Ak sa zhodujú, všetko je v poriadku.

## Inštalačný program (Setup) {#installer-setup}

Samotný inštalátor beží bez práv správcu. Nemení žiadne virtuálne počítače, pevné disky, kontrolné body ani prepínače.

![Inštalátor sa začína privítaním a výberom jazyka.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Vitajte:** Spustite `Isolarium-<Version>-Setup.exe`. Inštalátor sa zobrazí v jazyku vášho systému Windows. V časti **Jazyk** môžete vybrať iný; pri novej inštalácii platí aj pre Isolarium. Kliknite na **Ďalej**.
2. **Kontrola systému:** Inštalátor ukáže, čo je na vašom počítači pripravené: edícia Windows, Hyper-V, Windows Sandbox a členstvo v skupine „Správcovia technológie Hyper-V“. Kontrola nič nemení a inštalácia je možná v každom prípade.

   ![Kontrola systému ukazuje, či sú Hyper-V a Windows Sandbox pripravené.](../images/en/16-setup-systempruefung.png){width=13cm}

   Ak vaše konto ešte nie je členom skupiny, inštalátor ponúkne políčko **Pridať moje konto do skupiny „Správcovia technológie Hyper-V“**. Ak ho začiarknete, Kontrola používateľských kont sa po inštalácii raz opýta. Členstvo začne platiť až po odhlásení zo systému Windows a opätovnom prihlásení.
3. **Typ inštalácie a priečinok:** Vyberte, pre koho sa Isolarium nainštaluje (pozrite si nižšie).

   ![Na tejto stránke vyberiete „Iba pre mňa“ alebo „Pre všetkých používateľov“.](../images/en/20-setup-installationsart.png){width=13cm}

4. **Možnosti:** Vyberte, či sa majú vytvoriť odkazy v ponuke Štart a na pracovnej ploche. Súhrn ešte raz ukáže všetko. Kliknite na **Inštalovať**.
5. **Hotovo:** Po niekoľkých sekundách je Isolarium nainštalované a zobrazí sa v časti **Nastavenia** › **Aplikácie** › **Nainštalované aplikácie**. Tlačidlom **Dokončiť** zatvoríte inštalátor.

### Iba pre mňa, alebo pre všetkých používateľov? {#just-for-me-or-for-all-users}

| Typ inštalácie | Priečinok | Čo to znamená |
|-----|------------|--------|
| **Iba pre mňa** (predvolené) | `%LOCALAPPDATA%\Programs\Isolarium` (vo vašom používateľskom profile, dá sa zmeniť) | Nie sú potrebné práva správcu. Isolarium je k dispozícii iba pre vaše používateľské konto. |
| **Pre všetkých používateľov** | `C:\Program Files\Isolarium` (pevne daný) | Isolarium je k dispozícii pre všetky používateľské kontá počítača. Programové súbory môžu meniť iba správcovia. Windows si pri inštalácii raz vyžiada práva správcu. |

**Pre všetkých používateľov** je bezpečnejšia voľba, ak má Isolarium občas bežať s právami správcu: priečinok vo vašom používateľskom profile by mohli zmeniť aj iné programy bez práv správcu (pozrite si kapitolu [Prvé spustenie a práva](#first-start-and-permissions)).

Výzva Kontroly používateľských kont uvádza pri voľbe **Pre všetkých používateľov** (a pri pridaní do skupiny) program **Windows PowerShell** od spoločnosti Microsoft. Je to zámer: Windows PowerShell najprv skopíruje inštalátor do priečinka, ktorý môžu meniť iba správcovia, a až tam ho spustí s právami správcu. Vďaka tomu sa s právami správcu nemôže načítať žiadny súbor z vášho priečinka Stiahnuté súbory. Predtým overí, že kópia presne zodpovedá inštalátoru, ktorý ste spustili; ak bol súbor medzitým zmenený, skončí bez toho, aby niečo nainštaloval. Súhrn pred tlačidlom **Inštalovať** na túto výzvu upozorní.

Ak je Isolarium už nainštalované **iba pre vás** a vyberiete **Pre všetkých používateľov**, inštalátor ponúkne odstránenie doterajšej inštalácie. Vaše nastavenia a profily sandboxu sa pritom zachovajú. Ak si ponecháte obe, vaša vlastná inštalácia sa v ponuke Štart volá „Isolarium (iba pre mňa)“.

## Aktualizácia na novú verziu {#updating-to-a-new-version}

Stiahnite si inštalátor novej verzie a spustite ho. Rozpozná existujúcu inštaláciu vrátane typu inštalácie a nahradí súbory programu v tom istom priečinku. **Vaše nastavenia a profily sandboxu sa zachovajú.**

Inštalátor najprv novú verziu úplne rozbalí a až potom vymení súbory. Ak sa pritom niečo pokazí, pôvodná verzia je späť bez zmeny.

Isolarium najprv zatvorte. Ak je Isolarium ešte spustené – aj v inom prihlásenom používateľskom konte –, inštalátor nič nezmení a oznámi, čím to je.

## Prenosná verzia (ZIP) {#portable-version-zip}

1. Stiahnite si `Isolarium-<Version>-win-x64.zip` a skontrolujte kontrolný súčet ako vyššie.
2. Kliknite pravým tlačidlom myši na súbor ZIP a vyberte **Extrahovať všetko …**. Vyberte priečinok, napríklad `C:\Tools\Isolarium`.
3. V rozbalenom priečinku spustite `Isolarium.exe`. Program nespúšťajte priamo zo súboru ZIP.

Inštalátor aj súbor ZIP používajú rovnaký priečinok s údajmi. Kedykoľvek teda môžete prejsť z jednej verzie na druhú bez straty nastavení.

## Upozornenie „Systém Windows ochránil váš počítač“ {#warning-windows-protected-your-pc}

Isolarium ani inštalátor nie sú digitálne podpísané. Pri prvom spustení preto Windows za určitých okolností zobrazí modré hlásenie **Systém Windows ochránil váš počítač** (SmartScreen). Kliknite potom na **Ďalšie informácie** a následne na **Spustiť aj tak** – ale iba vtedy, ak sa kontrolný súčet súboru zhoduje so súčtom na stránke vydaní.

## Tichá inštalácia (pre správcov) {#silent-installation-for-administrators}

Na distribúciu softvéru a skripty inštalátor inštaluje aj bez okna. Výsledok udáva návratový kód.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language sk] [--log C:\Cesta\setup.log]
```

| Možnosť | Účinok |
|---|---|
| `--silent` | Nainštalovať alebo aktualizovať bez okna. Bez ďalšej možnosti: iba pre konto, ktoré príkaz spúšťa. |
| `--all-users` | Pre všetkých používateľov do priečinka `C:\Program Files\Isolarium`. Príkaz už na to musí bežať s právami správcu (napríklad ako SYSTEM v nástroji na distribúciu softvéru); bez okna sa žiadna výzva Kontroly používateľských kont nezobrazí. |
| `--no-start-menu-shortcut` | Žiadny odkaz v ponuke Štart. |
| `--no-desktop-shortcut` | Žiadny odkaz na pracovnej ploche. |
| `--language <kód>` | Jazyk denníka a odkazov, napríklad `de` alebo `en`. Ak konto, ktoré príkaz spúšťa, ešte nemá žiadne nastavenia, spustí sa v ňom v tomto jazyku aj Isolarium. Bez tejto možnosti platí jazyk systému Windows. |
| `--log <súbor>` | Zapíše výsledok a hlásenie do tohto súboru. |

Rovnako ticho sa dá aj odinštalovať, a to odinštalačným programom v priečinku programu:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Cesta\odinstalovanie.log]
```

Bez `--all-users` odstráni príkaz inštaláciu „iba pre mňa“ konta, ktoré ho spúšťa. Údaje používateľov tiché odinštalovanie nikdy neodstráni.

**Návratové kódy:**

| Kód | Význam |
|---|---|
| `0` | Úspech. |
| `10` | Isolarium je ešte spustené (v konte, ktoré príkaz spúšťa). Nič sa nezmenilo. |
| `11` | Isolarium je ešte spustené v inom prihlásenom používateľskom konte. Nič sa nezmenilo. |
| `12` | Nenašla sa žiadna inštalácia (odinštalovanie). |
| `13` | Chýbajúci alebo poškodený inštalačný balík – napríklad sa namiesto inštalátora spustil odinštalačný program. |
| `14` | Chýba prístup na zápis do priečinka inštalácie. |
| `15` | Priečinok inštalácie sa nedá použiť (napríklad cudzí priečinok, ktorý nie je prázdny). |
| `16` | Inštalačný súbor bol zmenený počas výzvy Kontroly používateľských kont; z bezpečnostných dôvodov sa nič nenainštalovalo (iba s oknom). |
| `87` | Neznáme alebo neprípustné možnosti. |
| `740` | „Pre všetkých používateľov“ bez práv správcu. |
| `1223` | Výzva Kontroly používateľských kont bola zamietnutá (iba s oknom). |
| `1603` | Iná chyba; podrobnosti v denníku (`--log`). |
| `1618` | Práve beží iný inštalátor Isolarium. |

> **Zabezpečenie:** Tichú inštaláciu pre všetkých používateľov spúšťajte iba z priečinka, ktorý môžu meniť výlučne správcovia – nie z priečinka Stiahnuté súbory niektorého používateľa. Inak by sa s právami správcu mohla načítať cudzia knižnica DLL, ktorá tam bola uložená. Nástroje na distribúciu softvéru, ktoré bežia ako SYSTEM, to zvyčajne už spĺňajú.
