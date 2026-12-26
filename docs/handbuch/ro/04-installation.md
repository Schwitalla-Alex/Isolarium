# Instalare {#installation}

Isolarium este disponibil în două forme. Pe amândouă le găsiți pe pagina de versiuni a proiectului:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Fișier | Pentru ce |
|---|---|
| `Isolarium-<Version>-Setup.exe` (și ca `Isolarium-Setup.exe`) | **Program de instalare (recomandat).** Un singur fișier, instalează Isolarium doar pentru contul dvs. de utilizator sau pentru toți utilizatorii computerului. |
| `Isolarium-<Version>-win-x64.zip` | **Fără instalare (portabil).** Dezarhivați și porniți. |

În locul `<Version>`, numele fișierului conține numărul versiunii, de exemplu `0.3.0`.

## Verificarea descărcării (recomandat) {#verifying-the-download-recommended}

Lângă fiecare fișier, pagina de versiuni conține o *sumă de control* (SHA-256). Cu ea verificați dacă fișierul a ajuns la dvs. complet și nemodificat:

1. Deschideți în Explorer folderul cu fișierul descărcat.
2. Faceți clic dreapta pe un loc liber din folder și alegeți **Deschidere în Terminal**.
3. Tastați comanda următoare (cu numele fișierului dvs.) și apăsați Enter:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Comparați șirul lung de caractere afișat (*hash*) cu valoarea de pe pagina de versiuni sau din fișierul `….sha256`. Dacă cele două coincid, totul este în ordine.

## Programul de instalare (Setup) {#installer-setup}

Programul de instalare în sine rulează fără drepturi de administrator. Nu modifică mașini virtuale, hard diskuri, puncte de control sau comutatoare.

![Programul de instalare începe cu mesajul de bun venit și alegerea limbii.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Bun venit:** Porniți `Isolarium-<Version>-Setup.exe`. Programul de instalare folosește limba sistemului dvs. Windows. La **Limbă** puteți alege alta; la o instalare nouă, aceasta se aplică și pentru Isolarium. Faceți clic pe **Următorul**.
2. **Verificarea sistemului:** Programul de instalare arată ce este disponibil pe computerul dvs.: ediția Windows, Hyper-V, Windows Sandbox și apartenența la grupul „Administratori Hyper-V”. Verificarea nu modifică nimic, iar instalarea este posibilă în orice caz.

   ![Verificarea sistemului arată dacă Hyper-V și Windows Sandbox sunt disponibile.](../images/en/16-setup-systempruefung.png){width=13cm}

   Dacă contul dvs. nu este încă membru al grupului, programul de instalare oferă opțiunea **Adăugați contul meu în grupul „Administratori Hyper-V”**. Dacă o bifați, Controlul cont utilizator vă solicită o dată confirmarea după instalare. Apartenența are efect abia după ce v-ați deconectat de la Windows și v-ați conectat din nou.
3. **Tip de instalare și folder:** Alegeți pentru cine se instalează Isolarium (vedeți mai jos).

   ![Pe această pagină alegeți „Doar pentru mine” sau „Pentru toți utilizatorii”.](../images/en/20-setup-installationsart.png){width=13cm}

4. **Opțiuni:** Alegeți dacă se creează comenzi rapide în meniul Start și pe desktop. Rezumatul arată încă o dată totul. Faceți clic pe **Instalare**.
5. **Gata:** După câteva secunde, Isolarium este instalat și apare la **Setări** › **Aplicații** › **Aplicații instalate**. Cu **Terminare** închideți programul de instalare.

### Doar pentru mine sau pentru toți utilizatorii? {#just-for-me-or-for-all-users}

| Tip de instalare | Folder | Ce înseamnă |
|-----|------------|--------|
| **Doar pentru mine** (preselectat) | `%LOCALAPPDATA%\Programs\Isolarium` (în profilul dvs. de utilizator, se poate modifica) | Nu sunt necesare drepturi de administrator. Isolarium este disponibil doar pentru contul dvs. de utilizator. |
| **Pentru toți utilizatorii** | `C:\Program Files\Isolarium` (fix) | Isolarium este disponibil pentru toate conturile de utilizator ale computerului. Doar administratorii pot modifica fișierele programului. Windows solicită o dată drepturi de administrator la instalare. |

**Pentru toți utilizatorii** este alegerea mai sigură dacă Isolarium trebuie să ruleze din când în când cu drepturi de administrator: un folder din profilul dvs. de utilizator ar putea fi modificat și de alte programe fără drepturi de administrator (vedeți capitolul [Prima pornire și drepturi](#first-start-and-permissions)).

La **Pentru toți utilizatorii** (și la adăugarea în grup), solicitarea Controlului cont utilizator indică programul **Windows PowerShell** de la Microsoft. Acest lucru este intenționat: Windows PowerShell copiază mai întâi programul de instalare într-un folder pe care doar administratorii îl pot modifica și abia acolo îl pornește cu drepturi de administrator. Astfel, niciun fișier din folderul dvs. Descărcări nu poate fi încărcat cu drepturi de administrator. Înainte de aceasta, verifică dacă copia corespunde exact programului de instalare pe care l-ați pornit; dacă fișierul a fost modificat între timp, se oprește fără să instaleze nimic. Rezumatul dinaintea butonului **Instalare** semnalează această solicitare.

Dacă Isolarium este deja instalat **doar pentru dvs.** și alegeți **Pentru toți utilizatorii**, programul de instalare propune eliminarea instalării anterioare. Setările și profilurile de sandbox se păstrează. Dacă le păstrați pe amândouă, instalarea proprie se numește „Isolarium (doar pentru mine)” în meniul Start.

## Actualizarea la o versiune nouă {#updating-to-a-new-version}

Descărcați programul de instalare al versiunii noi și porniți-l. Acesta recunoaște instalarea existentă, inclusiv tipul de instalare, și înlocuiește fișierele programului în același folder. **Setările și profilurile de sandbox se păstrează.**

Programul de instalare extrage mai întâi complet versiunea nouă și abia apoi înlocuiește fișierele. Dacă ceva nu reușește, versiunea anterioară este din nou disponibilă, neschimbată.

Închideți Isolarium înainte. Dacă Isolarium încă rulează – chiar și într-un alt cont de utilizator conectat –, programul de instalare nu modifică nimic și vă spune de ce.

## Versiunea portabilă (ZIP) {#portable-version-zip}

1. Descărcați `Isolarium-<Version>-win-x64.zip` și verificați suma de control ca mai sus.
2. Faceți clic dreapta pe fișierul ZIP și alegeți **Extragere totală…**. Alegeți un folder, de exemplu `C:\Tools\Isolarium`.
3. Porniți `Isolarium.exe` din folderul dezarhivat. Nu porniți programul direct din fișierul ZIP.

Programul de instalare și versiunea ZIP folosesc același folder de date. Prin urmare, puteți trece oricând de la o versiune la cealaltă fără a pierde setările.

## Avertismentul „Windows a protejat PC-ul” {#warning-windows-protected-your-pc}

Isolarium și programul de instalare nu sunt semnate digital. De aceea, la prima pornire, Windows poate afișa mesajul albastru **Windows a protejat PC-ul** (SmartScreen). Faceți clic atunci pe **Mai multe informații** și apoi pe **Rulați oricum** – dar numai dacă suma de control a fișierului coincide cu cea de pe pagina de versiuni.

## Instalare silențioasă (pentru administratori) {#silent-installation-for-administrators}

Pentru distribuirea software-ului și pentru scripturi, programul de instalare instalează și fără nicio fereastră. Rezultatul este indicat prin codul de ieșire.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language ro] [--log C:\Cale\setup.log]
```

| Opțiune | Efect |
|---|---|
| `--silent` | Instalează sau actualizează fără fereastră. Fără alte opțiuni: doar pentru contul care rulează comanda. |
| `--all-users` | Pentru toți utilizatorii, în `C:\Program Files\Isolarium`. Pentru aceasta, comanda trebuie să ruleze deja cu drepturi de administrator (de exemplu, ca SYSTEM în distribuirea software-ului); fără fereastră nu există nicio solicitare a Controlului cont utilizator. |
| `--no-start-menu-shortcut` | Nicio comandă rapidă în meniul Start. |
| `--no-desktop-shortcut` | Nicio comandă rapidă pe desktop. |
| `--language <cod>` | Limba jurnalului și a comenzilor rapide, de exemplu `de` sau `en`. Dacă contul care rulează comanda nu are încă setări, Isolarium pornește acolo tot în această limbă. Fără opțiune se aplică limba din Windows. |
| `--log <fișier>` | Scrie rezultatul și mesajul în acest fișier. |

Dezinstalarea se poate face la fel de silențios, cu programul de dezinstalare din folderul programului:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Cale\dezinstalare.log]
```

Fără `--all-users`, comanda elimină instalarea „doar pentru mine” a contului care o rulează. Dezinstalarea silențioasă nu șterge niciodată datele utilizatorilor.

**Coduri de ieșire:**

| Cod | Semnificație |
|---|---|
| `0` | Reușit. |
| `10` | Isolarium încă rulează (în contul care rulează comanda). Nu s-a modificat nimic. |
| `11` | Isolarium încă rulează într-un alt cont de utilizator conectat. Nu s-a modificat nimic. |
| `12` | Nu s-a găsit nicio instalare (dezinstalare). |
| `13` | Pachet de instalare lipsă sau deteriorat – de exemplu, s-a pornit programul de dezinstalare în locul programului de instalare. |
| `14` | Nu există acces de scriere la folderul de instalare. |
| `15` | Folderul de instalare nu poate fi folosit (de exemplu, un folder străin care nu este gol). |
| `16` | Fișierul de instalare a fost modificat în timpul solicitării Controlului cont utilizator; din motive de securitate, nu s-a instalat nimic (doar cu fereastră). |
| `87` | Opțiuni necunoscute sau nepermise. |
| `740` | „Pentru toți utilizatorii” fără drepturi de administrator. |
| `1223` | Solicitarea Controlului cont utilizator a fost refuzată (doar cu fereastră). |
| `1603` | Altă eroare; detalii în jurnal (`--log`). |
| `1618` | Rulează deja un alt program de instalare Isolarium. |

> **Securitate:** Porniți instalarea silențioasă pentru toți utilizatorii doar dintr-un folder pe care îl pot modifica exclusiv administratorii – nu din folderul Descărcări al unui utilizator. Altfel, o DLL străină plasată acolo ar putea fi încărcată cu drepturi de administrator. Instrumentele de distribuire a software-ului care rulează ca SYSTEM îndeplinesc de obicei deja această condiție.
