# Gyakori kérdések {#frequently-asked-questions}

**Kerül valamibe az Isolarium?**
Nem. Az Isolarium szabad szoftver az Apache License 2.0 licenc alatt, és ingyenes marad – reklám és előfizetés nélkül.

**Működik az Isolarium a Windows 11 Home rendszeren?**
Nem. A Windows 11 Home sem a Hyper-V szolgáltatást, sem a Windows-homokozót nem tartalmazza. Az Isolarium ugyan telepíthető, de ott semmit sem tud kezelni.

**Szükségem van rendszergazdai jogokra?**
A „Csak nekem” telepítéshez nem; a „Minden felhasználónak” telepítés egyszer rákérdez. A virtuális gépekkel végzett munkához vagy rendszergazdai jogokra, vagy a „Hyper-V-rendszergazdák” csoportbeli tagságra van szüksége (ajánlott). A homokozó egyik nélkül is működik.

**Módosítja az Isolarium a meglévő virtuális gépeimet?**
Csak akkor, ha kifejezetten utasítja rá, például az **Indítás**, az **Ellenőrzőpont alkalmazása** vagy a **Törlés** paranccsal. Minden olyan lépés előtt, amely töröl vagy felülír valamit, az Isolarium rákérdez.

**Használhatom továbbra is a Hyper-V kezelőjét?**
Igen. Az Isolarium ugyanazokkal a virtuális gépekkel dolgozik, mint a Hyper-V kezelője. Az egyik programban végzett módosítások a következő frissítés után a másikban is láthatók.

**Mi a különbség a virtuális gép és a homokozó között?**
A virtuális gép tartós számítógép: amit telepít rá, megmarad. Bármilyen operációs rendszer futhat rajta. A homokozó mindig egy friss Windows, amely a leállításkor nyomtalanul eltűnik – ideális egyszeri, kockázatos feladatokhoz.

**Megmaradnak a homokozóban lévő fájljaim?**
Csak akkor, ha egy **írási hozzáféréssel** rendelkező megosztott mappába menti őket. Minden más eltűnik a homokozó leállításakor.

**Elindíthatok egyszerre két homokozót?**
Nem, a Windows egyszerre csak egy homokozót enged.

**Hol tárolja az Isolarium a beállításaimat?**
A `%LOCALAPPDATA%\Isolarium` mappában. Lásd a következő fejezetet: [Eltávolítás és adatmappa](#uninstalling-and-the-data-folder).

**Magammal vihetem az Isolarium programot egy USB-meghajtón?**
A hordozható változat (ZIP) telepítés nélkül fut. A beállítások azonban mindig az adott számítógép felhasználói profiljában vannak.

**Küld az Isolarium adatokat az internetre?**
Nem. Az Isolarium nem tartalmaz telemetriát. Csak akkor fér hozzá az internethez, ha Ön maga kezdeményez valamit – például a **Fordítási hiba bejelentése** funkcióval (megnyitja a böngészőt), vagy a Disk2vhd, illetve a qemu-img telepítésével a winget segítségével.

**Létezik az Isolarium magyarul is?**
Igen – az Isolarium 25 nyelven érhető el, köztük magyarul (gépi fordítás) és angolul (kézzel ellenőrzött). A nyelvet jobbra lent, az állapotsoron válthatja át (lásd a következő fejezetet: [Nyelvek](#languages)).
