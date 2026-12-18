# Kaj je Isolarium? {#what-is-isolarium}

Isolarium je brezplačen program za Windows 11, s katerim lahko udobno uporabljate dve vgrajeni funkciji sistema Windows:

- **Hyper-V** – z njim se v vašem računalniku izvajajo popolni *navidezni računalniki* (na kratko VM), torej drugi (tretji, četrti …) računalnik v oknu. Navidezni računalnik je primeren za preizkušanje drugega operacijskega sistema, za testiranje programov ali za izolirano delovno okolje, ki se ohrani.
- **Peskovnik Windows** – sveže, prazno okolje Windows, ki po zaprtju izgine brez sledu. Idealno za varno odpiranje neznane datoteke ali programa.

Obe funkciji sta del sistema Windows, vendar ju je brez pomožnih orodij mogoče uporabljati le prek nekoliko nepreglednega upravljanja Hyper-V ali z ukazi v okolju PowerShell. Isolarium vse združi v **enem oknu** in pri vsakem koraku pojasni, kaj se dogaja. Za to **ne potrebujete znanja o okolju PowerShell**.

Kaj zmore Isolarium:

- ustvarjanje, zagon, zaustavitev, povezovanje in brisanje navideznih računalnikov,
- ustvarjanje, uveljavljanje in brisanje *kontrolnih točk* (točk za obnovitev) navideznega računalnika,
- ustvarjanje profilov za Peskovnik Windows – z mapami v skupni rabi, dostopom do interneta in drugimi nastavitvami,
- prenos navideznih računalnikov iz **VirtualBox** ali **VMware** in uvoz obstoječih **izvozov Hyper-V**,
- ustvarjanje kopije delujočega sistema Windows kot **slika sistema**, ki se pozneje izvaja naprej kot navidezni računalnik.

> **Opomba:** Isolarium brez vaše izrecne potrditve ne spremeni ničesar v vaših navideznih računalnikih, na trdih diskih ali v nastavitvah. Pred vsakim korakom, ki kaj izbriše ali prepiše, program vpraša za potrditev.

## O tem priročniku {#about-this-manual}

Priročnik opisuje Isolarium v različici, ki je navedena na naslovni strani. Slike prikazujejo angleški uporabniški vmesnik v svetlem načinu (slik v slovenščini še ni); rdeče številke na slikah pomagajo povezati elemente z opisi v besedilu. Imena, ki se začnejo s **TEST-**, so primeri; vaši vnosi imajo drugačna imena. Osebni podatki so na slikah nadomeščeni z nadomestnimi besedili: „User“ za uporabniško ime in „PC01“ za ime računalnika.

Zapis v tem priročniku:

- **Krepko** so zapisani gumbi, menijski ukazi in polja, kot se imenujejo v programu Isolarium, na primer **Novo** › **Peskovnik**.
- Znak › ločuje korake v meniju.
- `Pisava s stalno širino` označuje imena datotek in map ter vnose.
- Okvirji z oznako **Opomba** ali **Namig** vsebujejo pomembna dopolnila.

Izraze, kot so *VHDX*, *kontrolna točka* ali *stikalo*, pojasnjuje [Slovar](#glossary) na koncu.
