# Hibaelhárítás {#troubleshooting}

## A hibaüzenetek olvasása {#reading-error-messages}

Ha valami nem sikerül, az Isolarium olyan üzenetet jelenít meg, amely érthetően elmagyarázza az okot, és megmondja, mit tehet. A **Részletek megjelenítése** gombbal ezenkívül a technikai szöveget és a Hyper-V eseménynaplójának megfelelő bejegyzéseit is láthatja. A **Másolás** gomb mindent a vágólapra helyez – ez hasznos, ha segítséget keres vagy hibát jelent be.

A váratlan hibákat az Isolarium ezenkívül egy naplófájlba írja a `%LOCALAPPDATA%\Isolarium\Logs` mappában.

## Gyakori problémák és megoldások {#common-problems-and-solutions}

| Probléma | Ok és megoldás |
|---|---|
| Indításkor megjelenik a „Nincs jogosultság a Hyper-V használatához” üzenet. | A fiókja se nem rendszergazda, se nem tagja a „Hyper-V-rendszergazdák” csoportnak – vagy a tagság még nem lépett érvénybe. Jelentkezzen ki egyszer a Windows rendszerből, majd jelentkezzen be újra. Lásd a következő fejezetet: [Első indítás és jogosultságok](#first-start-and-permissions). |
| Az áttekintésben nem jelennek meg virtuális gépek. | A Hyper-V nincs engedélyezve, vagy az Isolarium a szükséges jogosultságok nélkül fut („Folytatás mégis”). Ellenőrizze a bal alsó állapotsort és a következő fejezetet: [Rendszerkövetelmények](#system-requirements). |
| Egy virtuális gép nem indul: „nincs elég memória”. | Csökkentse a virtuális gép memóriáját, állítson le más virtuális gépeket vagy a homokozót, vagy zárja be a sok memóriát igénylő programokat. |
| Egy virtuális gép elindul, de csak a „No operating system was loaded” üzenet látható, illetve nem tölt be rendszert. | Nincs behelyezve telepítési adathordozó, vagy a biztonságos rendszerindítás nem illik a vendég operációs rendszerhez. Linux esetén válassza a „Microsoft UEFI Certificate Authority” sablont, vagy kapcsolja ki a biztonságos rendszerindítást. |
| A Windows 11 nem telepíthető a virtuális gépre („Ez a számítógép nem felel meg a követelményeknek”). | A virtuális géphez a következők szükségesek: 2. generáció, biztonságos rendszerindítás, virtuális TPM és legalább 4 GB memória. A legegyszerűbb, ha a **Windows 11 alapértékek** gombbal hozza létre. |
| A virtuális gépnek nincs internetkapcsolata. | Nincs hozzárendelve kapcsoló. A Hyper-V kezelőjében vagy létrehozáskor a **Hálózat** alatt válassza a „Default Switch” kapcsolót. |
| A homokozó nem indul, a profil hibát jelez. | Olvassa el a profilban az ellenőrzés eredményét: többnyire hiányzik egy megosztott mappa, le van választva egy hálózati meghajtó, vagy túl sok memória van beállítva. Javítsa ki a hibát, és kattintson az **Újraellenőrzés** gombra. |
| „Már fut egy homokozó … – először állítsa le.” | A Windows egyszerre csak egy homokozót enged. Állítsa le a futót az állapotsor **Leállítás** gombjával. |
| A homokozó ablaka be van zárva, de a számítógép lassú marad. | A homokozó a háttérben tovább fut. Állítsa le az állapotsor **Leállítás** gombjával. |
| Rendszerkép: „Disk2vhd elérhető – Hiba”. | A Disk2vhd nincs telepítve. Kattintson a **Disk2vhd telepítése (winget)**, majd az **Újraellenőrzés** gombra. |
| Átvétel: egy `.vdi` vagy `.vmdk` fájl nem konvertálható. | Hiányzik a qemu-img eszköz. Az Isolarium felajánlja a telepítését; utána kattintson az **Újraellenőrzés** gombra. |
| Indításkor a Windows „A Windows megvédte a számítógépet” üzenetet jelenít meg. | Az Isolarium nincs digitálisan aláírva. Lásd a [Telepítés](#installation) fejezetben a SmartScreen-figyelmeztetésről szóló szakaszt. |

## Hiba bejelentése {#reporting-a-problem}

Ha ezek egyike sem segít, kérjük, jelentse be a hibát a projekt GitHub-oldalán, az *Issues* részben (lásd a következő fejezetet: [Licenc, adatvédelem és kapcsolat](#license-privacy-and-contact)). Hasznos információk:

- a verzió a **Súgó** › **Az Isolarium névjegye** ablakból,
- mit tett, és mi történt helyette,
- a hibaüzenet szövege (**Másolás** gomb).

> **Megjegyzés:** A hibaüzenetek és naplók felhasználó-, számítógép- vagy mappaneveket tartalmazhatnak. Közzététel előtt ellenőrizze a szöveget, és cserélje le a személyes adatokat. Képernyőképekhez az Isolarium programot a `--screenshot` kapcsolóval is elindíthatja; ekkor a program maga cseréli le ezeket az adatokat helyőrzőkre.
