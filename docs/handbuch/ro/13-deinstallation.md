# Dezinstalarea și folderul de date {#uninstalling-and-the-data-folder}

## Dezinstalarea Isolarium {#uninstalling-isolarium}

Dacă ați instalat Isolarium cu programul de instalare, îl eliminați ca pe orice alt program:

1. Deschideți **Setări** › **Aplicații** › **Aplicații instalate**.
2. La **Isolarium**, faceți clic pe cele trei puncte și alegeți **Dezinstalare**.

![Dezinstalarea întreabă dacă trebuie șterse și datele Isolarium.](../images/en/18-deinstallation.png){width=13cm}

Datele dvs. din folderul de date se păstrează, cu excepția cazului în care bifați **Ștergeți și datele Isolarium** și confirmați a doua oară.

Dacă Isolarium este instalat **pentru toți utilizatorii**, Windows solicită drepturi de administrator la dezinstalare. Isolarium dispare atunci pentru toate conturile de utilizator. Cu opțiunea bifată se șterg doar datele dvs.; datele celorlalți utilizatori se păstrează. Dacă Isolarium încă rulează – chiar și într-un alt cont de utilizator conectat –, dezinstalarea nu modifică nimic și vă spune de ce.

> **Notă:** Nici atunci dezinstalarea nu șterge **niciodată** hard diskuri virtuale și fișiere ale mașinilor virtuale (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) și nu modifică nimic în Hyper-V. Mașinile virtuale, punctele de control, comutatoarele și imaginile de sistem rămân așa cum sunt. Și apartenența la grupul „Administratori Hyper-V” se păstrează.

Versiunea portabilă (ZIP) o eliminați ștergând folderul acesteia – și, dacă doriți, folderul de date.

## Folderul de date {#the-data-folder}

Isolarium salvează tot ce setați în folderul

`%LOCALAPPDATA%\Isolarium`

Îl deschideți introducând această linie în bara de adrese din Explorer. Acesta conține:

| Fișier sau folder | Conținut |
|---|---|
| `Sandbox\Profile` | profilurile dvs. de sandbox ca fișiere `.wsb` |
| `einstellungen.json` | limba aleasă |
| `systemabbilder.json` | lista imaginilor de sistem din prezentarea generală (imaginile propriu-zise se află acolo unde le-ați creat) |
| `systemabbild.json`, `uebernahme.json` | ultimele setări utilizate în casetele de dialog |
| `Logs` | jurnale pentru depanare |

Fișierele temporare se află în `%TEMP%\Isolarium`. Fișierele programului instalat se află separat, în `%LOCALAPPDATA%\Programs\Isolarium` (doar pentru mine) sau în `C:\Program Files\Isolarium` (pentru toți utilizatorii). Fiecare cont de utilizator are propriul folder de date.

> **Sfat:** Ștergeți folderul de date dacă doriți să readuceți Isolarium la starea inițială. Faceți înainte o copie de rezervă a folderului `Sandbox\Profile` dacă doriți să păstrați profilurile.
