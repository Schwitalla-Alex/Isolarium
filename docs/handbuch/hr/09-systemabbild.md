# Slika sustava {#system-image}

Slika sustava kopija je vašeg pokrenutog sustava Windows u obliku virtualnog tvrdog diska (VHDX). Iz nje poslije možete stvoriti virtualni stroj – npr. da biste staro računalo sa svim njegovim programima mogli dalje koristiti nakon što je povučeno iz upotrebe.

Isolarium za to koristi besplatni program **Disk2vhd** tvrtke Microsoft (Sysinternals). On nije dio programa Isolarium; ako nedostaje, Isolarium nudi instalaciju.

> **Važno – pročitajte prije prve slike:**
>
> - Slika sadrži **sve podatke** ovog računala – dokumente, spremljene lozinke, certifikate – i to **nešifrirano**. U skladu s tim zaštitite datoteku VHDX i ne prosljeđujte je.
> - Na poslovnom računalu takvu kopiju po potrebi treba dogovoriti unutar tvrtke (npr. s IT odjelom).
> - Virtualni stroj iz slike ima isti naziv računala i isto članstvo u domeni kao vaše računalo. Zato **ne smije u istu mrežu** – Isolarium ga stvara bez mreže.
> - Prije prvog pokretanja virtualnog stroja ne otvarajte VHDX dvostrukim klikom na svojem računalu. Time se priključuje kao pogon i može promijeniti konfiguraciju pokretanja.

## Stvaranje slike {#creating-an-image}

Odaberite **Novo** › **Slika sustava** › **Stvori od početka …**.

![Dijaloški okvir „Stvori sliku sustava“ s provjerama prije početka.](../images/en/10-systemabbild.png){width=13cm}

1. **Ciljna mapa** (Target folder) – pomoću gumba **Pregledaj …** (Browse …) odaberite mapu s dovoljno slobodnog prostora, najbolje na drugom pogonu ili vanjskom tvrdom disku. **Naziv datoteke** (File name) unaprijed je popunjen nazivom računala i datumom.
2. **Provjere prije početka** (Checks before starting) – Isolarium provjerava postoji li Disk2vhd i je li vjerodostojno potpisan, koji volumeni pripadaju slici, je li BitLocker aktivan, je li ciljna mapa prikladna (datotečni sustav, slobodan prostor) i koja su prava potrebna. Pomoću gumba **Ponovno provjeri** (Check again) ponavljate provjeru, npr. nakon što ste instalirali Disk2vhd.

Ako Disk2vhd nedostaje, imate tri mogućnosti: **Instaliraj Disk2vhd (winget)** instalira paket „Sysinternals Suite“ tvrtke Microsoft; **Otvori stranicu za preuzimanje** vodi na Microsoftovu stranicu; pomoću gumba **Odaberi put do programa Disk2vhd …** navodite već postojeću datoteku.

U odjeljku **Odabir u programu Disk2vhd** Isolarium prikazuje koje volumene u programu Disk2vhd trebate označiti, a koje ne. Zatim kliknite **Pokreni** i potvrdite sigurnosnu napomenu. Nakon upita kontrole korisničkog računa otvara se Disk2vhd:

1. Označite **Use Vhdx** i **Use Volume Shadow Copy**.
2. Kao **VHD File name** unesite put koji prikazuje Isolarium (gumb **Kopiraj put**).
3. Označite samo volumene koje navodi Isolarium i kliknite **Create**.

Isolarium za to vrijeme prikazuje procijenjeni napredak; točno stanje Disk2vhd prikazuje u vlastitom prozoru. Ovisno o količini podataka to traje od nekoliko minuta do nekoliko sati. Slika je potpuna kada Disk2vhd na kraju javi „Completed“.

## Stvaranje virtualnog stroja iz slike {#creating-a-vm-from-the-image}

Gotove slike prikazuju se u pregledu s vrstom **Slika**. Odaberite jednu i kliknite **Stvori VM iz slike** (ili u dijaloškom okviru **Stvori VM iz ove slike**). Otvara se dijaloški okvir „Novi virtualni stroj“ s odgovarajućim zadanim vrijednostima: generacija 2, VHDX kao tvrdi disk, sigurno pokretanje, TPM i **bez mreže**.

Sliku koju ste stvorili negdje drugdje dodajete na popis putem izbornika **Novo** › **Slika sustava** › **Dodaj postojeću sliku …**.

> **Napomena:** Ako se virtualni stroj iz slike ne pokreće, vaše je računalo možda još instalirano u starom načinu BIOS. Tada stvorite virtualni stroj s postavkom **Generacija 1**.
