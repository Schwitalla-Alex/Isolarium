# Windows Sandbox {#windows-sandbox}

Windows Sandbox este un Windows nou și gol într-o fereastră. Tot ce faceți în el dispare la oprire – programe, fișiere, setări. Astfel, este potrivit pentru a deschide un fișier dintr-o sursă necunoscută sau pentru a încerca un program fără a modifica propriul Windows.

În Isolarium creați pentru aceasta **profiluri de sandbox**. Un profil stabilește ce foldere ale computerului dvs. poate vedea sandboxul, dacă are acces la internet și câtă memorie primește. Profilurile se salvează ca fișier `.wsb` și pot fi pornite și printr-un dublu clic în Explorer.

![Un profil de sandbox selectat în prezentarea generală, cu detaliile sale.](../images/en/06-sandbox-details.png)

1. **Pornire** (Start) – verifică profilul și pornește sandboxul.
2. **Editare** (Edit) – deschide profilul pentru modificare (la fel ca un dublu clic pe profil).

Detaliile din dreapta arată folderele partajate, accesul la internet, memoria, dispozitivele activate, o eventuală comandă de conectare și locația fișierului de profil.

## Crearea și editarea unui profil {#creating-and-editing-a-profile}

Alegeți **Nou** › **Sandbox** › **Profil nou …** sau selectați un profil existent și faceți clic pe **Editare**.

![Un profil de sandbox cu două foldere partajate.](../images/en/07-sandbox-profil.png){width=13cm}

**Nume profil** – cu acest nume apare profilul în prezentarea generală.

**Foldere partajate** – foldere ale computerului dvs. care apar în sandbox pe desktop:

1. **Adăugare folder …** (Add folder …) partajează un folder.
2. **Adăugare unitate …** (Add drive …) partajează o unitate întreagă, inclusiv o unitate USB sau o unitate de rețea. Unitățile de rețea sunt incluse prin calea lor de server.
3. **Acces la scriere** (Write access) – folderele partajate noi sunt întotdeauna **doar în citire**: programele din sandbox pot deschide fișierele, dar nu le pot modifica sau șterge. Bifați opțiunea doar acolo unde sandboxul trebuie într-adevăr să scrie, de exemplu pentru un folder de depunere. Isolarium vă atenționează pentru fiecare folder partajat cu acces la scriere.

Cu pictograma coș de gunoi eliminați un folder partajat. Fișierele de pe computerul dvs. rămân neschimbate.

**Setări** – **Acces la internet** (sandboxul are acces la internet și la rețea; pentru folderele partajate nu este necesar) și **Memorie (MB)**.

**Avansat** – afișează setări suplimentare:

![Setările avansate ale unui profil de sandbox.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Setare | Semnificație | Implicit |
|---|---|---|
| **Clipboard** | copiere și lipire între computerul dvs. și sandbox | activat |
| **Imprimantă** | imprimantele computerului dvs. în sandbox | dezactivat |
| **Microfon**, **Cameră** | programele din sandbox au voie să le utilizeze | dezactivat |
| **Placă grafică (vGPU)** | mai rapid, dar mai puțin izolat | dezactivat |
| **Comandă după conectare** | un program care rulează automat după pornire. Fișierul trebuie să se afle într-un folder partajat și să fie indicat cu calea sa *din sandbox*. Dacă rămâne gol, primul folder partajat se deschide în Explorer. | gol |

În partea de jos a casetei de dialog se află **Rezultatul verificării** (numărul 2 din imagine: **Verificare din nou** (Check again)). Cu **Salvare** salvați profilul, cu **Salvare și pornire** porniți imediat sandboxul.

## Verificarea înainte de pornire {#the-check-before-starting}

Isolarium verifică un profil la fiecare modificare, la conectarea sau eliminarea unei unități și la fiecare zece secunde – fără ca fereastra să se blocheze.

- O **Eroare** blochează pornirea, de exemplu un folder partajat care nu mai există, o unitate de rețea deconectată, un server inaccesibil, mai multă memorie decât are computerul sau o setare blocată de o politică de grup. Fiecare mesaj spune cum remediați eroarea.
- Un **Avertisment** permite pornirea după o confirmare, de exemplu la acces la scriere pentru un folder partajat, o unitate de rețea sau o unitate USB.

## În timp ce sandboxul rulează {#while-the-sandbox-is-running}

Poate rula întotdeauna doar **un singur** sandbox la un moment dat. Bara de stare a Isolarium afișează sandboxul care rulează și oferă **Oprire** și **Deschidere fereastră**.

> **Notă:** Închiderea ferestrei sandboxului nu oprește sandboxul – acesta continuă să ruleze în fundal și ocupă memorie. Pentru a-l opri, alegeți **Oprire** în bara de stare sau **Oprire** în bara de acțiuni. Toate programele și modificările din sandbox se pierd; folderele partajate de pe computerul dvs. se păstrează.

## Adăugarea unui profil existent {#adding-an-existing-profile}

Dacă aveți deja un fișier `.wsb` (de exemplu din echipa dvs.), îl preluați cu **Nou** › **Sandbox** › **Adăugare profil existent (.wsb) …**.

![Un fișier .wsb existent este verificat înainte de preluare.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium verifică mai întâi fișierul: formatul, intrările necunoscute, folderele partajate și comanda de conectare. Fiți atenți în special la folderele partajate cu acces la scriere și la o comandă de conectare – ambele ar trebui să provină dintr-o sursă de încredere. Cu **Adăugare**, fișierul este copiat nemodificat în folderul de profiluri al Isolarium; originalul rămâne cum este.

> **Sfat:** Fără versiunea nouă a Windows Sandbox (comanda `wsb.exe`), Isolarium pornește profilurile printr-un fișier `.wsb`. Sandboxul poate fi oprit atunci doar din propria fereastră. Un Windows 11 actual include versiunea nouă.
