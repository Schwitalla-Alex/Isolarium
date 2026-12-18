# Virtualni strojevi {#virtual-machines}

Virtualni stroj (VM) potpuno je računalo koje se izvodi kao program na vašem računalu. Ima vlastitu memoriju, vlastite procesore i vlastiti tvrdi disk – *datoteku VHDX* na vašem stvarnom tvrdom disku. Što se događa u virtualnom stroju, ostaje u virtualnom stroju.

## Stvaranje novog virtualnog stroja {#creating-a-new-vm}

Odaberite **Novo** › **Virtualni stroj** › **Stvori od početka …**. Otvara se dijaloški okvir **Novi virtualni stroj**.

![Dijaloški okvir „Novi virtualni stroj“ nakon klika na „Zadane postavke za Windows 11“.](../images/en/04-neue-vm.png){width=13cm}

1. **Naziv** (Name) – naziv virtualnog stroja, npr. „Windows 11 Test“. Prikazuje se u pregledu i u Upravitelju za Hyper-V.
2. **Zadane postavke za Windows 11** (Windows 11 defaults) – jednim klikom postavlja sve vrijednosti koje Windows 11 treba kao gost: generacija 2, 4 GB memorije, 2 procesora, tvrdi disk od 64 GB, sigurno pokretanje i virtualni TPM. Mreža namjerno ostaje isključena kako virtualni stroj ne bi nehotice dospio u mrežu.
3. **Stvori VM** (Create VM) – stvara virtualni stroj. Gumb je aktivan tek kada su svi podaci ispravni.

Ostali odjeljci dijaloškog okvira:

| Odjeljak | Značenje |
|---|---|
| **Lokacija** | Gdje Hyper-V sprema datoteke virtualnog stroja. **Zadano** preuzima mapu iz postavki sustava Hyper-V. Isolarium odmah provjerava smije li vaš račun ondje pisati. |
| **Generacija** | **Generacija 2 (UEFI, preporučeno)** za sve aktualne sustave; **Generacija 1** samo za vrlo stare operacijske sustave. Generacija se poslije više ne može promijeniti. |
| **Memorija i procesor** | Memorija pri pokretanju u MB i broj procesora. Ako je uključena mogućnost **Upotrijebi dinamičku memoriju**, virtualni stroj vraća neiskorištenu memoriju računalu. |
| **Tvrdi disk** | stvaranje novog VHDX-a (raste tek sa sadržajem), korištenje postojećeg ili zasad nijedan |
| **Kontrolne točke** | Mogućnost **Automatske kontrolne točke** stvara kontrolnu točku pri svakom pokretanju (zadano: isključeno). |
| **Mreža i instalacija** | virtualni *prekidač* za mrežu i **Instalacijski medij**, najčešće ISO datoteka sustava Windows ili Linux |
| **Sigurnost** | **Sigurno pokretanje** s predloškom „Microsoft Windows“ ili – za mnoge sustave Linux – „Microsoft UEFI Certificate Authority“, uz to **Virtualni TPM** (potreban za Windows 11) |

Pogrešne unose Isolarium odmah označava i objašnjava što treba promijeniti.

> **Savjet:** Za mrežu u virtualnom stroju u polju **Mreža** odaberite „Default Switch“. Tako virtualni stroj preko vašeg računala dolazi do interneta, a da nije vidljiv u mreži tvrtke.

## Pokretanje, povezivanje i zaustavljanje virtualnog stroja {#starting-connecting-to-and-stopping-a-vm}

Odaberite virtualni stroj na popisu. Traka s radnjama tada nudi:

| Gumb | Učinak |
|---|---|
| **Pokreni** | uključuje virtualni stroj |
| **Isključi** | uredno isključuje operacijski sustav u virtualnom stroju (kao „Start“ › „Isključi“) |
| **Ugasi** | odmah gasi virtualni stroj – kao izvlačenje utikača. Nespremljeni podaci u virtualnom stroju gube se; zato Isolarium traži potvrdu. |
| **Pauziraj** / **Nastavi** | zamrzava virtualni stroj odnosno omogućuje mu da nastavi raditi |
| **Poveži** | otvara prozor virtualnog stroja (zaslon, tipkovnica, miš) |
| **Izbriši** | uklanja virtualni stroj (pogledajte dolje) |

Dvostruki klik na virtualni stroj također otvara njegov prozor.

## Kontrolne točke {#checkpoints}

*Kontrolna točka* bilježi stanje virtualnog stroja – kao točka vraćanja. Stvorite je prije ažuriranja ili eksperimenta; ako nešto pođe po zlu, vratite se na nju.

Kontrolne točke odabranog virtualnog stroja prikazuju se desno u odjeljku **Kontrolne točke** u obliku stabla (pogledajte sliku pregleda). Napomena „Trenutačno stanje virtualnog stroja temelji se na ovoj točki“ pokazuje od koje kontrolne točke virtualni stroj trenutačno nastavlja raditi.

- **Stvori** – stvara novu kontrolnu točku; Isolarium traži naziv.
- **Primijeni** – vraća virtualni stroj na odabranu kontrolnu točku. Pritom se gube sve promjene od posljednje kontrolne točke. Ako želite zadržati trenutačno stanje, prethodno stvorite novu kontrolnu točku.
- **Izbriši** – uklanja odabranu kontrolnu točku. Trenutačno stanje virtualnog stroja zadržava se, ali se na tu kontrolnu točku više ne možete vratiti.

> **Napomena:** Kontrolne točke ne zamjenjuju sigurnosnu kopiju. Nalaze se uz tvrdi disk virtualnog stroja i gube se zajedno s njim.

## Brisanje virtualnog stroja {#deleting-a-vm}

Odaberite virtualni stroj i na traci s radnjama kliknite **Izbriši**.

![Prije brisanja Isolarium traži potvrdu; bez potvrđenog okvira tvrdi diskovi se zadržavaju.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium uklanja virtualni stroj i njegove kontrolne točke iz sustava Hyper-V. **Virtualni tvrdi diskovi se zadržavaju**, osim ako izričito potvrdite okvir **Trajno izbriši i virtualne tvrde diskove**. Dijaloški okvir tada točno prikazuje koje će se datoteke izbrisati – trajno, ne u Koš za smeće. Ako je virtualni stroj još pokrenut, prije brisanja se gasi.

## Uvoz izvoza sustava Hyper-V {#importing-a-hyper-v-export}

Virtualni stroj spremljen pomoću naredbe **Izvezi** u Upravitelju za Hyper-V (npr. na drugom računalu) vraćate putem izbornika **Novo** › **Virtualni stroj** › **Uvezi izvoz Hyper-V …**. Najprije odaberite mapu izvoza.

![Uvoz izvoza sustava Hyper-V s kopijom, novim nazivom i odabirom mreže.](../images/en/11-hyperv-import.png){width=13cm}

- **Kopiraj s novim ID-om (preporučeno)** – datoteke se kopiraju u zadane mape sustava Hyper-V. Izvoz ostaje nepromijenjen i može se ponovno uvesti.
- **Registriraj na mjestu** – ništa se ne kopira; virtualni stroj izvodi se izravno iz mape izvoza. To je brzo i štedi prostor, ali se mapa poslije ne smije premjestiti ni izbrisati.

Ako naziv već postoji, Isolarium predlaže slobodan. Ako nedostaje prekidač s kojim je virtualni stroj u izvozu bio povezan, u odjeljku **Mrežni adapteri** odaberite postojeći ili „Bez mreže“. Hyper-V prije uvoza provjerava može li se virtualni stroj izvoditi na ovom računalu (**Provjera (Compare-VM)**). Pomoću gumba **Uvezi** počinje uvoz; ovisno o veličini traje nekoliko minuta.
