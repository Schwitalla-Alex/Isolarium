# Prvo pokretanje i prava {#first-start-and-permissions}

Pokrenite Isolarium putem izbornika Start ili prečaca na radnoj površini.

U sustavu Windows Hyper-V mogu upravljati samo dvije skupine korisnika:

- **administratori** – tada se Isolarium mora izvoditi „kao administrator“, a kontrola korisničkog računa traži potvrdu pri svakom pokretanju, ili
- članovi grupe **„Hyper-V administratori“** – tada se Isolarium pokreće sasvim normalno, bez upita.

Grupa je preporučeni način. Najjednostavnije je dodati svoj račun u instalacijskom programu (okvir u provjeri sustava, pogledajte poglavlje [Instalacija](#installation)) i zatim se jednom odjaviti iz sustava Windows i ponovno prijaviti.

## Napomena „Nema dozvole za Hyper-V“ {#the-no-permission-for-hyper-v-message}

Ako pri pokretanju nedostaju prava, Isolarium prikazuje ovu napomenu:

![Bez prava za Hyper-V Isolarium pri pokretanju objašnjava što treba učiniti.](../images/en/17-rechte-fenster.png){width=12cm}

Imate tri mogućnosti:

- **Ponovno pokreni kao administrator** – Isolarium se ponovno pokreće s administratorskim pravima; Windows traži vašu suglasnost.
- **Ipak nastavi** – Isolarium se otvara bez pristupa sustavu Hyper-V. Profile sandboxa i slike sustava ipak možete koristiti; virtualni strojevi se ne prikazuju.
- **Izlaz** – Isolarium se zatvara.

> **Preporuka:** Ako je Isolarium instaliran samo za vaš korisnički račun (instalacijski program s mogućnošću „Samo za mene“ ili ZIP u vlastitoj mapi), napomena umjesto administratorskih prava preporučuje grupu. Razlog: programsku mapu mogli bi mijenjati i drugi programi bez administratorskih prava – kad bi se Isolarium pokrenuo s administratorskim pravima, takva bi se promjena izvodila s punim pravima. U tom slučaju ponovno pokrenite instalacijski program i ondje potvrdite okvir za grupu. Ili instalirajte Isolarium instalacijskim programom s mogućnošću **Za sve korisnike**: tada programske datoteke mogu mijenjati samo administratori (pogledajte poglavlje [Instalacija](#installation)).

> **Savjet:** Ako ste upravo dodani u grupu, a napomena se ipak prikazuje, jednom se odjavite iz sustava Windows i ponovno prijavite. Tek tada članstvo stupa na snagu.

Na poslovnim računalima o tome tko postaje član grupe u pravilu odlučuje IT odjel.
