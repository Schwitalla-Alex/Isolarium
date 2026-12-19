# Prvi zagon in pravice {#first-start-and-permissions}

Zaženite Isolarium prek menija Start ali bližnjice na namizju.

Hyper-V lahko v sistemu Windows upravljata samo dve skupini uporabnikov:

- **skrbniki** – potem se mora Isolarium izvajati „kot skrbnik“ in nadzor uporabniškega računa ob vsakem zagonu vpraša za potrditev, ali
- člani skupine **„Skrbniki za Hyper-V“** – potem se Isolarium zažene povsem običajno, brez poziva.

Skupina je priporočena pot. Najlaže svoj račun dodate v namestitvenem programu (potrditveno polje pri preverjanju sistema, glejte poglavje [Namestitev](#installation)) in se nato enkrat odjavite iz sistema Windows in znova prijavite.

## Sporočilo „Ni dovoljenja za Hyper-V“ {#the-no-permission-for-hyper-v-message}

Če ob zagonu manjkajo pravice, Isolarium prikaže to sporočilo:

![Brez pravic za Hyper-V Isolarium ob zagonu pojasni, kaj je treba storiti.](../images/en/17-rechte-fenster.png){width=12cm}

Na voljo so tri možnosti:

- **Znova zaženi kot skrbnik** – Isolarium se znova zažene s skrbniškimi pravicami; Windows vpraša za vaše soglasje.
- **Vseeno nadaljuj** – Isolarium se odpre brez dostopa do Hyper-V. Profile peskovnika in slike sistema lahko kljub temu uporabljate; navidezni računalniki niso prikazani.
- **Izhod** – Isolarium se zapre.

> **Priporočilo:** Če je Isolarium nameščen samo za vaš uporabniški račun (namestitveni program z možnostjo „Samo zame“ ali ZIP v lastni mapi), sporočilo namesto skrbniških pravic priporoči skupino. Razlog: programsko mapo bi lahko spremenili tudi drugi programi brez skrbniških pravic – pri zagonu s skrbniškimi pravicami bi se taka sprememba izvajala s polnimi pravicami. V tem primeru znova zaženite namestitveni program in v njem potrdite polje za skupino. Ali pa Isolarium namestite z namestitvenim programom z možnostjo **Za vse uporabnike**: takrat lahko programske datoteke spreminjajo samo skrbniki (glejte poglavje [Namestitev](#installation)).

> **Namig:** Če je bil vaš račun pravkar dodan v skupino in se sporočilo kljub temu prikaže, se enkrat odjavite iz sistema Windows in se znova prijavite. Šele takrat začne veljati članstvo.

V službenih računalnikih o tem, kdo postane član skupine, praviloma odloča oddelek IT.
