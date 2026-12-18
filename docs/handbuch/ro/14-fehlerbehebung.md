# Depanare {#troubleshooting}

## Citirea mesajelor de eroare {#reading-error-messages}

Dacă ceva nu merge bine, Isolarium afișează un mesaj care explică în cuvinte ușor de înțeles cauza și spune ce puteți face. Cu **Afișare detalii** vedeți în plus textul tehnic și intrările corespunzătoare din jurnalul de evenimente Hyper-V. **Copiere** pune totul în clipboard – practic dacă căutați ajutor sau raportați o eroare.

Erorile neașteptate sunt scrise de Isolarium și într-un fișier jurnal din folderul `%LOCALAPPDATA%\Isolarium\Logs`.

## Probleme frecvente și soluții {#common-problems-and-solutions}

| Problemă | Cauză și soluție |
|---|---|
| La pornire apare „Nicio permisiune pentru Hyper-V”. | Contul dvs. nu este nici administrator, nici membru al grupului „Administratori Hyper-V” – sau apartenența nu are încă efect. Deconectați-vă o dată de la Windows și conectați-vă din nou. Consultați capitolul [Prima pornire și drepturi](#first-start-and-permissions). |
| În prezentarea generală nu apar mașini virtuale. | Hyper-V nu este activat sau Isolarium rulează fără drepturile necesare („Continuare oricum”). Verificați bara de stare din stânga jos și capitolul [Cerințe de sistem](#system-requirements). |
| O mașină virtuală nu pornește: „memorie insuficientă”. | Reduceți memoria mașinii virtuale, opriți alte mașini virtuale sau sandboxul ori închideți programele care consumă multă memorie. |
| O mașină virtuală pornește, dar afișează doar „No operating system was loaded” sau nu încarcă sistemul. | Nu este introdus niciun mediu de instalare sau boot-ul securizat nu se potrivește cu sistemul de operare invitat. Pentru Linux, alegeți șablonul „Microsoft UEFI Certificate Authority” sau dezactivați boot-ul securizat. |
| Windows 11 nu se poate instala în mașina virtuală („Acest PC nu îndeplinește în prezent cerințele de sistem Windows 11”). | Mașina virtuală are nevoie de generația 2, boot securizat, un TPM virtual și cel puțin 4 GB de memorie. Cel mai simplu este să o creați cu **Valori implicite Windows 11**. |
| Mașina virtuală nu are internet. | Nu îi este atribuit niciun comutator. Alegeți „Default Switch” în Managerul Hyper-V sau, la creare, la **Rețea**. |
| Sandboxul nu pornește, profilul afișează o eroare. | Citiți rezultatul verificării din profil: de obicei lipsește un folder partajat, o unitate de rețea este deconectată sau memoria este setată prea mare. Remediați eroarea și faceți clic pe **Verificare din nou**. |
| „Rulează deja un sandbox … – opriți-l mai întâi.” | Windows permite un singur sandbox la un moment dat. Opriți-l pe cel care rulează cu **Oprire** din bara de stare. |
| Fereastra sandboxului este închisă, dar computerul rămâne lent. | Sandboxul continuă să ruleze în fundal. Opriți-l cu **Oprire** din bara de stare. |
| Imagine de sistem: „Disk2vhd disponibil – Eroare”. | Disk2vhd nu este instalat. Faceți clic pe **Instalare Disk2vhd (winget)** și apoi pe **Verificare din nou**. |
| Preluare: un `.vdi` sau `.vmdk` nu poate fi convertit. | Lipsește instrumentul qemu-img. Isolarium oferă instalarea; apoi **Verificare din nou**. |
| La pornire, Windows afișează „Windows a protejat PC-ul”. | Isolarium nu este semnat digital. Consultați capitolul [Instalare](#installation), secțiunea despre avertismentul SmartScreen. |

## Raportarea unei erori {#reporting-a-problem}

Dacă nimic din toate acestea nu ajută, raportați eroarea prin *Issues* ale proiectului pe GitHub (consultați capitolul [Licență, confidențialitate și contact](#license-privacy-and-contact)). Sunt utile:

- versiunea din **Ajutor** › **Despre Isolarium**,
- ce ați făcut și ce s-a întâmplat în schimb,
- textul mesajului de eroare (butonul **Copiere**).

> **Notă:** Mesajele de eroare și jurnalele pot conține nume de utilizatori, de computere sau de foldere. Verificați textul înainte de publicare și înlocuiți datele personale. Pentru capturi de ecran puteți porni Isolarium cu `--screenshot`; atunci acesta înlocuiește singur aceste date cu substituenți.
