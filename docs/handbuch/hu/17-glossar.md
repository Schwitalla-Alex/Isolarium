# Szószedet {#glossary}

**.wsb-fájl**
: A Windows-homokozó konfigurációs fájlja. Dupla kattintással ezekkel a beállításokkal indul el a homokozó.

**Átvétel (VirtualBox vagy VMware programból)**
: Egy virtuális gép áthozása a VirtualBox vagy a VMware programból a Hyper-V szolgáltatásba: az Isolarium a qemu-img segítségével VHDX formátumba konvertálja a merevlemezeit, és a beolvasott értékekkel új virtuális gépet hoz létre. A forrást csak olvassa.

**Biztonságos rendszerindítás (Secure Boot)**
: Védelem, amely a virtuális gép indításakor csak aláírt rendszerindító programokat enged.

**Default Switch**
: Virtuális kapcsoló, amelyet a Windows a Hyper-V szolgáltatással automatikusan létrehoz. Ezen keresztül jutnak ki a virtuális gépek az internetre a számítógép kapcsolatán át.

**Disk2vhd**
: A Microsoft (Sysinternals) ingyenes programja, amely egy futó Windows rendszert VHDX-fájlba másol.

**Ellenőrzőpont**
: Egy virtuális gép rögzített állapota, amelyhez később visszatérhet – mint egy mentési ponthoz. Nem helyettesíti az adatmentést.

**Export (Hyper-V-export)**
: Egy virtuális gép mentése merevlemezeivel és ellenőrzőpontjaival együtt egy mappába, amelyet a Hyper-V kezelőjében az „Exportálás” paranccsal hoztak létre.

**Felhasználói fiókok felügyelete (UAC)**
: A Windows megerősítéskérése, mielőtt egy program rendszergazdai jogokkal elindul.

**Generáció**
: Egy Hyper-V virtuális gép típusa. A 2. generáció (UEFI) minden mai rendszerhez, az 1. generáció (BIOS) csak nagyon régiekhez. Létrehozás után már nem módosítható.

**Homokozó (Windows-homokozó)**
: Friss, elszigetelt Windows, amely a leállításkor nyomtalanul eltűnik.

**Hyper-V**
: A Windows 11 Pro, Enterprise és Education kiadásba beépített technológia virtuális gépekhez.

**Hyper-V-rendszergazdák**
: A Windows egyik felhasználói csoportja. Tagjai rendszergazdai jogok nélkül is vezérelhetik a Hyper-V szolgáltatást.

**ISO-fájl**
: Egy telepítő DVD lemezképe, például a Windows vagy a Linux rendszeré. Egy virtuális gép telepítési adathordozójaként szolgál.

**Kapcsoló (virtuális kapcsoló)**
: Virtuális hálózati elosztó a Hyper-V szolgáltatásban, amelyen keresztül a virtuális gépek a hálózatra jutnak.

**Lemezkép (rendszerkép)**
: A futó Windows másolata virtuális merevlemezként (VHDX), amely a Disk2vhd programmal készül. Ebből virtuális gép hozható létre.

**Megosztott mappa**
: A számítógép egy mappája vagy meghajtója, amelyet a homokozó láthat. Alapértelmezés szerint csak olvasható.

**Profil (homokozóprofil)**
: Egy homokozó mentett beállításai `.wsb` kiterjesztésű fájlként.

**qemu-img**
: A szabad QEMU program eszköze, amely a VirtualBox és a VMware merevlemezeit konvertálja.

**SmartScreen**
: A Windows védelmi funkciója, amely ismeretlen, aláíratlan programokra figyelmeztet.

**TPM (virtuális TPM)**
: Biztonsági összetevő, amelyet a Windows 11 megkövetel. A Hyper-V virtuálisan biztosítja a virtuális gép számára.

**Vendég operációs rendszer**
: A virtuális gépen futó operációs rendszer – szemben az Ön saját Windows rendszerével, a *gazdagéppel*.

**VHDX**
: A Hyper-V virtuális merevlemezeinek fájlformátuma. Egy *dinamikusan bővülő* VHDX csak annyi helyet foglal, amennyi a tartalma.

**VM (virtuális gép)**
: Teljes értékű számítógép, amely programként fut az Ön számítógépén.

**winget**
: A Windows csomagkezelője, amellyel az Isolarium kérésre telepíti a Disk2vhd vagy a qemu-img programot.
