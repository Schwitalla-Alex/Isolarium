# Ce este Isolarium? {#what-is-isolarium}

Isolarium este un program gratuit pentru Windows 11, cu care puteți utiliza comod două funcții integrate în Windows:

- **Hyper-V** – permite rularea unor *mașini virtuale* complete (pe scurt VM) pe computerul dvs., adică un al doilea (al treilea, al patrulea …) computer într-o fereastră. O mașină virtuală este potrivită pentru a încerca un alt sistem de operare, pentru a testa programe sau pentru un mediu de lucru izolat care se păstrează.
- **Windows Sandbox** – un mediu Windows nou și gol, care dispare fără urmă după închidere. Ideal pentru a deschide fără risc un fișier sau un program necunoscut.

Ambele funcții fac parte din Windows, dar fără instrumente suplimentare pot fi utilizate doar prin gestionarea Hyper-V, destul de greu de urmărit, sau prin comenzi PowerShell. Isolarium reunește totul într-o **singură fereastră** și explică la fiecare pas ce se întâmplă. **Nu aveți nevoie de cunoștințe de PowerShell**.

Ce poate face Isolarium:

- să creeze, să pornească, să închidă, să conecteze și să șteargă mașini virtuale,
- să creeze, să aplice și să șteargă *puncte de control* (puncte de restaurare) ale unei mașini virtuale,
- să creeze profiluri pentru Windows Sandbox – cu foldere partajate, acces la internet și alte setări,
- să preia mașini virtuale din **VirtualBox** sau **VMware** și să importe **exporturi Hyper-V** existente,
- să creeze o **imagine de sistem** a sistemului Windows în execuție, care poate rula ulterior ca mașină virtuală.

> **Notă:** Isolarium nu modifică nimic la mașinile virtuale, hard diskurile sau setările dvs. fără confirmarea dvs. explicită. Înainte de fiecare pas care șterge sau suprascrie ceva, programul vă întreabă.

## Despre acest manual {#about-this-manual}

Manualul descrie Isolarium în versiunea indicată pe pagina de titlu. Imaginile prezintă interfața în limba engleză, cu tema luminoasă (nu există încă imagini în limba română); numerele roșii din imagini ajută la asocierea elementelor cu descrierile din text. Numele care încep cu **TEST-** sunt exemple; intrările dvs. au alte nume. În imagini, datele personale sunt înlocuite cu substituenți: „User” pentru numele de utilizator și „PC01” pentru numele computerului.

Convenții din acest manual:

- Cu **aldine** sunt scrise butoanele, elementele de meniu și câmpurile, așa cum se numesc în Isolarium, de exemplu **Nou** › **Sandbox**.
- Caracterul › separă pașii unui meniu.
- `Fontul monospațiat` marchează numele de fișiere și foldere, precum și textul introdus.
- Casetele cu **Notă** sau **Sfat** conțin completări importante.

Termeni precum *VHDX*, *punct de control* sau *comutator* sunt explicați în [Glosar](#glossary), la sfârșit.
