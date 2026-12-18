# Pojmovnik {#glossary}

**Datoteka .wsb**
: Konfiguracijska datoteka značajke Windows Sandbox. Dvostruki klik pokreće sandbox s tim postavkama.

**Default Switch**
: Virtualni prekidač koji Windows s Hyper-V-om automatski stvara. Preko njega virtualni strojevi dolaze do interneta putem veze vašeg računala.

**Disk2vhd**
: Besplatni program tvrtke Microsoft (Sysinternals) koji pokrenuti Windows kopira u datoteku VHDX.

**Generacija**
: Vrsta virtualnog stroja u sustavu Hyper-V. Generacija 2 (UEFI) za sve aktualne sustave, generacija 1 (BIOS) samo za vrlo stare. Nakon stvaranja više se ne može promijeniti.

**Gostujući operacijski sustav**
: Operacijski sustav koji se izvodi u virtualnom stroju – za razliku od vašeg vlastitog sustava Windows, *glavnog računala*.

**Hyper-V**
: Tehnologija za virtualne strojeve ugrađena u Windows 11 Pro, Enterprise i Education.

**Hyper-V administratori**
: Grupa korisnika sustava Windows. Njezini članovi smiju upravljati sustavom Hyper-V, a da nisu administratori.

**ISO datoteka**
: Slika instalacijskog DVD-a, npr. sustava Windows ili Linux. Služi kao instalacijski medij virtualnog stroja.

**Izvoz (izvoz sustava Hyper-V)**
: Sigurnosna kopija virtualnog stroja zajedno s tvrdim diskovima i kontrolnim točkama u mapi, stvorena pomoću „Izvezi“ u Upravitelju za Hyper-V.

**Kontrolna točka**
: Zabilježeno stanje virtualnog stroja na koje se poslije možete vratiti – kao točka vraćanja. Nije zamjena za sigurnosnu kopiju.

**Prekidač (virtualni prekidač)**
: Virtualni mrežni razdjelnik u sustavu Hyper-V preko kojeg virtualni strojevi dolaze u mrežu.

**Preuzimanje (iz programa VirtualBox ili VMware)**
: Prijenos virtualnog stroja iz programa VirtualBox ili VMware u Hyper-V: Isolarium pomoću alata qemu-img pretvara njegove tvrde diskove u VHDX i stvara novi virtualni stroj s pročitanim vrijednostima. Izvor se samo čita.

**Profil (profil sandboxa)**
: Spremljene postavke sandboxa kao datoteka `.wsb`.

**qemu-img**
: Alat iz slobodnog programa QEMU koji pretvara tvrde diskove programa VirtualBox i VMware.

**Sandbox (Windows Sandbox)**
: Novi, izolirani Windows koji pri zaustavljanju nestaje bez traga.

**Sigurno pokretanje (Secure Boot)**
: Zaštita koja pri pokretanju virtualnog stroja dopušta samo potpisane programe za pokretanje.

**Slika (slika sustava)**
: Kopija pokrenutog sustava Windows u obliku virtualnog tvrdog diska (VHDX), stvorena pomoću programa Disk2vhd. Iz nje se može stvoriti virtualni stroj.

**SmartScreen**
: Zaštitna funkcija sustava Windows koja upozorava na nepoznate, nepotpisane programe.

**TPM (virtualni TPM)**
: Sigurnosna komponenta koju Windows 11 zahtijeva. Hyper-V je virtualno stavlja na raspolaganje virtualnom stroju.

**UAC (kontrola korisničkog računa)**
: Upit sustava Windows prije nego što se program pokrene s administratorskim pravima.

**VHDX**
: Format datoteka za virtualne tvrde diskove u sustavu Hyper-V. *Dinamički rastući* VHDX zauzima samo onoliko prostora koliko iznosi njegov sadržaj.

**VM (virtualni stroj)**
: Potpuno računalo koje se izvodi kao program na vašem računalu.

**winget**
: Upravitelj paketa sustava Windows pomoću kojeg Isolarium na zahtjev instalira Disk2vhd ili qemu-img.

**Zajednička mapa**
: Mapa ili pogon vašeg računala koji sandbox smije vidjeti. Prema zadanim postavkama samo za čitanje.
