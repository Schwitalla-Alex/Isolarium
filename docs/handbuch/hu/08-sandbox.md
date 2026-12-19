# Windows-homokozó {#windows-sandbox}

A Windows-homokozó egy friss, üres Windows egy ablakban. Minden, amit benne végez, a leállításkor eltűnik – programok, fájlok, beállítások. Ezért alkalmas arra, hogy ismeretlen forrásból származó fájlt nyisson meg, vagy kipróbáljon egy programot anélkül, hogy a saját Windows rendszerét módosítaná.

Az Isolarium programban ehhez **homokozóprofilokat** hoz létre. Egy profil meghatározza, hogy a számítógép mely mappáit láthatja a homokozó, kijuthat-e az internetre, és mennyi memóriát kap. A profilok `.wsb` kiterjesztésű fájlként mentődnek, és a Fájlkezelőben dupla kattintással is elindíthatók.

![Egy kijelölt homokozóprofil az áttekintésben a részleteivel.](../images/en/06-sandbox-details.png)

1. **Indítás** (Start) – ellenőrzi a profilt, és elindítja a homokozót.
2. **Szerkesztés** (Edit) – megnyitja a profilt módosításra (ugyanezt teszi a profilra való dupla kattintás).

A jobb oldali részletek a megosztott mappákat, az internet-hozzáférést, a memóriát, a bekapcsolt eszközöket, az esetleges bejelentkezési parancsot és a profilfájl helyét mutatják.

## Profil létrehozása és szerkesztése {#creating-and-editing-a-profile}

Válassza az **Új** › **Homokozó** › **Új profil …** lehetőséget, vagy jelöljön ki egy meglévő profilt, és kattintson a **Szerkesztés** gombra.

![Egy homokozóprofil két megosztott mappával.](../images/en/07-sandbox-profil.png){width=13cm}

**Profilnév** – ezen a néven jelenik meg a profil az áttekintésben.

**Megosztott mappák** – a számítógép mappái, amelyek a homokozóban az asztalon jelennek meg:

1. **Mappa hozzáadása …** (Add folder …) – megoszt egy mappát.
2. **Meghajtó hozzáadása …** (Add drive …) – egy teljes meghajtót oszt meg, USB-meghajtót vagy hálózati meghajtót is. A hálózati meghajtók a kiszolgálói elérési útjukon keresztül csatlakoznak.
3. **Írási hozzáférés** (Write access) – az új megosztott mappák mindig **csak olvasható** hozzáférésűek: a homokozóban futó programok megnyithatják a fájlokat, de nem módosíthatják és nem törölhetik őket. Csak ott jelölje be a jelölőnégyzetet, ahol a homokozónak valóban írnia kell, például egy lerakómappánál. Az Isolarium minden írási hozzáféréssel rendelkező megosztott mappára figyelmeztet.

A lomtár ikonnal eltávolíthat egy megosztott mappát. A számítógépén lévő fájlok ekkor változatlanok maradnak.

**Beállítások** – **Internet-hozzáférés** (a homokozó kijuthat az internetre és a hálózatra; a megosztott mappákhoz erre nincs szükség) és **Memória (MB)**.

**Speciális** – további beállításokat bont ki:

![Egy homokozóprofil speciális beállításai.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Beállítás | Jelentés | Alapértelmezés |
|---|---|---|
| **Vágólap** | másolás és beillesztés a számítógép és a homokozó között | be |
| **Nyomtató** | a számítógép nyomtatói a homokozóban | ki |
| **Mikrofon**, **Kamera** | a homokozóban futó programok használhatják őket | ki |
| **Grafikus kártya (vGPU)** | gyorsabb, de kevésbé elszigetelt | ki |
| **Parancs bejelentkezés után** | egy program, amely az indítás után automatikusan elindul. A fájlnak egy megosztott mappában kell lennie, és *a homokozón belüli* elérési útjával kell megadni. Ha üresen hagyja, az első megosztott mappa nyílik meg a Fájlkezelőben. | üres |

A párbeszédpanel alján látható az **Ellenőrzés eredménye** (a képen a 2-es szám: **Újraellenőrzés** (Check again)). A **Mentés** gombbal menti a profilt, a **Mentés és indítás** gombbal azonnal elindítja a homokozót.

## Ellenőrzés indítás előtt {#the-check-before-starting}

Az Isolarium minden módosításkor, egy meghajtó csatlakoztatásakor vagy eltávolításakor, valamint tízmásodpercenként ellenőrzi a profilt – anélkül, hogy az ablak eközben megakadna.

- A **Hiba** típusú üzenetek megakadályozzák az indítást, például egy már nem létező megosztott mappa, egy leválasztott hálózati meghajtó, egy nem elérhető kiszolgáló, a beépítettnél több memória vagy egy csoportházirend által tiltott beállítás esetén. Minden üzenet megmondja, hogyan javíthatja ki a hibát.
- A **Figyelmeztetés** típusú üzenetek megerősítés után engedélyezik az indítást, például írási hozzáférés esetén egy megosztott mappához, hálózati meghajtóhoz vagy USB-meghajtóhoz.

## Amíg a homokozó fut {#while-the-sandbox-is-running}

Egyszerre mindig csak **egy** homokozó futhat. Az Isolarium állapotsora megjeleníti a futó homokozót, és felkínálja a **Leállítás** és az **Ablak megnyitása** lehetőséget.

> **Megjegyzés:** A homokozó ablakának bezárása nem állítja le a homokozót – a háttérben tovább fut, és memóriát foglal. A leállításhoz válassza az állapotsoron a **Leállítás**, vagy a műveletsávon a **Kikapcsolás** lehetőséget. A homokozó összes programja és módosítása ekkor elvész; a számítógépén lévő megosztott mappák megmaradnak.

## Meglévő profil hozzáadása {#adding-an-existing-profile}

Ha már van egy `.wsb` kiterjesztésű fájlja (például valakitől a csapatából), az **Új** › **Homokozó** › **Meglévő profil hozzáadása (.wsb) …** paranccsal veheti át.

![Egy meglévő .wsb-fájl ellenőrzése átvétel előtt.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Az Isolarium előbb ellenőrzi a fájlt: formátum, ismeretlen bejegyzések, megosztott mappák és bejelentkezési parancs. Különösen figyeljen az írási hozzáféréssel rendelkező megosztott mappákra és a bejelentkezési parancsra – mindkettőnek megbízható forrásból kell származnia. A **Hozzáadás** gombbal a fájl változatlanul az Isolarium profilmappájába másolódik; az eredeti változatlan marad.

> **Tipp:** A Windows-homokozó új változata (`wsb.exe` parancs) nélkül az Isolarium egy `.wsb` kiterjesztésű fájlon keresztül indítja a profilokat. A homokozó ekkor csak a saját ablakából állítható le. Egy friss Windows 11 tartalmazza az új változatot.
