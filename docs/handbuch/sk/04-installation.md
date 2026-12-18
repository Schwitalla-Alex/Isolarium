# Inštalácia {#installation}

Isolarium existuje v dvoch podobách. Obe nájdete na stránke vydaní projektu:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Súbor | Na čo slúži |
|---|---|
| `Isolarium-<Version>-Setup.exe` (aj ako `Isolarium-Setup.exe`) | **Inštalačný program (odporúča sa).** Jeden súbor, nainštaluje Isolarium pre vaše používateľské konto. |
| `Isolarium-<Version>-win-x64.zip` | **Bez inštalácie (prenosná verzia).** Rozbaliť a spustiť. |

Namiesto `<Version>` je v názve súboru číslo verzie, napríklad `0.2.3`.

## Kontrola stiahnutého súboru (odporúča sa) {#verifying-the-download-recommended}

Vedľa každého súboru je na stránke vydaní *kontrolný súčet* (SHA-256). Pomocou neho overíte, že súbor k vám prišiel úplný a nezmenený:

1. Otvorte priečinok so stiahnutým súborom v Prieskumníkovi.
2. Kliknite pravým tlačidlom myši na prázdne miesto v priečinku a vyberte **Otvoriť v termináli**.
3. Napíšte nasledujúci príkaz (s názvom vášho súboru) a stlačte kláves Enter:

   ```
   Get-FileHash .\Isolarium-0.2.3-Setup.exe -Algorithm SHA256
   ```

4. Porovnajte zobrazený dlhý reťazec znakov (*hash*) s hodnotou na stránke vydaní alebo v súbore `….sha256`. Ak sa zhodujú, všetko je v poriadku.

## Inštalačný program (Setup) {#installer-setup}

Inštalátor **nepotrebuje práva správcu**: Isolarium sa nainštaluje iba pre vaše používateľské konto. Nemení žiadne virtuálne počítače, pevné disky, kontrolné body ani prepínače.

![Inštalátor sa začína privítaním a výberom jazyka.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Vitajte:** Spustite `Isolarium-<Version>-Setup.exe`. Inštalátor sa zobrazí v jazyku vášho systému Windows. V časti **Jazyk** môžete vybrať iný; pri novej inštalácii platí aj pre Isolarium. Kliknite na **Ďalej**.
2. **Kontrola systému:** Inštalátor ukáže, čo je na vašom počítači pripravené: edícia Windows, Hyper-V, Windows Sandbox a členstvo v skupine „Správcovia technológie Hyper-V“. Kontrola nič nemení a inštalácia je možná v každom prípade.

   ![Kontrola systému ukazuje, či sú Hyper-V a Windows Sandbox pripravené.](../images/en/16-setup-systempruefung.png){width=13cm}

   Ak vaše konto ešte nie je členom skupiny, inštalátor ponúkne políčko **Pridať moje konto do skupiny „Správcovia technológie Hyper-V“**. Ak ho začiarknete, Kontrola používateľských kont sa po inštalácii raz opýta. Členstvo začne platiť až po odhlásení zo systému Windows a opätovnom prihlásení.
3. **Priečinok inštalácie:** Predvolený je `%LOCALAPPDATA%\Programs\Isolarium` (priečinok vo vašom používateľskom profile). Najlepšie ho ponechajte.
4. **Možnosti:** Vyberte, či sa majú vytvoriť odkazy v ponuke Štart a na pracovnej ploche. Súhrn ešte raz ukáže všetko. Kliknite na **Inštalovať**.
5. **Hotovo:** Po niekoľkých sekundách je Isolarium nainštalované a zobrazí sa v časti **Nastavenia** › **Aplikácie** › **Nainštalované aplikácie**. Tlačidlom **Dokončiť** zatvoríte inštalátor.

## Aktualizácia na novú verziu {#updating-to-a-new-version}

Stiahnite si inštalátor novej verzie a spustite ho. Rozpozná existujúcu inštaláciu a nahradí súbory programu. **Vaše nastavenia a profily sandboxu sa zachovajú.** Isolarium najprv zatvorte – inštalátor vás upozorní, ak je ešte spustené.

## Prenosná verzia (ZIP) {#portable-version-zip}

1. Stiahnite si `Isolarium-<Version>-win-x64.zip` a skontrolujte kontrolný súčet ako vyššie.
2. Kliknite pravým tlačidlom myši na súbor ZIP a vyberte **Extrahovať všetko …**. Vyberte priečinok, napríklad `C:\Tools\Isolarium`.
3. V rozbalenom priečinku spustite `Isolarium.exe`. Program nespúšťajte priamo zo súboru ZIP.

Inštalátor aj súbor ZIP používajú rovnaký priečinok s údajmi. Kedykoľvek teda môžete prejsť z jednej verzie na druhú bez straty nastavení.

## Upozornenie „Systém Windows ochránil váš počítač“ {#warning-windows-protected-your-pc}

Isolarium ani inštalátor nie sú digitálne podpísané. Pri prvom spustení preto Windows za určitých okolností zobrazí modré hlásenie **Systém Windows ochránil váš počítač** (SmartScreen). Kliknite potom na **Ďalšie informácie** a následne na **Spustiť aj tak** – ale iba vtedy, ak sa kontrolný súčet súboru zhoduje so súčtom na stránke vydaní.
