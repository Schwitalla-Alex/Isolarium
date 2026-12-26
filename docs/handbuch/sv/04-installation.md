# Installation {#installation}

Isolarium finns i två former. Båda hittar du på projektets versionssida:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Fil | Användning |
|---|---|
| `Isolarium-<Version>-Setup.exe` (även som `Isolarium-Setup.exe`) | **Installationsprogram (rekommenderas).** En enda fil som installerar Isolarium endast för ditt användarkonto eller för alla användare av datorn. |
| `Isolarium-<Version>-win-x64.zip` | **Utan installation (portabel).** Packa upp och starta. |

I stället för `<Version>` står versionsnumret i filnamnet, till exempel `0.3.0`.

## Kontrollera nedladdningen (rekommenderas) {#verifying-the-download-recommended}

Bredvid varje fil finns en *kontrollsumma* (SHA-256) på versionssidan. Med den kan du kontrollera att filen har kommit fram fullständig och oförändrad:

1. Öppna mappen med den nedladdade filen i Utforskaren.
2. Högerklicka på ett tomt ställe i mappen och välj **Öppna i Terminal**.
3. Skriv följande kommando (med namnet på din fil) och tryck på Enter:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Jämför den långa teckensträngen som visas (*hash*) med värdet på versionssidan eller i filen `….sha256`. Om de stämmer överens är allt i ordning.

## Installationsprogram (Setup) {#installer-setup}

Själva installationsprogrammet körs utan administratörsbehörighet. Det ändrar inga virtuella datorer, hårddiskar, kontrollpunkter eller växlar.

![Installationsprogrammet börjar med välkomstsidan och valet av språk.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Välkommen:** Starta `Isolarium-<Version>-Setup.exe`. Installationsprogrammet visas på samma språk som ditt Windows. Under **Språk** kan du välja ett annat; vid en ny installation gäller det även för Isolarium. Klicka på **Nästa**.
2. **Systemkontroll:** Installationsprogrammet visar vad som finns tillgängligt på din dator: Windows-utgåva, Hyper-V, Windows-sandlåda och medlemskapet i gruppen ”Hyper-V-administratörer”. Kontrollen ändrar ingenting, och installationen är möjlig i alla fall.

   ![Systemkontrollen visar om Hyper-V och Windows-sandlåda är tillgängliga.](../images/en/16-setup-systempruefung.png){width=13cm}

   Om ditt konto ännu inte är medlem i gruppen erbjuder installationsprogrammet kryssrutan **Lägg till mitt konto i gruppen ”Hyper-V-administratörer”**. Om du markerar den frågar Kontroll av användarkonto en gång efter installationen. Medlemskapet gäller först när du har loggat ut från Windows och loggat in igen.
3. **Installationstyp och mapp:** Välj vem Isolarium ska installeras för (se nedan).

   ![På den här sidan väljer du ”Endast för mig” eller ”För alla användare”.](../images/en/20-setup-installationsart.png){width=13cm}

4. **Alternativ:** Välj om genvägar ska skapas på Start-menyn och på skrivbordet. Sammanfattningen visar allt en gång till. Klicka på **Installera**.
5. **Klart:** Efter några sekunder är Isolarium installerat och visas under **Inställningar** › **Appar** › **Installerade appar**. Med **Slutför** stänger du installationsprogrammet.

### Endast för mig eller för alla användare? {#just-for-me-or-for-all-users}

| Installationstyp | Mapp | Vad det innebär |
|-----|------------|--------|
| **Endast för mig** (förvalt) | `%LOCALAPPDATA%\Programs\Isolarium` (i din användarprofil, kan ändras) | Ingen administratörsbehörighet krävs. Isolarium är endast tillgängligt för ditt användarkonto. |
| **För alla användare** | `C:\Program Files\Isolarium` (fast) | Isolarium är tillgängligt för alla användarkonton på datorn. Endast administratörer kan ändra programfilerna. Windows ber en gång om administratörsbehörighet vid installationen. |

**För alla användare** är det säkrare valet om Isolarium ibland ska köras med administratörsbehörighet: en mapp i din användarprofil kan även ändras av andra program utan administratörsbehörighet (se kapitlet [Första start och behörigheter](#first-start-and-permissions)).

Vid **För alla användare** (och när ditt konto läggs till i gruppen) nämner frågan från Kontroll av användarkonto programmet **Windows PowerShell** från Microsoft. Det är avsiktligt: Windows PowerShell kopierar först installationsprogrammet till en mapp som endast administratörer kan ändra, och startar det först där med administratörsbehörighet. På så sätt kan ingen fil från din mapp Hämtade filer läsas in med administratörsbehörighet. Innan dess kontrollerar det att kopian exakt motsvarar det installationsprogram som du startade; om filen har ändrats under tiden avbryts det utan att något installeras. Sammanfattningen före **Installera** påpekar den här frågan.

Om Isolarium redan är installerat **endast för dig** och du väljer **För alla användare** erbjuder installationsprogrammet att ta bort den tidigare installationen. Dina inställningar och sandlådeprofiler finns kvar. Om du behåller båda heter din egen installation ”Isolarium (endast för mig)” på Start-menyn.

## Uppdatera till en ny version {#updating-to-a-new-version}

Ladda ned installationsprogrammet för den nya versionen och starta det. Det känner igen den befintliga installationen inklusive installationstypen och ersätter programfilerna i samma mapp. **Dina inställningar och sandlådeprofiler finns kvar.**

Installationsprogrammet packar först upp den nya versionen fullständigt och byter först därefter ut filerna. Om något går fel finns den tidigare versionen kvar oförändrad.

Stäng Isolarium först. Om Isolarium fortfarande körs – även i ett annat inloggat användarkonto – ändrar installationsprogrammet ingenting och talar om varför.

## Portabel version (ZIP) {#portable-version-zip}

1. Ladda ned `Isolarium-<Version>-win-x64.zip` och kontrollera kontrollsumman enligt ovan.
2. Högerklicka på ZIP-filen och välj **Extrahera alla…**. Välj en mapp, till exempel `C:\Tools\Isolarium`.
3. Starta `Isolarium.exe` i den uppackade mappen. Starta inte programmet direkt från ZIP-filen.

Installationsprogrammet och ZIP-versionen använder samma datamapp. Du kan alltså när som helst byta från den ena versionen till den andra utan att förlora inställningar.

## Varningen ”Windows skyddade datorn” {#warning-windows-protected-your-pc}

Isolarium och installationsprogrammet är inte digitalt signerade. Vid den första starten kan Windows därför visa det blå meddelandet **Windows skyddade datorn** (SmartScreen). Klicka då på **Mer information** och sedan på **Kör ändå** – men bara om filens kontrollsumma stämmer överens med den på versionssidan.

## Tyst installation (för administratörer) {#silent-installation-for-administrators}

För programvarudistribution och skript kan installationsprogrammet även installera utan fönster. Resultatet anges i returkoden.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language sv] [--log C:\Path\setup.log]
```

| Parameter | Verkan |
|---|---|
| `--silent` | Installera eller uppdatera utan fönster. Utan ytterligare parametrar: endast för det konto som kör kommandot. |
| `--all-users` | För alla användare, i `C:\Program Files\Isolarium`. Kommandot måste då redan köras med administratörsbehörighet (till exempel som SYSTEM i programvarudistributionen); utan fönster visas ingen fråga från Kontroll av användarkonto. |
| `--no-start-menu-shortcut` | Ingen genväg på Start-menyn. |
| `--no-desktop-shortcut` | Ingen genväg på skrivbordet. |
| `--language <code>` | Språk för loggen och genvägarna, till exempel `sv` eller `en`. Om kontot som kör kommandot ännu inte har några inställningar startar Isolarium även på det här språket där. Utan parametern gäller språket i Windows. |
| `--log <file>` | Skriver resultatet och meddelandet till den här filen. |

Avinstallationen fungerar också tyst, med avinstallationsprogrammet i programmappen:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Path\uninstall.log]
```

Utan `--all-users` tar kommandot bort installationen ”endast för mig” för det konto som kör kommandot. Den tysta avinstallationen tar aldrig bort användarnas data.

**Returkoder:**

| Kod | Betydelse |
|---|---|
| `0` | Lyckades. |
| `10` | Isolarium körs fortfarande (i det konto som kör kommandot). Ingenting har ändrats. |
| `11` | Isolarium körs fortfarande i ett annat inloggat användarkonto. Ingenting har ändrats. |
| `12` | Ingen installation hittades (avinstallation). |
| `13` | Installationspaketet saknas eller är skadat – till exempel startades avinstallationsprogrammet i stället för installationsprogrammet. |
| `14` | Ingen skrivåtkomst till installationsmappen. |
| `15` | Installationsmappen kan inte användas (till exempel en främmande mapp som inte är tom). |
| `16` | Installationsfilen ändrades under frågan från Kontroll av användarkonto; av säkerhetsskäl installerades ingenting (endast med fönster). |
| `87` | Okända eller ogiltiga parametrar. |
| `740` | ”För alla användare” utan administratörsbehörighet. |
| `1223` | Frågan från Kontroll av användarkonto avböjdes (endast med fönster). |
| `1603` | Annat fel; mer information i loggen (`--log`). |
| `1618` | Ett annat installationsprogram för Isolarium körs redan. |

> **Säkerhet:** Starta den tysta installationen för alla användare endast från en mapp som bara administratörer kan ändra – inte från en användares mapp Hämtade filer. Annars kan en främmande DLL som placerats där läsas in med administratörsbehörighet. Programvarudistributioner som körs som SYSTEM uppfyller oftast redan detta.
