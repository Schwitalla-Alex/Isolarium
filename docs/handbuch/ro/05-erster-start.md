# Prima pornire și drepturi {#first-start-and-permissions}

Porniți Isolarium din meniul Start sau cu comanda rapidă de pe desktop.

În Windows, Hyper-V poate fi controlat doar de două grupuri de utilizatori:

- de **administratori** – atunci Isolarium trebuie să ruleze „ca administrator”, iar Controlul cont utilizator solicită confirmarea la fiecare pornire, sau
- de membrii grupului **„Administratori Hyper-V”** – atunci Isolarium pornește complet normal, fără solicitare de confirmare.

Grupul este calea recomandată. Cel mai simplu este să vă adăugați contul în programul de instalare (bifă la verificarea sistemului, consultați capitolul [Instalare](#installation)) și apoi să vă deconectați o dată de la Windows și să vă conectați din nou.

## Nota „Nicio permisiune pentru Hyper-V” {#the-no-permission-for-hyper-v-message}

Dacă la pornire lipsesc drepturile, Isolarium afișează această notă:

![Fără drepturi pentru Hyper-V, Isolarium explică la pornire ce trebuie făcut.](../images/en/17-rechte-fenster.png){width=12cm}

Aveți trei posibilități:

- **Repornire ca administrator** – Isolarium pornește din nou cu drepturi de administrator; Windows vă cere acordul.
- **Continuare oricum** – Isolarium se deschide fără acces la Hyper-V. Profilurile de sandbox și imaginile de sistem le puteți folosi totuși; mașinile virtuale nu sunt afișate.
- **Ieșire** – Isolarium se închide.

> **Recomandare:** Dacă Isolarium este instalat doar pentru contul dvs. de utilizator (programul de instalare „Doar pentru mine” sau ZIP într-un folder propriu), nota recomandă grupul în locul drepturilor de administrator. Motivul: folderul programului ar putea fi modificat și de alte programe fără drepturi de administrator – pornită cu drepturi de administrator, o astfel de modificare ar rula cu drepturi depline. În acest caz, rulați din nou programul de instalare și bifați acolo opțiunea pentru grup. Sau instalați Isolarium cu programul de instalare **Pentru toți utilizatorii**: atunci doar administratorii pot modifica fișierele programului (vedeți capitolul [Instalare](#installation)).

> **Sfat:** Dacă contul dvs. tocmai a fost adăugat în grup și nota apare totuși, deconectați-vă o dată de la Windows și conectați-vă din nou. Abia atunci apartenența are efect.

Pe computerele de firmă, de regulă departamentul IT decide cine devine membru al grupului.
