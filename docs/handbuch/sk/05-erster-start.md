# Prvé spustenie a práva {#first-start-and-permissions}

Spustite Isolarium z ponuky Štart alebo pomocou odkazu na pracovnej ploche.

Hyper-V môžu v systéme Windows ovládať iba dve skupiny používateľov:

- **správcovia** – vtedy musí Isolarium bežať „ako správca“ a Kontrola používateľských kont sa pýta pri každom spustení, alebo
- členovia skupiny **„Správcovia technológie Hyper-V“** – vtedy sa Isolarium spustí úplne normálne, bez výzvy.

Odporúčaný spôsob je skupina. Najjednoduchšie je pridať svoje konto v inštalátore (políčko pri kontrole systému, pozrite si kapitolu [Inštalácia](#installation)) a potom sa raz odhlásiť zo systému Windows a znova sa prihlásiť.

## Hlásenie „Žiadne oprávnenie pre Hyper-V“ {#the-no-permission-for-hyper-v-message}

Ak pri spustení chýbajú práva, Isolarium zobrazí toto hlásenie:

![Bez práv pre Hyper-V Isolarium pri spustení vysvetlí, čo treba urobiť.](../images/en/17-rechte-fenster.png){width=12cm}

Máte tri možnosti:

- **Reštartovať ako správca** – Isolarium sa znova spustí s právami správcu; Windows požiada o váš súhlas.
- **Napriek tomu pokračovať** – Isolarium sa otvorí bez prístupu k Hyper-V. Profily sandboxu a obrazy systému môžete aj tak používať; virtuálne počítače sa nezobrazia.
- **Ukončiť** – Isolarium sa zatvorí.

> **Odporúčanie:** Ak je Isolarium nainštalované iba pre vaše používateľské konto (inštalátor s voľbou „Iba pre mňa“ alebo ZIP vo vlastnom priečinku), hlásenie odporúča skupinu namiesto práv správcu. Dôvod: Priečinok programu by mohli zmeniť aj iné programy bez práv správcu – pri spustení s právami správcu by takáto zmena bežala s plnými právami. V tomto prípade spustite inštalátor znova a začiarknite v ňom políčko pre skupinu. Alebo nainštalujte Isolarium inštalátorom s voľbou **Pre všetkých používateľov**: programové súbory potom môžu meniť iba správcovia (pozrite si kapitolu [Inštalácia](#installation)).

> **Tip:** Ak ste práve boli pridaní do skupiny a hlásenie sa napriek tomu zobrazí, raz sa odhláste zo systému Windows a znova sa prihláste. Až potom začne členstvo platiť.

Na firemných počítačoch o tom, kto sa stane členom skupiny, spravidla rozhoduje oddelenie IT.
