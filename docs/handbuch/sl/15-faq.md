# Pogosta vprašanja {#frequently-asked-questions}

**Ali je Isolarium plačljiv?**
Ne. Isolarium je prosta programska oprema z licenco Apache 2.0 in ostane brezplačen – brez oglasov in brez naročnine.

**Ali Isolarium deluje v sistemu Windows 11 Home?**
Ne. Windows 11 Home ne vsebuje niti Hyper-V niti Peskovnika Windows. Isolarium je sicer mogoče namestiti, vendar tam ne more ničesar upravljati.

**Ali potrebujem skrbniške pravice?**
Za namestitev „Samo zame“ ne; namestitev „Za vse uporabnike“ jih enkrat zahteva. Za delo z navideznimi računalniki potrebujete skrbniške pravice ali članstvo v skupini „Skrbniki za Hyper-V“ (priporočeno). Peskovnik deluje brez obojega.

**Ali Isolarium spremeni moje obstoječe navidezne računalnike?**
Samo, če to izrecno naročite, na primer z ukazi **Zaženi**, **Uveljavi kontrolno točko** ali **Izbriši**. Pred vsakim korakom, ki kaj izbriše ali prepiše, Isolarium vpraša za potrditev.

**Ali lahko še naprej uporabljam upravitelja Hyper-V?**
Da. Isolarium dela z istimi navideznimi računalniki kot upravitelj Hyper-V. Spremembe v enem od obeh programov so v drugem vidne po naslednji osvežitvi.

**Kakšna je razlika med navideznim računalnikom in peskovnikom?**
Navidezni računalnik je trajen računalnik: kar v njem namestite, se ohrani. Ima lahko poljuben operacijski sistem. Peskovnik je vedno sveže okolje Windows, ki ob ustavitvi izgine brez sledu – idealno za enkratna, tvegana opravila.

**Ali se moje datoteke iz peskovnika ohranijo?**
Samo, če jih shranite v mapo v skupni rabi **z dostopom za pisanje**. Vse drugo izgine ob ustavitvi peskovnika.

**Ali lahko hkrati zaženem dva peskovnika?**
Ne, Windows dovoljuje samo en peskovnik naenkrat.

**Kje Isolarium shrani moje nastavitve?**
V mapi `%LOCALAPPDATA%\Isolarium`. Glejte poglavje [Odstranitev in podatkovna mapa](#uninstalling-and-the-data-folder).

**Ali lahko Isolarium nosim s seboj na ključku USB?**
Prenosna različica (ZIP) deluje brez namestitve. Nastavitve pa so vedno v uporabniškem profilu posameznega računalnika.

**Ali Isolarium pošilja podatke v internet?**
Ne. Isolarium ne vsebuje telemetrije. V internet dostopa samo, ko kaj sprožite sami – na primer **Prijavi napako v prevodu** (odpre brskalnik) ali namestitev orodja Disk2vhd oziroma qemu-img z winget.

**Ali je Isolarium na voljo tudi v slovenščini?**
Da – Isolarium je na voljo v 25 jezikih, med njimi v slovenščini (strojno prevedeno) in angleščini (ročno preverjeno). Jezik lahko preklopite desno spodaj v vrstici stanja (glejte poglavje [Jeziki](#languages)).
