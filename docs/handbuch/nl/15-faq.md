# Veelgestelde vragen {#frequently-asked-questions}

**Kost Isolarium iets?**
Nee. Isolarium is vrije software onder de Apache-licentie 2.0 en blijft gratis – zonder reclame en zonder abonnement.

**Werkt Isolarium onder Windows 11 Home?**
Nee. Windows 11 Home bevat geen Hyper-V en geen Windows Sandbox. Isolarium kan er wel worden geïnstalleerd, maar kan daar niets beheren.

**Heb ik administratorrechten nodig?**
Voor de installatie “Alleen voor mij” niet; de installatie “Voor alle gebruikers” vraagt er één keer om. Voor het werken met VM’s heb je administratorrechten nodig of het lidmaatschap van de groep “Hyper-V-administrators” (aanbevolen). De sandbox werkt zonder beide.

**Wijzigt Isolarium mijn bestaande VM’s?**
Alleen als je daar uitdrukkelijk opdracht toe geeft, bijvoorbeeld met **Starten**, **Controlepunt toepassen** of **Verwijderen**. Vóór elke stap die iets verwijdert of overschrijft, vraagt Isolarium om bevestiging.

**Kan ik Hyper-V-beheer blijven gebruiken?**
Ja. Isolarium werkt met dezelfde VM’s als Hyper-V-beheer. Wijzigingen in een van beide programma’s zijn in het andere te zien na de volgende vernieuwing.

**Wat is het verschil tussen een VM en de sandbox?**
Een VM is een blijvende computer: wat je erin installeert, blijft behouden. Hij kan elk besturingssysteem hebben. De sandbox is altijd een nieuwe Windows die bij het stoppen spoorloos verdwijnt – ideaal voor eenmalige, riskante dingen.

**Blijven mijn bestanden uit de sandbox behouden?**
Alleen als je ze opslaat in een gedeelde map **met schrijftoegang**. Al het andere verdwijnt bij het stoppen van de sandbox.

**Kan ik twee sandboxes tegelijk starten?**
Nee, Windows staat maar één sandbox tegelijk toe.

**Waar slaat Isolarium mijn instellingen op?**
In de map `%LOCALAPPDATA%\Isolarium`. Zie het hoofdstuk [Verwijderen en gegevensmap](#uninstalling-and-the-data-folder).

**Kan ik Isolarium op een USB-stick meenemen?**
De draagbare versie (ZIP) draait zonder installatie. De instellingen staan echter altijd in het gebruikersprofiel van de betreffende computer.

**Stuurt Isolarium gegevens naar internet?**
Nee. Isolarium bevat geen telemetrie. Isolarium gaat alleen online als je zelf iets in gang zet – bijvoorbeeld **Vertaalfout melden** (opent de browser) of de installatie van Disk2vhd of qemu-img met winget.

**Is Isolarium ook in het Nederlands beschikbaar?**
Ja – Isolarium is beschikbaar in 25 talen, waaronder Nederlands (machinaal vertaald) en Engels (handmatig gecontroleerd). Je wisselt van taal rechtsonder in de statusbalk (zie het hoofdstuk [Talen](#languages)).
