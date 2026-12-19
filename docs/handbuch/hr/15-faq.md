# Česta pitanja {#frequently-asked-questions}

**Naplaćuje li se Isolarium?**
Ne. Isolarium je slobodni softver pod licencom Apache 2.0 i ostaje besplatan – bez oglasa i bez pretplate.

**Radi li Isolarium u sustavu Windows 11 Home?**
Ne. Windows 11 Home ne sadrži ni Hyper-V ni Windows Sandbox. Isolarium se doduše može instalirati, ali ondje ne može ničim upravljati.

**Trebam li administratorska prava?**
Za instalaciju „Samo za mene“ ne; instalacija „Za sve korisnike“ jednom ih traži. Za rad s virtualnim strojevima trebate ili administratorska prava ili članstvo u grupi „Hyper-V administratori“ (preporučeno). Sandbox radi bez oboga.

**Mijenja li Isolarium moje postojeće virtualne strojeve?**
Samo ako mu to izričito naložite, npr. pomoću naredbi **Pokreni**, **Primijeni kontrolnu točku** ili **Izbriši**. Prije svakog koraka koji nešto briše ili prepisuje Isolarium traži potvrdu.

**Mogu li i dalje koristiti Upravitelj za Hyper-V?**
Da. Isolarium radi s istim virtualnim strojevima kao i Upravitelj za Hyper-V. Promjene u jednom od tih dvaju programa vidljive su u drugom nakon sljedećeg osvježavanja.

**Koja je razlika između virtualnog stroja i sandboxa?**
Virtualni stroj trajno je računalo: što u njega instalirate, ostaje. Može imati bilo koji operacijski sustav. Sandbox je uvijek novi Windows koji pri zaustavljanju nestaje bez traga – idealno za jednokratne, rizične stvari.

**Zadržavaju li se moje datoteke iz sandboxa?**
Samo ako ih spremite u zajedničku mapu **s pristupom za pisanje**. Sve ostalo nestaje pri zaustavljanju sandboxa.

**Mogu li istodobno pokrenuti dva sandboxa?**
Ne, Windows dopušta samo jedan sandbox istodobno.

**Gdje Isolarium sprema moje postavke?**
U mapi `%LOCALAPPDATA%\Isolarium`. Pogledajte poglavlje [Deinstalacija i mapa podataka](#uninstalling-and-the-data-folder).

**Mogu li Isolarium ponijeti na USB sticku?**
Prijenosna verzija (ZIP) radi bez instalacije. Postavke se, međutim, uvijek nalaze u korisničkom profilu dotičnog računala.

**Šalje li Isolarium podatke na internet?**
Ne. Isolarium ne sadrži telemetriju. Na internet pristupa samo kada sami nešto pokrenete – npr. **Prijavi pogrešku u prijevodu** (otvara preglednik) ili instalaciju programa Disk2vhd odnosno qemu-img pomoću alata winget.

**Postoji li Isolarium i na hrvatskom?**
Da – Isolarium postoji na 25 jezika, među kojima su hrvatski (strojno preveden) i engleski (ručno provjeren). Jezik možete promijeniti dolje desno na traci stanja (pogledajte poglavlje [Jezici](#languages)).
