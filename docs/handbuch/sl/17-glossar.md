# Slovar {#glossary}

**Datoteka .wsb**
: Konfiguracijska datoteka Peskovnika Windows. Dvoklik zažene peskovnik s temi nastavitvami.

**Datoteka ISO**
: Slika namestitvenega DVD-ja, na primer sistema Windows ali Linux. Služi kot namestitveni medij navideznega računalnika.

**Default Switch**
: Navidezno stikalo, ki ga Windows s Hyper-V samodejno ustvari. Prek njega navidezni računalniki dostopajo do interneta prek povezave vašega računalnika.

**Disk2vhd**
: Brezplačen program družbe Microsoft (Sysinternals), ki delujoči Windows kopira v datoteko VHDX.

**Generacija**
: Vrsta navideznega računalnika Hyper-V. Generacija 2 (UEFI) za vse sodobne sisteme, generacija 1 (BIOS) samo za zelo stare. Po ustvarjanju je ni več mogoče spremeniti.

**Gostujoči sistem**
: Operacijski sistem, ki se izvaja v navideznem računalniku – za razliko od vašega lastnega sistema Windows, *gostitelja*.

**Hyper-V**
: Tehnologija za navidezne računalnike, vgrajena v Windows 11 Pro, Enterprise in Education.

**Izvoz (izvoz Hyper-V)**
: Varnostna kopija navideznega računalnika skupaj s trdimi diski in kontrolnimi točkami v mapi, ustvarjena z ukazom „Izvozi“ v upravitelju Hyper-V.

**Kontrolna točka**
: Zabeleženo stanje navideznega računalnika, na katero se lahko pozneje vrnete – kot točka za obnovitev. Ne nadomešča varnostne kopije.

**Mapa v skupni rabi**
: Mapa ali pogon vašega računalnika, ki ga peskovnik sme videti. Privzeto samo za branje.

**Nadzor uporabniškega računa (UAC)**
: Poziv sistema Windows, preden se program zažene s skrbniškimi pravicami.

**Navidezni računalnik (VM)**
: Popoln računalnik, ki se kot program izvaja v vašem računalniku.

**Peskovnik (Peskovnik Windows)**
: Sveže, izolirano okolje Windows, ki ob ustavitvi izgine brez sledu.

**Prenos (iz VirtualBox ali VMware)**
: Prenos navideznega računalnika iz VirtualBox ali VMware v Hyper-V: Isolarium z orodjem qemu-img pretvori njegove trde diske v VHDX in ustvari nov navidezni računalnik s prebranimi vrednostmi. Vir se samo bere.

**Profil (profil peskovnika)**
: Shranjene nastavitve peskovnika kot datoteka `.wsb`.

**qemu-img**
: Orodje iz prostega programa QEMU, ki pretvarja trde diske iz VirtualBox in VMware.

**Skrbniki za Hyper-V**
: Skupina uporabnikov sistema Windows. Njeni člani smejo upravljati Hyper-V tudi brez skrbniških pravic.

**Slika (slika sistema)**
: Kopija delujočega sistema Windows kot navidezni trdi disk (VHDX), ustvarjena z orodjem Disk2vhd. Iz nje je mogoče ustvariti navidezni računalnik.

**SmartScreen**
: Zaščitna funkcija sistema Windows, ki opozarja na neznane, nepodpisane programe.

**Stikalo (navidezno stikalo)**
: Navidezni omrežni razdelilnik v Hyper-V, prek katerega navidezni računalniki dostopajo do omrežja.

**TPM (navidezni TPM)**
: Varnostni modul, ki ga zahteva Windows 11. Hyper-V ga navideznemu računalniku zagotovi navidezno.

**Varni zagon (Secure Boot)**
: Zaščita, ki ob zagonu navideznega računalnika dovoli samo podpisane zagonske programe.

**VHDX**
: Oblika datotek za navidezne trde diske v Hyper-V. *Dinamično rastoča* datoteka VHDX zasede le toliko prostora, kot ga potrebuje njena vsebina.

**winget**
: Upravitelj paketov sistema Windows, s katerim Isolarium na željo namesti Disk2vhd ali qemu-img.
