# Instalace {#installation}

Isolarium je k dispozici ve dvou podobách. Obě najdete na stránce vydání projektu:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Soubor | K čemu slouží |
|---|---|
| `Isolarium-<Version>-Setup.exe` (také jako `Isolarium-Setup.exe`) | **Instalační program (doporučeno).** Jeden soubor, nainstaluje Isolarium pro váš uživatelský účet. |
| `Isolarium-<Version>-win-x64.zip` | **Bez instalace (přenosná verze).** Rozbalit a spustit. |

Místo `<Version>` obsahuje název souboru číslo verze, například `0.2.3`.

## Kontrola staženého souboru (doporučeno) {#verifying-the-download-recommended}

Vedle každého souboru je na stránce vydání *kontrolní součet* (SHA-256). Podle něj zjistíte, že soubor k vám dorazil úplný a nezměněný:

1. Otevřete složku se staženým souborem v Průzkumníku souborů.
2. Klikněte pravým tlačítkem myši na volné místo ve složce a zvolte **Otevřít v terminálu**.
3. Zadejte následující příkaz (s názvem vašeho souboru) a stiskněte klávesu Enter:

   ```
   Get-FileHash .\Isolarium-0.2.3-Setup.exe -Algorithm SHA256
   ```

4. Porovnejte zobrazený dlouhý řetězec znaků (*hash*) s hodnotou na stránce vydání nebo v souboru `….sha256`. Pokud se shodují, je vše v pořádku.

## Instalační program (Setup) {#installer-setup}

Instalační program **nepotřebuje práva správce**: Isolarium se instaluje jen pro váš uživatelský účet. Nemění žádné virtuální počítače, disky, kontrolní body ani přepínače.

![Instalační program začíná uvítáním a volbou jazyka.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Vítejte:** Spusťte `Isolarium-<Version>-Setup.exe`. Instalační program se zobrazí v jazyce vašeho systému Windows. V poli **Jazyk** můžete zvolit jiný; při nové instalaci platí i pro Isolarium. Klikněte na **Další**.
2. **Kontrola systému:** Instalační program ukáže, co je ve vašem počítači k dispozici: edice Windows, Hyper-V, Windows Sandbox a členství ve skupině „Správci technologie Hyper-V“. Kontrola nic nemění a instalace je možná v každém případě.

   ![Kontrola systému ukazuje, zda jsou Hyper-V a Windows Sandbox k dispozici.](../images/en/16-setup-systempruefung.png){width=13cm}

   Pokud váš účet ještě není členem skupiny, nabídne instalační program zaškrtávací políčko **Přidat můj účet do skupiny „Správci technologie Hyper-V“**. Pokud ho zaškrtnete, zobrazí se po instalaci jednou výzva nástroje Řízení uživatelských účtů. Členství začne platit až po odhlášení ze systému Windows a opětovném přihlášení.
3. **Instalační složka:** Předvolena je `%LOCALAPPDATA%\Programs\Isolarium` (složka ve vašem uživatelském profilu). Nejlépe ji ponechte.
4. **Možnosti:** Zvolte, zda se mají vytvořit zástupci v nabídce Start a na ploše. Souhrn ještě jednou zobrazí vše. Klikněte na **Instalovat**.
5. **Hotovo:** Po několika sekundách je Isolarium nainstalováno a zobrazí se v části **Nastavení** › **Aplikace** › **Nainstalované aplikace**. Tlačítkem **Dokončit** instalační program zavřete.

## Aktualizace na novou verzi {#updating-to-a-new-version}

Stáhněte instalační program nové verze a spusťte ho. Rozpozná existující instalaci a nahradí soubory programu. **Vaše nastavení a profily sandboxu zůstanou zachovány.** Isolarium předtím zavřete – instalační program vás na to upozorní, pokud ještě běží.

## Přenosná verze (ZIP) {#portable-version-zip}

1. Stáhněte `Isolarium-<Version>-win-x64.zip` a zkontrolujte kontrolní součet jako výše.
2. Klikněte pravým tlačítkem myši na soubor ZIP a zvolte **Extrahovat vše …**. Vyberte složku, například `C:\Tools\Isolarium`.
3. V rozbalené složce spusťte `Isolarium.exe`. Nespouštějte program přímo ze souboru ZIP.

Instalační program i verze ZIP používají stejnou složku dat. Můžete tedy kdykoli přejít z jedné verze na druhou, aniž byste přišli o nastavení.

## Upozornění „Windows ochránil váš počítač“ {#warning-windows-protected-your-pc}

Isolarium ani instalační program nejsou digitálně podepsané. Při prvním spuštění proto Windows za určitých okolností zobrazí modrou zprávu **Windows ochránil váš počítač** (SmartScreen). Klikněte pak na **Další informace** a potom na **Přesto spustit** – ale jen tehdy, když se kontrolní součet souboru shoduje s hodnotou na stránce vydání.
