# Instalare {#installation}

Isolarium este disponibil în două forme. Pe amândouă le găsiți pe pagina de versiuni a proiectului:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Fișier | Pentru ce |
|---|---|
| `Isolarium-<Version>-Setup.exe` (și ca `Isolarium-Setup.exe`) | **Program de instalare (recomandat).** Un singur fișier, instalează Isolarium pentru contul dvs. de utilizator. |
| `Isolarium-<Version>-win-x64.zip` | **Fără instalare (portabil).** Dezarhivați și porniți. |

În locul `<Version>`, numele fișierului conține numărul versiunii, de exemplu `0.2.5`.

## Verificarea descărcării (recomandat) {#verifying-the-download-recommended}

Lângă fiecare fișier, pagina de versiuni conține o *sumă de control* (SHA-256). Cu ea verificați dacă fișierul a ajuns la dvs. complet și nemodificat:

1. Deschideți în Explorer folderul cu fișierul descărcat.
2. Faceți clic dreapta pe un loc liber din folder și alegeți **Deschidere în Terminal**.
3. Tastați comanda următoare (cu numele fișierului dvs.) și apăsați Enter:

   ```
   Get-FileHash .\Isolarium-0.2.5-Setup.exe -Algorithm SHA256
   ```

4. Comparați șirul lung de caractere afișat (*hash*) cu valoarea de pe pagina de versiuni sau din fișierul `….sha256`. Dacă cele două coincid, totul este în ordine.

## Programul de instalare (Setup) {#installer-setup}

Programul de instalare **nu necesită drepturi de administrator**: Isolarium se instalează doar pentru contul dvs. de utilizator. Nu modifică mașini virtuale, hard diskuri, puncte de control sau comutatoare.

![Programul de instalare începe cu mesajul de bun venit și alegerea limbii.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Bun venit:** Porniți `Isolarium-<Version>-Setup.exe`. Programul de instalare folosește limba sistemului dvs. Windows. La **Limbă** puteți alege alta; la o instalare nouă, aceasta se aplică și pentru Isolarium. Faceți clic pe **Următorul**.
2. **Verificarea sistemului:** Programul de instalare arată ce este disponibil pe computerul dvs.: ediția Windows, Hyper-V, Windows Sandbox și apartenența la grupul „Administratori Hyper-V”. Verificarea nu modifică nimic, iar instalarea este posibilă în orice caz.

   ![Verificarea sistemului arată dacă Hyper-V și Windows Sandbox sunt disponibile.](../images/en/16-setup-systempruefung.png){width=13cm}

   Dacă contul dvs. nu este încă membru al grupului, programul de instalare oferă opțiunea **Adăugați contul meu în grupul „Administratori Hyper-V”**. Dacă o bifați, Controlul cont utilizator vă solicită o dată confirmarea după instalare. Apartenența are efect abia după ce v-ați deconectat de la Windows și v-ați conectat din nou.
3. **Folder de instalare:** Este propus `%LOCALAPPDATA%\Programs\Isolarium` (un folder din profilul dvs. de utilizator). Cel mai bine este să îl păstrați.
4. **Opțiuni:** Alegeți dacă se creează comenzi rapide în meniul Start și pe desktop. Rezumatul arată încă o dată totul. Faceți clic pe **Instalare**.
5. **Gata:** După câteva secunde, Isolarium este instalat și apare la **Setări** › **Aplicații** › **Aplicații instalate**. Cu **Terminare** închideți programul de instalare.

## Actualizarea la o versiune nouă {#updating-to-a-new-version}

Descărcați programul de instalare al versiunii noi și porniți-l. Acesta recunoaște instalarea existentă și înlocuiește fișierele programului. **Setările și profilurile de sandbox se păstrează.** Închideți Isolarium înainte – programul de instalare vă atenționează dacă încă rulează.

## Versiunea portabilă (ZIP) {#portable-version-zip}

1. Descărcați `Isolarium-<Version>-win-x64.zip` și verificați suma de control ca mai sus.
2. Faceți clic dreapta pe fișierul ZIP și alegeți **Extragere totală…**. Alegeți un folder, de exemplu `C:\Tools\Isolarium`.
3. Porniți `Isolarium.exe` din folderul dezarhivat. Nu porniți programul direct din fișierul ZIP.

Programul de instalare și versiunea ZIP folosesc același folder de date. Prin urmare, puteți trece oricând de la o versiune la cealaltă fără a pierde setările.

## Avertismentul „Windows a protejat PC-ul” {#warning-windows-protected-your-pc}

Isolarium și programul de instalare nu sunt semnate digital. De aceea, la prima pornire, Windows poate afișa mesajul albastru **Windows a protejat PC-ul** (SmartScreen). Faceți clic atunci pe **Mai multe informații** și apoi pe **Rulați oricum** – dar numai dacă suma de control a fișierului coincide cu cea de pe pagina de versiuni.
