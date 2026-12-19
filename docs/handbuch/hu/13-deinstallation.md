# Eltávolítás és adatmappa {#uninstalling-and-the-data-folder}

## Az Isolarium eltávolítása {#uninstalling-isolarium}

Ha az Isolarium programot a telepítővel telepítette, ugyanúgy távolíthatja el, mint bármely más programot:

1. Nyissa meg a **Gépház** › **Alkalmazások** › **Telepített alkalmazások** lapot.
2. Az **Isolarium** mellett kattintson a három pontra, és válassza az **Eltávolítás** lehetőséget.

![Az eltávolítás megkérdezi, hogy az Isolarium adatait is törölje-e.](../images/en/18-deinstallation.png){width=13cm}

Az adatmappában lévő adatai megmaradnak, kivéve, ha bejelöli **Az Isolarium adatainak törlése is** jelölőnégyzetet, és másodszor is megerősíti.

Ha az Isolarium **minden felhasználónak** van telepítve, a Windows az eltávolításkor rendszergazdai jogokat kér. Az Isolarium ezután minden felhasználói fiókból eltűnik. A jelölőnégyzettel csak a saját adatai törlődnek; a többi felhasználó adatai megmaradnak. Ha az Isolarium még fut – akár egy másik bejelentkezett felhasználói fiókban is –, az eltávolítás semmit sem módosít, és közli, mi az oka.

> **Megjegyzés:** Az eltávolítás ekkor sem törli **soha** a virtuális merevlemezeket és a virtuálisgép-fájlokat (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …), és semmit sem módosít a Hyper-V szolgáltatásban. A virtuális gépei, ellenőrzőpontjai, kapcsolói és rendszerképei változatlanok maradnak. A „Hyper-V-rendszergazdák” csoportbeli tagság is megmarad.

A hordozható változatot (ZIP) a mappája törlésével távolíthatja el – és ha szeretné, az adatmappát is törölheti.

## Az adatmappa {#the-data-folder}

Az Isolarium mindent, amit beállít, ebben a mappában tárol:

`%LOCALAPPDATA%\Isolarium`

Úgy nyithatja meg, hogy ezt a sort beírja a Fájlkezelő címsorába. Tartalma:

| Fájl vagy mappa | Tartalom |
|---|---|
| `Sandbox\Profile` | a homokozóprofiljai `.wsb` kiterjesztésű fájlokként |
| `einstellungen.json` | a kiválasztott nyelv |
| `systemabbilder.json` | az áttekintésben szereplő rendszerképek listája (maguk a lemezképek ott vannak, ahol létrehozta őket) |
| `systemabbild.json`, `uebernahme.json` | a párbeszédpanelek legutóbb használt beállításai |
| `Logs` | naplók a hibakereséshez |

Az ideiglenes fájlok helye: `%TEMP%\Isolarium`. A telepített programfájlok ettől elkülönítve itt találhatók: `%LOCALAPPDATA%\Programs\Isolarium` (csak nekem), illetve `C:\Program Files\Isolarium` (minden felhasználónak). Minden felhasználói fióknak saját adatmappája van.

> **Tipp:** Törölje az adatmappát, ha az Isolarium programot vissza szeretné állítani a kezdeti állapotra. Ha meg szeretné tartani a profiljait, előtte mentse a `Sandbox\Profile` mappát.
