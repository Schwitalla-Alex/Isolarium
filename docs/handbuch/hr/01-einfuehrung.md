# Što je Isolarium? {#what-is-isolarium}

Isolarium je besplatni program za Windows 11 pomoću kojeg možete jednostavno upravljati dvjema ugrađenim značajkama sustava Windows:

- **Hyper-V** – omogućuje izvođenje potpunih *virtualnih strojeva* (skraćeno VM) na vašem računalu, odnosno drugog (trećeg, četvrtog …) računala u prozoru. Virtualni stroj prikladan je za isprobavanje drugog operacijskog sustava, testiranje programa ili za izolirano radno okruženje koje se zadržava.
- **Windows Sandbox** – novo, prazno okruženje sustava Windows koje nakon zatvaranja nestaje bez traga. Idealno za sigurno otvaranje nepoznate datoteke ili programa.

Obje značajke dio su sustava Windows, no bez pomoćnih alata njima se može upravljati samo putem pomalo nepreglednog upravljanja sustavom Hyper-V ili naredbama u PowerShellu. Isolarium sve objedinjuje u **jednom prozoru** i u svakom koraku objašnjava što se događa. Za to vam **nije potrebno znanje PowerShella**.

Što Isolarium može:

- stvarati, pokretati, isključivati, povezivati i brisati virtualne strojeve,
- stvarati, primjenjivati i brisati *kontrolne točke* (točke vraćanja) virtualnog stroja,
- stvarati profile za Windows Sandbox – sa zajedničkim mapama, pristupom internetu i drugim postavkama,
- preuzimati virtualne strojeve iz programa **VirtualBox** ili **VMware** i uvoziti postojeće **izvoze sustava Hyper-V**,
- pomoću stavke **Slika sustava** stvoriti sliku pokrenutog sustava Windows koja se poslije može dalje izvoditi kao virtualni stroj.

> **Napomena:** Isolarium ne mijenja ništa na vašim virtualnim strojevima, tvrdim diskovima ili postavkama bez vaše izričite potvrde. Prije svakog koraka koji nešto briše ili prepisuje program traži potvrdu.

## O ovom priručniku {#about-this-manual}

Priručnik opisuje Isolarium u verziji navedenoj na naslovnoj stranici. Slike prikazuju englesko sučelje u svijetloj temi (još nema slika na hrvatskom); crvene brojke na slikama pomažu povezati elemente s opisima u tekstu. Nazivi koji počinju s **TEST-** primjeri su; vaši vlastiti unosi zovu se drukčije. Osobni podaci na slikama zamijenjeni su rezerviranim mjestima: „User“ za korisničko ime i „PC01“ za naziv računala.

Načini pisanja u ovom priručniku:

- **Podebljano** su napisani gumbi, stavke izbornika i polja onako kako se zovu u programu Isolarium, npr. **Novo** › **Sandbox**.
- Znak › razdvaja korake u izborniku.
- `Strojopisom` su označeni nazivi datoteka i mapa te unosi.
- Okviri s oznakom **Napomena** ili **Savjet** sadrže važne dopune.

Pojmove kao što su *VHDX*, *kontrolna točka* ili *prekidač* objašnjava [Pojmovnik](#glossary) na kraju.
