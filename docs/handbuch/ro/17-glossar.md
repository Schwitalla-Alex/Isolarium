# Glosar {#glossary}

**Administratori Hyper-V**
: Un grup de utilizatori din Windows. Membrii săi pot controla Hyper-V fără a fi administratori.

**Boot securizat (Secure Boot)**
: O protecție care, la pornirea mașinii virtuale, permite doar programe de pornire semnate.

**Comutator (comutator virtual)**
: Un distribuitor de rețea virtual în Hyper-V, prin care mașinile virtuale ajung în rețea.

**Control cont utilizator (UAC)**
: Solicitarea de confirmare a sistemului Windows înainte ca un program să pornească cu drepturi de administrator.

**Default Switch**
: Un comutator virtual pe care Windows îl creează automat odată cu Hyper-V. Prin el, mașinile virtuale ajung pe internet prin conexiunea computerului dvs.

**Disk2vhd**
: Program gratuit de la Microsoft (Sysinternals), care copiază un Windows în execuție într-un fișier VHDX.

**Export (export Hyper-V)**
: O copie de rezervă a unei mașini virtuale, cu hard diskurile și punctele de control, într-un folder, creată cu „Export” în Managerul Hyper-V.

**Fișier .wsb**
: Fișier de configurare al Windows Sandbox. Un dublu clic pornește sandboxul cu aceste setări.

**Fișier ISO**
: Imaginea unui DVD de instalare, de exemplu de Windows sau Linux. Servește ca mediu de instalare pentru o mașină virtuală.

**Folder partajat**
: Un folder sau o unitate a computerului dvs. pe care sandboxul are voie să le vadă. Implicit doar în citire.

**Generație**
: Tipul constructiv al unei mașini virtuale Hyper-V. Generația 2 (UEFI) pentru toate sistemele actuale, generația 1 (BIOS) doar pentru cele foarte vechi. Nu mai poate fi modificată după creare.

**Hyper-V**
: Tehnologia pentru mașini virtuale integrată în Windows 11 Pro, Enterprise și Education.

**Imagine (imagine de sistem)**
: O copie a sistemului Windows în execuție, sub formă de hard disk virtual (VHDX), creată cu Disk2vhd. Din ea se poate crea o mașină virtuală.

**Preluare (din VirtualBox sau VMware)**
: Aducerea unei mașini virtuale din VirtualBox sau VMware în Hyper-V: Isolarium convertește hard diskurile sale cu qemu-img în VHDX și creează o mașină virtuală nouă cu valorile citite. Sursa este doar citită.

**Profil (profil de sandbox)**
: Setările salvate ale unui sandbox, ca fișier `.wsb`.

**Punct de control**
: O stare reținută a unei mașini virtuale, la care puteți reveni mai târziu – ca un punct de restaurare. Nu înlocuiește o copie de rezervă a datelor.

**qemu-img**
: Instrument din programul gratuit QEMU, care convertește hard diskurile din VirtualBox și VMware.

**Sandbox (Windows Sandbox)**
: Un Windows nou și izolat, care dispare fără urmă la oprire.

**Sistem de operare invitat**
: Sistemul de operare care rulează într-o mașină virtuală – spre deosebire de propriul dvs. Windows, *gazda*.

**SmartScreen**
: Funcție de protecție a sistemului Windows, care avertizează în legătură cu programe necunoscute, nesemnate.

**TPM (TPM virtual)**
: O componentă de securitate pe care Windows 11 o necesită. Hyper-V o pune la dispoziția mașinii virtuale în mod virtual.

**VHDX**
: Format de fișier pentru hard diskuri virtuale în Hyper-V. Un VHDX *cu extindere dinamică* ocupă doar atât spațiu cât conținutul său.

**VM (mașină virtuală)**
: Un computer complet, care rulează ca program pe computerul dvs.

**winget**
: Managerul de pachete din Windows, cu care Isolarium instalează la cerere Disk2vhd sau qemu-img.
