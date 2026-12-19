# Vanliga frågor {#frequently-asked-questions}

**Kostar Isolarium något?**
Nej. Isolarium är fri programvara under Apache License 2.0 och förblir kostnadsfritt – utan reklam och utan prenumeration.

**Fungerar Isolarium i Windows 11 Home?**
Nej. Windows 11 Home innehåller varken Hyper-V eller Windows-sandlåda. Isolarium kan visserligen installeras, men kan inte hantera något där.

**Behöver jag administratörsbehörighet?**
Inte för installationen ”Endast för mig”; installationen ”För alla användare” frågar efter det en gång. För att arbeta med virtuella datorer behöver du antingen administratörsbehörighet eller medlemskap i gruppen ”Hyper-V-administratörer” (rekommenderas). Sandlådan fungerar utan båda.

**Ändrar Isolarium mina befintliga virtuella datorer?**
Bara när du uttryckligen ber om det, till exempel med **Starta**, **Tillämpa kontrollpunkt** eller **Ta bort**. Före varje steg som tar bort eller skriver över något frågar Isolarium först.

**Kan jag fortfarande använda Hyper-V-hanteraren?**
Ja. Isolarium arbetar med samma virtuella datorer som Hyper-V-hanteraren. Ändringar i det ena programmet syns i det andra efter nästa uppdatering.

**Vad är skillnaden mellan en virtuell dator och sandlådan?**
En virtuell dator är en permanent dator: det du installerar i den finns kvar. Den kan ha vilket operativsystem som helst. Sandlådan är alltid ett nytt Windows som försvinner spårlöst när den stoppas – perfekt för engångsuppgifter som är riskfyllda.

**Finns mina filer från sandlådan kvar?**
Bara om du sparar dem i en delad mapp **med skrivåtkomst**. Allt annat försvinner när sandlådan stoppas.

**Kan jag starta två sandlådor samtidigt?**
Nej, Windows tillåter bara en sandlåda åt gången.

**Var sparar Isolarium mina inställningar?**
I mappen `%LOCALAPPDATA%\Isolarium`. Se kapitlet [Avinstallation och datamapp](#uninstalling-and-the-data-folder).

**Kan jag ta med mig Isolarium på ett USB-minne?**
Den portabla versionen (ZIP) körs utan installation. Inställningarna sparas dock alltid i användarprofilen på respektive dator.

**Skickar Isolarium data till internet?**
Nej. Isolarium innehåller ingen telemetri. Programmet går bara ut på internet när du själv startar något – till exempel **Rapportera ett översättningsfel** (öppnar webbläsaren) eller installationen av Disk2vhd eller qemu-img med winget.

**Finns Isolarium även på svenska?**
Ja – Isolarium finns på 25 språk, bland annat svenska (maskinöversatt) och engelska (granskad manuellt). Du byter språk längst ned till höger i statusfältet (se kapitlet [Språk](#languages)).
