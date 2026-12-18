# Installation {#installation}

Isolarium finns i två former. Båda hittar du på projektets versionssida:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Fil | Användning |
|---|---|
| `Isolarium-<Version>-Setup.exe` (även som `Isolarium-Setup.exe`) | **Installationsprogram (rekommenderas).** En enda fil som installerar Isolarium för ditt användarkonto. |
| `Isolarium-<Version>-win-x64.zip` | **Utan installation (portabel).** Packa upp och starta. |

I stället för `<Version>` står versionsnumret i filnamnet, till exempel `0.2.4`.

## Kontrollera nedladdningen (rekommenderas) {#verifying-the-download-recommended}

Bredvid varje fil finns en *kontrollsumma* (SHA-256) på versionssidan. Med den kan du kontrollera att filen har kommit fram fullständig och oförändrad:

1. Öppna mappen med den nedladdade filen i Utforskaren.
2. Högerklicka på ett tomt ställe i mappen och välj **Öppna i Terminal**.
3. Skriv följande kommando (med namnet på din fil) och tryck på Enter:

   ```
   Get-FileHash .\Isolarium-0.2.4-Setup.exe -Algorithm SHA256
   ```

4. Jämför den långa teckensträngen som visas (*hash*) med värdet på versionssidan eller i filen `….sha256`. Om de stämmer överens är allt i ordning.

## Installationsprogram (Setup) {#installer-setup}

Installationsprogrammet behöver **ingen administratörsbehörighet**: Isolarium installeras bara för ditt användarkonto. Det ändrar inga virtuella datorer, hårddiskar, kontrollpunkter eller växlar.

![Installationsprogrammet börjar med välkomstsidan och valet av språk.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Välkommen:** Starta `Isolarium-<Version>-Setup.exe`. Installationsprogrammet visas på samma språk som ditt Windows. Under **Språk** kan du välja ett annat; vid en ny installation gäller det även för Isolarium. Klicka på **Nästa**.
2. **Systemkontroll:** Installationsprogrammet visar vad som finns tillgängligt på din dator: Windows-utgåva, Hyper-V, Windows-sandlåda och medlemskapet i gruppen ”Hyper-V-administratörer”. Kontrollen ändrar ingenting, och installationen är möjlig i alla fall.

   ![Systemkontrollen visar om Hyper-V och Windows-sandlåda är tillgängliga.](../images/en/16-setup-systempruefung.png){width=13cm}

   Om ditt konto ännu inte är medlem i gruppen erbjuder installationsprogrammet kryssrutan **Lägg till mitt konto i gruppen ”Hyper-V-administratörer”**. Om du markerar den frågar Kontroll av användarkonto en gång efter installationen. Medlemskapet gäller först när du har loggat ut från Windows och loggat in igen.
3. **Installationsmapp:** Förvald är `%LOCALAPPDATA%\Programs\Isolarium` (en mapp i din användarprofil). Det är bäst att behålla den.
4. **Alternativ:** Välj om genvägar ska skapas på Start-menyn och på skrivbordet. Sammanfattningen visar allt en gång till. Klicka på **Installera**.
5. **Klart:** Efter några sekunder är Isolarium installerat och visas under **Inställningar** › **Appar** › **Installerade appar**. Med **Slutför** stänger du installationsprogrammet.

## Uppdatera till en ny version {#updating-to-a-new-version}

Ladda ned installationsprogrammet för den nya versionen och starta det. Det känner igen den befintliga installationen och ersätter programfilerna. **Dina inställningar och sandlådeprofiler finns kvar.** Stäng Isolarium först – installationsprogrammet påpekar det om programmet fortfarande körs.

## Portabel version (ZIP) {#portable-version-zip}

1. Ladda ned `Isolarium-<Version>-win-x64.zip` och kontrollera kontrollsumman enligt ovan.
2. Högerklicka på ZIP-filen och välj **Extrahera alla…**. Välj en mapp, till exempel `C:\Tools\Isolarium`.
3. Starta `Isolarium.exe` i den uppackade mappen. Starta inte programmet direkt från ZIP-filen.

Installationsprogrammet och ZIP-versionen använder samma datamapp. Du kan alltså när som helst byta från den ena versionen till den andra utan att förlora inställningar.

## Varningen ”Windows skyddade datorn” {#warning-windows-protected-your-pc}

Isolarium och installationsprogrammet är inte digitalt signerade. Vid den första starten kan Windows därför visa det blå meddelandet **Windows skyddade datorn** (SmartScreen). Klicka då på **Mer information** och sedan på **Kör ändå** – men bara om filens kontrollsumma stämmer överens med den på versionssidan.
