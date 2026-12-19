# Első indítás és jogosultságok {#first-start-and-permissions}

Indítsa el az Isolarium programot a Start menüből vagy az asztali parancsikonnal.

A Windows rendszerben a Hyper-V szolgáltatást csak a felhasználók két csoportja vezérelheti:

- a **rendszergazdák** – ekkor az Isolarium programnak „rendszergazdaként” kell futnia, és a felhasználói fiókok felügyelete minden indításkor megerősítést kér, vagy
- a **„Hyper-V-rendszergazdák”** csoport tagjai – ekkor az Isolarium teljesen normálisan, megerősítés nélkül indul.

A csoport az ajánlott megoldás. A legegyszerűbb, ha a fiókját a telepítőben veszi fel (jelölőnégyzet a rendszerellenőrzésben, lásd a következő fejezetet: [Telepítés](#installation)), majd egyszer kijelentkezik a Windows rendszerből, és újra bejelentkezik.

## „Nincs jogosultság a Hyper-V használatához” üzenet {#the-no-permission-for-hyper-v-message}

Ha indításkor hiányoznak a jogosultságok, az Isolarium ezt az üzenetet jeleníti meg:

![Hyper-V-jogosultságok nélkül az Isolarium indításkor elmagyarázza, mi a teendő.](../images/en/17-rechte-fenster.png){width=12cm}

Három lehetősége van:

- **Újraindítás rendszergazdaként** – az Isolarium rendszergazdai jogokkal újraindul; a Windows az Ön jóváhagyását kéri.
- **Folytatás mégis** – az Isolarium a Hyper-V elérése nélkül nyílik meg. A homokozóprofilokat és a rendszerképeket így is használhatja; a virtuális gépek nem jelennek meg.
- **Kilépés** – az Isolarium bezárul.

> **Javaslat:** Ha az Isolarium csak az Ön felhasználói fiókjára van telepítve (a telepítővel „Csak nekem” módon vagy ZIP-ből egy saját mappába), az üzenet a csoportot javasolja a rendszergazdai jogok helyett. Az ok: a programmappát más programok is módosíthatnák rendszergazdai jogok nélkül – rendszergazdai jogokkal indítva egy ilyen módosítás teljes jogokkal futna. Ebben az esetben futtassa újra a telepítőt, és ott jelölje be a csoporthoz tartozó jelölőnégyzetet. Vagy telepítse az Isolarium programot a telepítő **Minden felhasználónak** lehetőségével: ekkor a programfájlokat csak rendszergazdák módosíthatják (lásd a következő fejezetet: [Telepítés](#installation)).

> **Tipp:** Ha most vették fel a csoportba, és az üzenet mégis megjelenik, jelentkezzen ki egyszer a Windows rendszerből, majd jelentkezzen be újra. A tagság csak ezután érvényes.

Vállalati számítógépeken általában az informatikai részleg dönti el, ki lesz a csoport tagja.
