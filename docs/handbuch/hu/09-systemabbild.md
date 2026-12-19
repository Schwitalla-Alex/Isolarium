# Rendszerkép {#system-image}

A rendszerkép a futó Windows rendszer másolata virtuális merevlemezként (VHDX). Ebből később virtuális gépet hozhat létre – például azért, hogy egy régi számítógépet minden programjával együtt tovább használhasson, miután kivonták a használatból.

Ehhez az Isolarium a Microsoft (Sysinternals) ingyenes **Disk2vhd** programját használja. Ez nem része az Isolarium programnak; ha hiányzik, az Isolarium felajánlja a telepítését.

> **Fontos – kérjük, olvassa el az első lemezkép előtt:**
>
> - A lemezkép a számítógép **összes adatát** tartalmazza – dokumentumokat, mentett jelszavakat, tanúsítványokat –, mégpedig **titkosítatlanul**. Ennek megfelelően védje a VHDX-fájlt, és ne adja tovább.
> - Munkahelyi számítógépen egy ilyen másolatot adott esetben egyeztetni kell a vállalaton belül (például az informatikai részleggel).
> - A lemezképből létrehozott virtuális gépnek ugyanaz a számítógépneve és tartományi tagsága, mint az Ön számítógépének. Ezért **nem kerülhet ugyanarra a hálózatra** – az Isolarium hálózat nélkül hozza létre.
> - A virtuális gép első indítása előtt ne nyissa meg a VHDX-fájlt dupla kattintással a számítógépén. Ez meghajtóként csatolja, és módosíthatja a rendszerindítási konfigurációt.

## Lemezkép létrehozása {#creating-an-image}

Válassza az **Új** › **Rendszerkép** › **Új létrehozása …** lehetőséget.

![A „Rendszerkép létrehozása” párbeszédpanel az indítás előtti ellenőrzésekkel.](../images/en/10-systemabbild.png){width=13cm}

1. **Célmappa** (Target folder) – a **Tallózás …** (Browse …) gombbal válasszon egy mappát elegendő szabad hellyel, lehetőleg egy másik meghajtón vagy külső merevlemezen. A **Fájlnév** (File name) előre ki van töltve a számítógép nevével és a dátummal.
2. **Ellenőrzések indítás előtt** (Checks before starting) – az Isolarium ellenőrzi, hogy a Disk2vhd megtalálható-e és hitelesen alá van-e írva, mely kötetek tartoznak a lemezképbe, aktív-e a BitLocker, megfelelő-e a célmappa (fájlrendszer, szabad hely), és milyen jogosultságok szükségesek. Az **Újraellenőrzés** (Check again) gombbal megismételheti az ellenőrzést, például a Disk2vhd telepítése után.

Ha a Disk2vhd hiányzik, három lehetősége van: a **Disk2vhd telepítése (winget)** telepíti a Microsoft „Sysinternals Suite” csomagját; a **Letöltési oldal megnyitása** a Microsoft oldalára visz; a **Disk2vhd elérési útja …** gombbal egy már meglévő fájlt adhat meg.

A **Bejelölés a Disk2vhd programban** alatt az Isolarium megmutatja, mely köteteket jelölje be a Disk2vhd programban, és melyeket ne. Ezután kattintson az **Indítás** gombra, és erősítse meg a biztonsági figyelmeztetést. A felhasználói fiókok felügyeletének megerősítése után megnyílik a Disk2vhd:

1. Jelölje be a **Use Vhdx** és a **Use Volume Shadow Copy** jelölőnégyzetet.
2. A **VHD File name** mezőbe írja be az Isolarium által megjelenített elérési utat (**Elérési út másolása** gomb).
3. Csak az Isolarium által megnevezett köteteket jelölje be, és kattintson a **Create** gombra.

Közben az Isolarium becsült előrehaladást mutat; a pontos állapotot a Disk2vhd a saját ablakában jeleníti meg. Az adatmennyiségtől függően ez néhány perctől akár órákig is tarthat. A lemezkép akkor teljes, ha a Disk2vhd végül a „Completed” üzenetet jeleníti meg.

## Virtuális gép létrehozása a lemezképből {#creating-a-vm-from-the-image}

Az elkészült lemezképek **Lemezkép** típussal jelennek meg az áttekintésben. Jelöljön ki egyet, és kattintson a **VM lemezképből** gombra (vagy a párbeszédpanelen a **VM létrehozása ebből a lemezképből** gombra). Megnyílik az „Új virtuális gép” párbeszédpanel megfelelő alapértékekkel: 2. generáció, a VHDX mint merevlemez, biztonságos rendszerindítás, TPM és **nincs hálózat**.

Egy máshol létrehozott lemezképet az **Új** › **Rendszerkép** › **Meglévő lemezkép hozzáadása …** paranccsal vehet fel a listába.

> **Megjegyzés:** Ha a lemezképből létrehozott virtuális gép nem indul el, előfordulhat, hogy a számítógépe még a régi BIOS-módban van telepítve. Ilyenkor hozza létre a virtuális gépet **1. generáció** beállítással.
