# Rendszerkövetelmények {#system-requirements}

| Követelmény | Magyarázat |
|---|---|
| Windows 11 **Pro**, **Enterprise** vagy **Education**, 64 bites | A Windows 11 **Home** sem a Hyper-V szolgáltatást, sem a Windows-homokozót nem tartalmazza. Az Isolarium ott ugyan telepíthető, de csak egy magasabb kiadásra való frissítés után használható. |
| **Hyper-V** engedélyezve | virtuális gépekhez, ellenőrzőpontokhoz, átvételhez és importáláshoz |
| **Windows-homokozó** engedélyezve | homokozóprofilokhoz; legjobb az új változat a `wsb.exe` paranccsal, amelyet egy friss Windows 11 tartalmaz |
| Rendszergazdai jogok **vagy** tagság a **„Hyper-V-rendszergazdák”** csoportban | A csoport ajánlott: ekkor az Isolarium a felhasználói fiókok felügyeletének megerősítése nélkül indul (lásd a következő fejezetet: [Első indítás és jogosultságok](#first-start-and-permissions)). |
| Memória és lemezterület | Minden virtuális gépnek és homokozónak saját memória kell (Windows 11 vendégrendszerhez legalább 4 GB), valamint hely a virtuális merevlemezei számára. |

A .NET telepítése **nem** szükséges – minden, amit az Isolarium használ, benne van a letöltésben.

## A Hyper-V és a Windows-homokozó bekapcsolása {#turning-on-hyper-v-and-windows-sandbox}

Azt, hogy a Hyper-V és a Windows-homokozó már engedélyezve van-e, az Isolarium telepítője a rendszerellenőrzésben mutatja meg (lásd a következő fejezetet: [Telepítés](#installation)). Ha valami hiányzik, így kapcsolhatja be:

1. Nyissa meg a Start menüt, és írja be: **Windows-szolgáltatások be- és kikapcsolása**.
2. Jelölje be a **Hyper-V** (az összes alpontjával együtt) és/vagy a **Windows-homokozó** jelölőnégyzetet.
3. Kattintson az **OK** gombra, és indítsa újra a számítógépet, ha a Windows erre kéri.

> **Megjegyzés:** A Hyper-V a processzor egy virtualizációs funkcióját igényli, amelyet a számítógép BIOS- vagy UEFI-beállításaiban be kell kapcsolni (Intel esetén „VT-x”, AMD esetén „SVM” vagy „AMD-V”). A legtöbb újabb számítógépen ez már be van kapcsolva. Ha a Windows nem kínálja fel a Hyper-V szolgáltatást, a számítógép kézikönyve vagy az informatikai részleg segít.

Vállalati számítógépeken csoportházirendek letilthatják a Hyper-V szolgáltatást vagy a homokozót. Az Isolarium ilyenkor tájékoztatást jelenít meg; ezen csak az informatikai részleg változtathat.
