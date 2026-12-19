# Întrebări frecvente {#frequently-asked-questions}

**Costă ceva Isolarium?**
Nu. Isolarium este software liber sub Apache License 2.0 și rămâne gratuit – fără reclame și fără abonament.

**Funcționează Isolarium pe Windows 11 Home?**
Nu. Windows 11 Home nu conține nici Hyper-V, nici Windows Sandbox. Isolarium poate fi instalat, dar acolo nu poate gestiona nimic.

**Am nevoie de drepturi de administrator?**
Pentru instalarea „Doar pentru mine”, nu; instalarea „Pentru toți utilizatorii” le solicită o dată. Pentru lucrul cu mașini virtuale aveți nevoie fie de drepturi de administrator, fie de apartenența la grupul „Administratori Hyper-V” (recomandat). Sandboxul funcționează fără niciuna dintre ele.

**Modifică Isolarium mașinile mele virtuale existente?**
Doar dacă îi cereți explicit, de exemplu cu **Pornire**, **Aplicare punct de control** sau **Ștergere**. Înainte de fiecare pas care șterge sau suprascrie ceva, Isolarium vă întreabă.

**Pot folosi în continuare Managerul Hyper-V?**
Da. Isolarium lucrează cu aceleași mașini virtuale ca Managerul Hyper-V. Modificările făcute într-unul dintre cele două programe sunt vizibile în celălalt după următoarea reîmprospătare.

**Care este diferența dintre o mașină virtuală și sandbox?**
O mașină virtuală este un computer permanent: ce instalați în ea se păstrează. Poate avea orice sistem de operare. Sandboxul este întotdeauna un Windows nou, care dispare fără urmă la oprire – ideal pentru acțiuni unice și riscante.

**Se păstrează fișierele mele din sandbox?**
Doar dacă le salvați într-un folder partajat **cu acces la scriere**. Tot restul dispare la oprirea sandboxului.

**Pot porni două sandboxuri în același timp?**
Nu, Windows permite un singur sandbox la un moment dat.

**Unde salvează Isolarium setările mele?**
În folderul `%LOCALAPPDATA%\Isolarium`. Consultați capitolul [Dezinstalarea și folderul de date](#uninstalling-and-the-data-folder).

**Pot lua Isolarium cu mine pe un stick USB?**
Versiunea portabilă (ZIP) rulează fără instalare. Setările se află însă întotdeauna în profilul de utilizator al computerului respectiv.

**Trimite Isolarium date pe internet?**
Nu. Isolarium nu conține telemetrie. Accesează internetul doar dacă declanșați dvs. ceva – de exemplu **Raportare eroare de traducere** (deschide browserul) sau instalarea Disk2vhd ori qemu-img cu winget.

**Există Isolarium și în limba română?**
Da – Isolarium este disponibil în 25 de limbi, printre care româna (tradusă automat) și engleza (verificată manual). Puteți schimba limba în dreapta jos, în bara de stare (consultați capitolul [Limbi](#languages)).
