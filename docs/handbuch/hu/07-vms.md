# Virtuális gépek {#virtual-machines}

A virtuális gép (VM) egy teljes értékű számítógép, amely programként fut az Ön számítógépén. Saját memóriája, saját processzorai és saját merevlemeze van – egy *VHDX-fájl* a valódi merevlemezén. Ami a virtuális gépen történik, a virtuális gépen marad.

## Új virtuális gép létrehozása {#creating-a-new-vm}

Válassza az **Új** › **Virtuális gép** › **Új létrehozása …** lehetőséget. Megnyílik az **Új virtuális gép** párbeszédpanel.

![Az „Új virtuális gép” párbeszédpanel a „Windows 11 alapértékek” gombra kattintás után.](../images/en/04-neue-vm.png){width=13cm}

1. **Név** (Name) – a virtuális gép neve, például „Windows 11 Test”. Megjelenik az áttekintésben és a Hyper-V kezelőjében.
2. **Windows 11 alapértékek** (Windows 11 defaults) – egy kattintással beállítja mindazokat az értékeket, amelyekre a Windows 11 rendszernek vendégként szüksége van: 2. generáció, 4 GB memória, 2 processzor, 64 GB merevlemez, biztonságos rendszerindítás és virtuális TPM. A hálózat szándékosan kikapcsolva marad, hogy a virtuális gép ne kerüljön véletlenül a hálózatra.
3. **VM létrehozása** (Create VM) – létrehozza a virtuális gépet. A gomb csak akkor aktív, ha minden adat helyes.

A párbeszédpanel további szakaszai:

| Szakasz | Jelentés |
|---|---|
| **Hely** | Ahová a Hyper-V a virtuális gép fájljait menti. Az **Alapértelmezett** lehetőség a Hyper-V beállításaiban megadott mappát használja. Az Isolarium azonnal ellenőrzi, hogy a fiókja írhat-e oda. |
| **Generáció** | **2. generáció (UEFI, ajánlott)** minden mai rendszerhez; **1. generáció** csak nagyon régi operációs rendszerekhez. A generáció később már nem módosítható. |
| **Memória és processzor** | Indítási memória MB-ban és a processzorok száma. A **Dinamikus memória használata** beállítással a virtuális gép visszaadja a nem használt memóriát a számítógépnek. |
| **Merevlemez** | új VHDX létrehozása (csak a tartalommal együtt nő), egy meglévő használata, vagy egyelőre egyik sem |
| **Ellenőrzőpontok** | Az **Automatikus ellenőrzőpontok** beállítás minden indításkor létrehoz egy mentési pontot (alapértelmezés: ki). |
| **Hálózat és telepítés** | a hálózathoz használt virtuális *kapcsoló* és a **Telepítési adathordozó**, többnyire egy Windows vagy Linux ISO-fájl |
| **Biztonság** | **Biztonságos rendszerindítás** a „Microsoft Windows” sablonnal vagy – sok Linux rendszerhez – a „Microsoft UEFI Certificate Authority” sablonnal, továbbá a **Virtuális TPM** (Windows 11 esetén szükséges) |

Az Isolarium azonnal megjelöli a hibás adatokat, és elmagyarázza, mit kell módosítani.

> **Tipp:** Ha hálózatot szeretne a virtuális gépen, a **Hálózat** alatt válassza a „Default Switch” kapcsolót. Így a virtuális gép az Ön számítógépén keresztül jut ki az internetre anélkül, hogy a vállalati hálózatban látható lenne.

## Virtuális gép indítása, csatlakozás és leállítás {#starting-connecting-to-and-stopping-a-vm}

Jelölje ki a virtuális gépet a listában. A műveletsáv ekkor a következőket kínálja:

| Gomb | Hatás |
|---|---|
| **Indítás** | bekapcsolja a virtuális gépet |
| **Leállítás** | szabályosan leállítja a virtuális gépen futó operációs rendszert (mint a „Start” › „Leállítás”) |
| **Kikapcsolás** | azonnal kikapcsolja a virtuális gépet – mintha kihúzná a tápkábelt. A virtuális gépen nem mentett adatok elvesznek; ezért az Isolarium rákérdez. |
| **Szüneteltetés** / **Folytatás** | befagyasztja a virtuális gépet, illetve tovább futtatja |
| **Csatlakozás** | megnyitja a virtuális gép ablakát (képernyő, billentyűzet, egér) |
| **Törlés** | eltávolítja a virtuális gépet (lásd lent) |

Ha duplán kattint egy virtuális gépre, szintén megnyílik az ablaka.

## Ellenőrzőpontok {#checkpoints}

Az *ellenőrzőpont* rögzíti egy virtuális gép állapotát – mint egy mentési pont. Frissítés vagy kísérlet előtt hozzon létre egyet; ha valami balul sül el, térjen vissza hozzá.

A kijelölt virtuális gép ellenőrzőpontjai jobb oldalt, az **Ellenőrzőpontok** alatt jelennek meg faszerkezetben (lásd az áttekintés képét). Annál az ellenőrzőpontnál, amelyből a virtuális gép éppen tovább fut, ez a felirat látható: „A virtuális gép jelenlegi állapota erre épül”.

- **Létrehozás** – új ellenőrzőpontot hoz létre; az Isolarium nevet kér hozzá.
- **Alkalmazás** – visszaállítja a virtuális gépet a kijelölt ellenőrzőpontra. Az utolsó ellenőrzőpont óta végzett összes módosítás elvész. Ha meg szeretné őrizni a jelenlegi állapotot, előtte hozzon létre egy új ellenőrzőpontot.
- **Törlés** – eltávolítja a kijelölt ellenőrzőpontot. A virtuális gép jelenlegi állapota megmarad, de ehhez az ellenőrzőponthoz már nem térhet vissza.

> **Megjegyzés:** Az ellenőrzőpontok nem helyettesítik az adatmentést. A virtuális gép merevlemeze mellett tárolódnak, és vele együtt vesznek el.

## Virtuális gép törlése {#deleting-a-vm}

Jelölje ki a virtuális gépet, és kattintson a műveletsávon a **Törlés** gombra.

![Törlés előtt az Isolarium rákérdez; bejelölés nélkül a merevlemezek megmaradnak.](../images/en/05-vm-loeschen.png){width=11cm}

Az Isolarium eltávolítja a virtuális gépet és az ellenőrzőpontjait a Hyper-V szolgáltatásból. A **virtuális merevlemezek megmaradnak**, kivéve, ha kifejezetten bejelöli **A virtuális merevlemezek végleges törlése is** jelölőnégyzetet. A párbeszédpanel ekkor pontosan megmutatja, mely fájlok törlődnek – véglegesen, nem a Lomtárba. Ha a virtuális gép még fut, törlés előtt kikapcsolja.

## Hyper-V-export importálása {#importing-a-hyper-v-export}

Ha egy virtuális gépet a Hyper-V kezelőjében az **Exportálás** paranccsal mentettek (például egy másik számítógépen), az **Új** › **Virtuális gép** › **Hyper-V-export importálása …** paranccsal hozhatja vissza. Először válassza ki az export mappáját.

![Hyper-V-export importálása másolással, új névvel és hálózatválasztással.](../images/en/11-hyperv-import.png){width=13cm}

- **Másolás új azonosítóval (ajánlott)** – a fájlok a Hyper-V alapértelmezett mappáiba másolódnak. Az export változatlan marad, és újra importálható.
- **Regisztrálás helyben** – semmi sem másolódik; a virtuális gép közvetlenül az export mappájából fut. Ez gyors és helytakarékos, de a mappát ezután nem szabad áthelyezni vagy törölni.

Ha a név már létezik, az Isolarium egy szabad nevet javasol. Ha hiányzik egy kapcsoló, amelyhez a virtuális gép az exportban csatlakozott, a **Hálózati adapter** alatt válasszon egy meglévőt vagy a „Nincs hálózat” lehetőséget. Importálás előtt a Hyper-V ellenőrzi, hogy a virtuális gép futtatható-e ezen a számítógépen (**Ellenőrzés (Compare-VM)**). Az **Importálás** gombbal indul a folyamat; a mérettől függően ez néhány percig tart.
