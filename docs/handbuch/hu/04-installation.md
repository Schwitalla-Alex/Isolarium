# Telepítés {#installation}

Az Isolarium két formában érhető el. Mindkettőt megtalálja a projekt kiadási oldalán:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Fájl | Mire való |
|---|---|
| `Isolarium-<Version>-Setup.exe` (`Isolarium-Setup.exe` néven is) | **Telepítőprogram (ajánlott).** Egyetlen fájl, amely az Isolarium programot csak az Ön felhasználói fiókjára vagy a számítógép minden felhasználójának telepíti. |
| `Isolarium-<Version>-win-x64.zip` | **Telepítés nélkül (hordozható).** Kicsomagolás és indítás. |

A `<Version>` helyén a fájlnévben a verziószám áll, például `0.3.0`.

## A letöltés ellenőrzése (ajánlott) {#verifying-the-download-recommended}

A kiadási oldalon minden fájl mellett található egy *ellenőrzőösszeg* (SHA-256). Ezzel megállapíthatja, hogy a fájl hiánytalanul és változatlanul érkezett meg Önhöz:

1. Nyissa meg a letöltött fájlt tartalmazó mappát a Fájlkezelőben.
2. Kattintson a jobb gombbal a mappa egy üres területére, és válassza a **Megnyitás a Terminálban** parancsot.
3. Írja be a következő parancsot (a saját fájlja nevével), és nyomja le az Enter billentyűt:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Hasonlítsa össze a megjelenő hosszú karaktersorozatot (*hash*) a kiadási oldalon vagy a `….sha256` fájlban szereplő értékkel. Ha a kettő egyezik, minden rendben van.

## Telepítőprogram (Setup) {#installer-setup}

Maga a telepítő rendszergazdai jogok nélkül fut. Nem módosít virtuális gépeket, merevlemezeket, ellenőrzőpontokat vagy kapcsolókat.

![A telepítő az üdvözlő oldallal és a nyelv kiválasztásával kezdődik.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Üdvözöljük:** Indítsa el az `Isolarium-<Version>-Setup.exe` fájlt. A telepítő a Windows nyelvén jelenik meg. A **Nyelv** mezőben másik nyelvet is választhat; új telepítéskor ez az Isolarium programra is érvényes. Kattintson a **Tovább** gombra.
2. **Rendszerellenőrzés:** A telepítő megmutatja, mi áll rendelkezésre a számítógépén: Windows-kiadás, Hyper-V, Windows-homokozó és tagság a „Hyper-V-rendszergazdák” csoportban. Az ellenőrzés semmit sem módosít, és a telepítés minden esetben lehetséges.

   ![A rendszerellenőrzés megmutatja, hogy a Hyper-V és a Windows-homokozó rendelkezésre áll-e.](../images/en/16-setup-systempruefung.png){width=13cm}

   Ha a fiókja még nem tagja a csoportnak, a telepítő felkínálja a **Fiókom felvétele a „Hyper-V-rendszergazdák” csoportba** jelölőnégyzetet. Ha bejelöli, a felhasználói fiókok felügyelete a telepítés után egyszer megerősítést kér. A tagság csak akkor lép érvénybe, ha kijelentkezett a Windows rendszerből, majd újra bejelentkezett.
3. **Telepítés típusa és mappája:** Válassza ki, kinek a számára települjön az Isolarium (lásd alább).

   ![Ezen az oldalon a „Csak nekem” vagy a „Minden felhasználónak” lehetőséget választhatja.](../images/en/20-setup-installationsart.png){width=13cm}

4. **Beállítások:** Válassza ki, hogy létrejöjjenek-e parancsikonok a Start menüben és az asztalon. Az összegzés még egyszer mindent megmutat. Kattintson a **Telepítés** gombra.
5. **Kész:** Néhány másodperc múlva az Isolarium telepítve van, és megjelenik a **Gépház** › **Alkalmazások** › **Telepített alkalmazások** lapon. A **Befejezés** gombbal bezárja a telepítőt.

### Csak nekem vagy minden felhasználónak? {#just-for-me-or-for-all-users}

| Telepítés típusa | Mappa | Mit jelent |
|-----|------------|--------|
| **Csak nekem** (előre kiválasztva) | `%LOCALAPPDATA%\Programs\Isolarium` (a felhasználói profiljában, módosítható) | Nincs szükség rendszergazdai jogokra. Az Isolarium csak az Ön felhasználói fiókja számára érhető el. |
| **Minden felhasználónak** | `C:\Program Files\Isolarium` (rögzített) | Az Isolarium a számítógép minden felhasználói fiókja számára elérhető. A programfájlokat csak rendszergazdák módosíthatják. A Windows a telepítéskor egyszer rendszergazdai jogokat kér. |

A **Minden felhasználónak** a biztonságosabb választás, ha az Isolarium alkalmanként rendszergazdai jogokkal fog futni: a felhasználói profiljában lévő mappát más programok is módosíthatnák rendszergazdai jogok nélkül (lásd a következő fejezetet: [Első indítás és jogosultságok](#first-start-and-permissions)).

A felhasználói fiókok felügyeletének megerősítést kérő ablaka a **Minden felhasználónak** választásakor (és a csoportba való felvételkor) a Microsoft **Windows PowerShell** programját nevezi meg. Ez szándékos: a Windows PowerShell előbb egy olyan mappába másolja a telepítőt, amelyet csak rendszergazdák módosíthatnak, és csak ott indítja el rendszergazdai jogokkal. Így a Letöltések mappából egyetlen fájl sem tölthető be rendszergazdai jogokkal. Előtte ellenőrzi, hogy a másolat pontosan megegyezik-e az Ön által elindított telepítővel; ha a fájl időközben megváltozott, a folyamat megszakad, és semmi sem települ. A **Telepítés** előtti összegzés felhívja a figyelmet erre a megerősítéskérésre.

Ha az Isolarium már **csak Önnek** van telepítve, és a **Minden felhasználónak** lehetőséget választja, a telepítő felajánlja a korábbi telepítés eltávolítását. A beállításai és a homokozóprofiljai ekkor is megmaradnak. Ha mindkettőt megtartja, a saját telepítése a Start menüben „Isolarium (csak nekem)” néven jelenik meg.

## Frissítés új verzióra {#updating-to-a-new-version}

Töltse le az új verzió telepítőjét, és indítsa el. A telepítő felismeri a meglévő telepítést a telepítés típusával együtt, és ugyanabban a mappában lecseréli a programfájlokat. **A beállításai és a homokozóprofiljai megmaradnak.**

A telepítő először teljesen kicsomagolja az új verziót, és csak ezután cseréli le a fájlokat. Ha közben valami balul sül el, a korábbi verzió változatlanul visszaáll.

Előtte zárja be az Isolarium programot. Ha az Isolarium még fut – akár egy másik bejelentkezett felhasználói fiókban is –, a telepítő semmit sem módosít, és közli, mi az oka.

## Hordozható változat (ZIP) {#portable-version-zip}

1. Töltse le az `Isolarium-<Version>-win-x64.zip` fájlt, és ellenőrizze az ellenőrzőösszeget a fent leírt módon.
2. Kattintson a jobb gombbal a ZIP-fájlra, és válassza ki **Az összes kibontása …** parancsot. Válasszon egy mappát, például `C:\Tools\Isolarium`.
3. A kibontott mappában indítsa el az `Isolarium.exe` fájlt. Ne indítsa a programot közvetlenül a ZIP-fájlból.

A telepítő és a ZIP ugyanazt az adatmappát használja. Így bármikor válthat az egyik változatról a másikra anélkül, hogy beállítások vesznének el.

## Figyelmeztetés: „A Windows megvédte a számítógépet” {#warning-windows-protected-your-pc}

Az Isolarium és a telepítő nincs digitálisan aláírva. Ezért az első indításkor a Windows adott esetben megjeleníti a kék **A Windows megvédte a számítógépet** üzenetet (SmartScreen). Ilyenkor kattintson a **További információ**, majd a **Futtatás mindenképp** gombra – de csak akkor, ha a fájl ellenőrzőösszege megegyezik a kiadási oldalon szereplő értékkel.

## Csendes telepítés (rendszergazdáknak) {#silent-installation-for-administrators}

Szoftverterjesztéshez és szkriptekhez a telepítő ablak nélkül is telepít. Az eredményt a visszatérési kód jelzi.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language hu] [--log C:\Utvonal\setup.log]
```

| Kapcsoló | Hatás |
|---|---|
| `--silent` | Telepítés vagy frissítés ablak nélkül. További kapcsoló nélkül: csak a parancsot futtató fióknak. |
| `--all-users` | Minden felhasználónak, a `C:\Program Files\Isolarium` mappába. Ehhez a parancsnak már rendszergazdai jogokkal kell futnia (például SYSTEM fiókként a szoftverterjesztésben); ablak nélkül a felhasználói fiókok felügyelete nem kér megerősítést. |
| `--no-start-menu-shortcut` | Nincs parancsikon a Start menüben. |
| `--no-desktop-shortcut` | Nincs parancsikon az asztalon. |
| `--language <kód>` | A napló és a parancsikonok nyelve, például `de` vagy `en`. Ha a futtató fióknak még nincsenek beállításai, az Isolarium ott is ezen a nyelven indul. A kapcsoló nélkül a Windows nyelve érvényes. |
| `--log <fájl>` | Az eredményt és az üzenetet ebbe a fájlba írja. |

Az eltávolítás ugyanígy csendesen is elvégezhető, a programmappában lévő eltávolítóval:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Utvonal\eltavolitas.log]
```

`--all-users` nélkül a parancs a futtató fiók „csak nekem” telepítését távolítja el. A csendes eltávolítás soha nem törli a felhasználók adatait.

**Visszatérési kódok:**

| Kód | Jelentés |
|---|---|
| `0` | Sikeres. |
| `10` | Az Isolarium még fut (a futtató fiókban). Semmi sem változott. |
| `11` | Az Isolarium még fut egy másik bejelentkezett felhasználói fiókban. Semmi sem változott. |
| `12` | Nem található telepítés (eltávolítás). |
| `13` | Hiányzó vagy sérült telepítőcsomag – például a telepítő helyett az eltávolítót indították el. |
| `14` | Nincs írási hozzáférés a telepítési mappához. |
| `15` | A telepítési mappa nem használható (például egy idegen, nem üres mappa). |
| `16` | A telepítőfájl megváltozott, miközben a felhasználói fiókok felügyelete megerősítést kért; biztonsági okokból semmi sem lett telepítve (csak ablakkal). |
| `87` | Ismeretlen vagy nem megengedett kapcsolók. |
| `740` | „Minden felhasználónak” rendszergazdai jogok nélkül. |
| `1223` | A felhasználói fiókok felügyeletének megerősítéskérését elutasították (csak ablakkal). |
| `1603` | Egyéb hiba; a részletek a naplóban (`--log`). |
| `1618` | Éppen fut az Isolarium egy másik telepítője. |

> **Biztonság:** A minden felhasználónak szóló csendes telepítést csak olyan mappából indítsa, amelyet kizárólag rendszergazdák módosíthatnak – ne egy felhasználó Letöltések mappájából. Különben egy oda elhelyezett idegen DLL rendszergazdai jogokkal töltődhetne be. A SYSTEM fiókként futó szoftverterjesztő eszközök ezt általában már teljesítik.
