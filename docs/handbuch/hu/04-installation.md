# Telepítés {#installation}

Az Isolarium két formában érhető el. Mindkettőt megtalálja a projekt kiadási oldalán:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Fájl | Mire való |
|---|---|
| `Isolarium-<Version>-Setup.exe` (`Isolarium-Setup.exe` néven is) | **Telepítőprogram (ajánlott).** Egyetlen fájl, amely az Isolarium programot az Ön felhasználói fiókjára telepíti. |
| `Isolarium-<Version>-win-x64.zip` | **Telepítés nélkül (hordozható).** Kicsomagolás és indítás. |

A `<Version>` helyén a fájlnévben a verziószám áll, például `0.2.3`.

## A letöltés ellenőrzése (ajánlott) {#verifying-the-download-recommended}

A kiadási oldalon minden fájl mellett található egy *ellenőrzőösszeg* (SHA-256). Ezzel megállapíthatja, hogy a fájl hiánytalanul és változatlanul érkezett meg Önhöz:

1. Nyissa meg a letöltött fájlt tartalmazó mappát a Fájlkezelőben.
2. Kattintson a jobb gombbal a mappa egy üres területére, és válassza a **Megnyitás a Terminálban** parancsot.
3. Írja be a következő parancsot (a saját fájlja nevével), és nyomja le az Enter billentyűt:

   ```
   Get-FileHash .\Isolarium-0.2.3-Setup.exe -Algorithm SHA256
   ```

4. Hasonlítsa össze a megjelenő hosszú karaktersorozatot (*hash*) a kiadási oldalon vagy a `….sha256` fájlban szereplő értékkel. Ha a kettő egyezik, minden rendben van.

## Telepítőprogram (Setup) {#installer-setup}

A telepítőnek **nincs szüksége rendszergazdai jogokra**: az Isolarium csak az Ön felhasználói fiókjára települ. A telepítő nem módosít virtuális gépeket, merevlemezeket, ellenőrzőpontokat vagy kapcsolókat.

![A telepítő az üdvözlő oldallal és a nyelv kiválasztásával kezdődik.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Üdvözöljük:** Indítsa el az `Isolarium-<Version>-Setup.exe` fájlt. A telepítő a Windows nyelvén jelenik meg. A **Nyelv** mezőben másik nyelvet is választhat; új telepítéskor ez az Isolarium programra is érvényes. Kattintson a **Tovább** gombra.
2. **Rendszerellenőrzés:** A telepítő megmutatja, mi áll rendelkezésre a számítógépén: Windows-kiadás, Hyper-V, Windows-homokozó és tagság a „Hyper-V-rendszergazdák” csoportban. Az ellenőrzés semmit sem módosít, és a telepítés minden esetben lehetséges.

   ![A rendszerellenőrzés megmutatja, hogy a Hyper-V és a Windows-homokozó rendelkezésre áll-e.](../images/en/16-setup-systempruefung.png){width=13cm}

   Ha a fiókja még nem tagja a csoportnak, a telepítő felkínálja a **Fiókom felvétele a „Hyper-V-rendszergazdák” csoportba** jelölőnégyzetet. Ha bejelöli, a felhasználói fiókok felügyelete a telepítés után egyszer megerősítést kér. A tagság csak akkor lép érvénybe, ha kijelentkezett a Windows rendszerből, majd újra bejelentkezett.
3. **Telepítési mappa:** Az alapértelmezett mappa a `%LOCALAPPDATA%\Programs\Isolarium` (egy mappa a felhasználói profiljában). Legjobb, ha ezt megtartja.
4. **Beállítások:** Válassza ki, hogy létrejöjjenek-e parancsikonok a Start menüben és az asztalon. Az összegzés még egyszer mindent megmutat. Kattintson a **Telepítés** gombra.
5. **Kész:** Néhány másodperc múlva az Isolarium telepítve van, és megjelenik a **Gépház** › **Alkalmazások** › **Telepített alkalmazások** lapon. A **Befejezés** gombbal bezárja a telepítőt.

## Frissítés új verzióra {#updating-to-a-new-version}

Töltse le az új verzió telepítőjét, és indítsa el. A telepítő felismeri a meglévő telepítést, és lecseréli a programfájlokat. **A beállításai és a homokozóprofiljai megmaradnak.** Előtte zárja be az Isolarium programot – a telepítő figyelmezteti, ha még fut.

## Hordozható változat (ZIP) {#portable-version-zip}

1. Töltse le az `Isolarium-<Version>-win-x64.zip` fájlt, és ellenőrizze az ellenőrzőösszeget a fent leírt módon.
2. Kattintson a jobb gombbal a ZIP-fájlra, és válassza ki **Az összes kibontása …** parancsot. Válasszon egy mappát, például `C:\Tools\Isolarium`.
3. A kibontott mappában indítsa el az `Isolarium.exe` fájlt. Ne indítsa a programot közvetlenül a ZIP-fájlból.

A telepítő és a ZIP ugyanazt az adatmappát használja. Így bármikor válthat az egyik változatról a másikra anélkül, hogy beállítások vesznének el.

## Figyelmeztetés: „A Windows megvédte a számítógépet” {#warning-windows-protected-your-pc}

Az Isolarium és a telepítő nincs digitálisan aláírva. Ezért az első indításkor a Windows adott esetben megjeleníti a kék **A Windows megvédte a számítógépet** üzenetet (SmartScreen). Ilyenkor kattintson a **További információ**, majd a **Futtatás mindenképp** gombra – de csak akkor, ha a fájl ellenőrzőösszege megegyezik a kiadási oldalon szereplő értékkel.
