# Mi az Isolarium? {#what-is-isolarium}

Az Isolarium egy ingyenes program Windows 11 rendszerhez, amellyel a Windows két beépített funkcióját kényelmesen kezelheti:

- **Hyper-V** – ezzel teljes értékű *virtuális gépek* (röviden VM-ek) futnak a számítógépén, vagyis egy második (harmadik, negyedik …) számítógép egy ablakban. Egy virtuális gép alkalmas egy másik operációs rendszer kipróbálására, programok tesztelésére vagy egy elszigetelt, megmaradó munkakörnyezethez.
- **Windows-homokozó** – friss, üres Windows-környezet, amely bezárás után nyomtalanul eltűnik. Ideális arra, hogy egy ismeretlen fájlt vagy programot veszély nélkül megnyisson.

Mindkét funkció a Windows része, de segédeszköz nélkül csak a kissé áttekinthetetlen Hyper-V felügyeleti eszközökkel vagy PowerShell-parancsokkal kezelhetők. Az Isolarium mindent **egyetlen ablakban** egyesít, és minden lépésnél elmagyarázza, mi történik. Ehhez **nincs szükség PowerShell-ismeretekre**.

Az Isolarium képességei:

- virtuális gépek létrehozása, indítása, leállítása, csatlakozás hozzájuk és törlésük,
- egy virtuális gép *ellenőrzőpontjainak* (mentési pontjainak) létrehozása, visszaállítása és törlése,
- profilok létrehozása a Windows-homokozóhoz – megosztott mappákkal, internet-hozzáféréssel és további beállításokkal,
- virtuális gépek átvétele a **VirtualBox** vagy a **VMware** programból, valamint meglévő **Hyper-V-exportok** importálása,
- **rendszerkép** készítése a futó Windows rendszerről, amely később virtuális gépként fut tovább.

> **Megjegyzés:** Az Isolarium semmit sem módosít a virtuális gépein, merevlemezein vagy beállításain az Ön kifejezett jóváhagyása nélkül. Minden olyan lépés előtt, amely töröl vagy felülír valamit, a program rákérdez.

## A kézikönyvről {#about-this-manual}

A kézikönyv az Isolarium címlapon feltüntetett verzióját ismerteti. A képek az angol felhasználói felületet mutatják világos témában (magyar nyelvű képek még nincsenek); a képeken látható piros számok segítenek az elemeket a szöveg leírásaihoz rendelni. A **TEST-** kezdetű nevek példák; az Ön saját bejegyzéseinek más a neve. A képeken a személyes adatokat helyőrzők helyettesítik: „User” a felhasználónév és „PC01” a számítógépnév helyett.

A kézikönyv jelölései:

- **Félkövér** betűvel szerepelnek a gombok, menüpontok és mezők, ahogyan az Isolarium nevezi őket, például **Új** › **Homokozó**.
- A › jel egy menü lépéseit választja el.
- Az `írógépbetű` fájl- és mappaneveket, valamint beírandó szövegeket jelöl.
- A **Megjegyzés** vagy **Tipp** feliratú keretek fontos kiegészítéseket tartalmaznak.

Az olyan fogalmakat, mint a *VHDX*, az *ellenőrzőpont* vagy a *kapcsoló*, a kézikönyv végén található [Szószedet](#glossary) magyarázza el.
