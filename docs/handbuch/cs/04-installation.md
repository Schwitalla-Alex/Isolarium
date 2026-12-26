# Instalace {#installation}

Isolarium je k dispozici ve dvou podobách. Obě najdete na stránce vydání projektu:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Soubor | K čemu slouží |
|---|---|
| `Isolarium-<Version>-Setup.exe` (také jako `Isolarium-Setup.exe`) | **Instalační program (doporučeno).** Jeden soubor, nainstaluje Isolarium jen pro váš uživatelský účet nebo pro všechny uživatele počítače. |
| `Isolarium-<Version>-win-x64.zip` | **Bez instalace (přenosná verze).** Rozbalit a spustit. |

Místo `<Version>` obsahuje název souboru číslo verze, například `0.3.0`.

## Kontrola staženého souboru (doporučeno) {#verifying-the-download-recommended}

Vedle každého souboru je na stránce vydání *kontrolní součet* (SHA-256). Podle něj zjistíte, že soubor k vám dorazil úplný a nezměněný:

1. Otevřete složku se staženým souborem v Průzkumníku souborů.
2. Klikněte pravým tlačítkem myši na volné místo ve složce a zvolte **Otevřít v terminálu**.
3. Zadejte následující příkaz (s názvem vašeho souboru) a stiskněte klávesu Enter:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Porovnejte zobrazený dlouhý řetězec znaků (*hash*) s hodnotou na stránce vydání nebo v souboru `….sha256`. Pokud se shodují, je vše v pořádku.

## Instalační program (Setup) {#installer-setup}

Samotný instalační program běží bez práv správce. Nemění žádné virtuální počítače, disky, kontrolní body ani přepínače.

![Instalační program začíná uvítáním a volbou jazyka.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Vítejte:** Spusťte `Isolarium-<Version>-Setup.exe`. Instalační program se zobrazí v jazyce vašeho systému Windows. V poli **Jazyk** můžete zvolit jiný; při nové instalaci platí i pro Isolarium. Klikněte na **Další**.
2. **Kontrola systému:** Instalační program ukáže, co je ve vašem počítači k dispozici: edice Windows, Hyper-V, Windows Sandbox a členství ve skupině „Správci technologie Hyper-V“. Kontrola nic nemění a instalace je možná v každém případě.

   ![Kontrola systému ukazuje, zda jsou Hyper-V a Windows Sandbox k dispozici.](../images/en/16-setup-systempruefung.png){width=13cm}

   Pokud váš účet ještě není členem skupiny, nabídne instalační program zaškrtávací políčko **Přidat můj účet do skupiny „Správci technologie Hyper-V“**. Pokud ho zaškrtnete, zobrazí se po instalaci jednou výzva nástroje Řízení uživatelských účtů. Členství začne platit až po odhlášení ze systému Windows a opětovném přihlášení.
3. **Typ instalace a složka:** Zvolte, pro koho se Isolarium nainstaluje (viz níže).

   ![Na této stránce zvolíte „Jen pro mě“ nebo „Pro všechny uživatele“.](../images/en/20-setup-installationsart.png){width=13cm}

4. **Možnosti:** Zvolte, zda se mají vytvořit zástupci v nabídce Start a na ploše. Souhrn ještě jednou zobrazí vše. Klikněte na **Instalovat**.
5. **Hotovo:** Po několika sekundách je Isolarium nainstalováno a zobrazí se v části **Nastavení** › **Aplikace** › **Nainstalované aplikace**. Tlačítkem **Dokončit** instalační program zavřete.

### Jen pro mě, nebo pro všechny uživatele? {#just-for-me-or-for-all-users}

| Typ instalace | Složka | Co to znamená |
|-----|------------|--------|
| **Jen pro mě** (předvoleno) | `%LOCALAPPDATA%\Programs\Isolarium` (ve vašem uživatelském profilu, lze změnit) | Nejsou potřeba práva správce. Isolarium je k dispozici jen vašemu uživatelskému účtu. |
| **Pro všechny uživatele** | `C:\Program Files\Isolarium` (pevně daná) | Isolarium je k dispozici všem uživatelským účtům počítače. Programové soubory mohou měnit jen správci. Windows si při instalaci jednou vyžádá práva správce. |

**Pro všechny uživatele** je bezpečnější volba, pokud má Isolarium občas běžet s právy správce: složku ve vašem uživatelském profilu by mohly změnit i jiné programy bez práv správce (viz kapitola [První spuštění a oprávnění](#first-start-and-permissions)).

Výzva nástroje Řízení uživatelských účtů uvádí u volby **Pro všechny uživatele** (a při přidání do skupiny) program **Windows PowerShell** od společnosti Microsoft. Je to záměr: Windows PowerShell nejprve zkopíruje instalační program do složky, kterou mohou měnit jen správci, a teprve tam ho spustí s právy správce. Díky tomu nelze s právy správce načíst žádný soubor z vaší složky se staženými soubory. Předtím ověří, že kopie přesně odpovídá instalačnímu programu, který jste spustili; pokud byl soubor mezitím změněn, skončí, aniž by cokoli nainstaloval. Souhrn před tlačítkem **Instalovat** na tuto výzvu upozorní.

Pokud je Isolarium už nainstalováno **jen pro vás** a zvolíte **Pro všechny uživatele**, nabídne instalační program odebrání dosavadní instalace. Vaše nastavení a profily sandboxu přitom zůstanou zachovány. Pokud ponecháte obě, jmenuje se vaše vlastní instalace v nabídce Start „Isolarium (jen pro mě)“.

## Aktualizace na novou verzi {#updating-to-a-new-version}

Stáhněte instalační program nové verze a spusťte ho. Rozpozná existující instalaci včetně typu instalace a nahradí soubory programu ve stejné složce. **Vaše nastavení a profily sandboxu zůstanou zachovány.**

Instalační program nejprve novou verzi úplně rozbalí a teprve potom vymění soubory. Pokud se přitom něco pokazí, je původní verze zpět beze změny.

Isolarium předtím zavřete. Pokud Isolarium ještě běží – i v jiném přihlášeném uživatelském účtu –, instalační program nic nezmění a sdělí, čím to je.

## Přenosná verze (ZIP) {#portable-version-zip}

1. Stáhněte `Isolarium-<Version>-win-x64.zip` a zkontrolujte kontrolní součet jako výše.
2. Klikněte pravým tlačítkem myši na soubor ZIP a zvolte **Extrahovat vše …**. Vyberte složku, například `C:\Tools\Isolarium`.
3. V rozbalené složce spusťte `Isolarium.exe`. Nespouštějte program přímo ze souboru ZIP.

Instalační program i verze ZIP používají stejnou složku dat. Můžete tedy kdykoli přejít z jedné verze na druhou, aniž byste přišli o nastavení.

## Upozornění „Windows ochránil váš počítač“ {#warning-windows-protected-your-pc}

Isolarium ani instalační program nejsou digitálně podepsané. Při prvním spuštění proto Windows za určitých okolností zobrazí modrou zprávu **Windows ochránil váš počítač** (SmartScreen). Klikněte pak na **Další informace** a potom na **Přesto spustit** – ale jen tehdy, když se kontrolní součet souboru shoduje s hodnotou na stránce vydání.

## Tichá instalace (pro správce) {#silent-installation-for-administrators}

Pro distribuci softwaru a skripty instaluje instalační program i bez okna. Výsledek udává návratový kód.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language cs] [--log C:\Cesta\setup.log]
```

| Možnost | Účinek |
|---|---|
| `--silent` | Nainstalovat nebo aktualizovat bez okna. Bez další možnosti: jen pro účet, který příkaz spouští. |
| `--all-users` | Pro všechny uživatele do složky `C:\Program Files\Isolarium`. Příkaz k tomu už musí běžet s právy správce (například jako SYSTEM v nástroji pro distribuci softwaru); bez okna se žádná výzva nástroje Řízení uživatelských účtů nezobrazí. |
| `--no-start-menu-shortcut` | Žádný zástupce v nabídce Start. |
| `--no-desktop-shortcut` | Žádný zástupce na ploše. |
| `--language <kód>` | Jazyk protokolu a zástupců, například `de` nebo `en`. Pokud účet, který příkaz spouští, ještě nemá žádná nastavení, spustí se v něm v tomto jazyce i Isolarium. Bez této možnosti platí jazyk systému Windows. |
| `--log <soubor>` | Zapíše výsledek a zprávu do tohoto souboru. |

Stejně tiše lze i odinstalovat, a to odinstalačním programem ve složce programu:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Cesta\odinstalace.log]
```

Bez `--all-users` odebere příkaz instalaci „jen pro mě“ účtu, který ho spouští. Data uživatelů tichá odinstalace nikdy neodstraní.

**Návratové kódy:**

| Kód | Význam |
|---|---|
| `0` | Úspěch. |
| `10` | Isolarium ještě běží (v účtu, který příkaz spouští). Nic nebylo změněno. |
| `11` | Isolarium ještě běží v jiném přihlášeném uživatelském účtu. Nic nebylo změněno. |
| `12` | Nebyla nalezena žádná instalace (odinstalace). |
| `13` | Chybějící nebo poškozený instalační balíček – například byl místo instalačního programu spuštěn odinstalační program. |
| `14` | Chybí oprávnění k zápisu do instalační složky. |
| `15` | Instalační složku nelze použít (například cizí složka, která není prázdná). |
| `16` | Instalační soubor byl změněn během výzvy nástroje Řízení uživatelských účtů; z bezpečnostních důvodů nebylo nic nainstalováno (jen s oknem). |
| `87` | Neznámé nebo nepřípustné možnosti. |
| `740` | „Pro všechny uživatele“ bez práv správce. |
| `1223` | Výzva nástroje Řízení uživatelských účtů byla odmítnuta (jen s oknem). |
| `1603` | Jiná chyba; podrobnosti v protokolu (`--log`). |
| `1618` | Právě běží jiný instalační program Isolarium. |

> **Zabezpečení:** Tichou instalaci pro všechny uživatele spouštějte jen ze složky, kterou mohou měnit výhradně správci – ne ze složky se staženými soubory některého uživatele. Jinak by se s právy správce mohla načíst cizí knihovna DLL, která tam byla uložena. Nástroje pro distribuci softwaru, které běží jako SYSTEM, to obvykle už splňují.
