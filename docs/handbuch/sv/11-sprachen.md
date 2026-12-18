# Språk {#languages}

Isolarium finns på 25 språk. **Tyska** är originalspråket, **engelska** är granskad manuellt. Alla andra språk är **maskinöversatta** (med en ordlista per språk och en visuell kontroll av dialogrutorna), men inte granskade av personer med språket som modersmål.

| Kod | Språk | Eget namn | Skrivriktning | Översättning |
|---|---|---|---|---|
| de | tyska | Deutsch | vänster → höger | original |
| en | engelska | English | vänster → höger | granskad manuellt |
| fr | franska | Français | vänster → höger | maskinell |
| es | spanska | Español | vänster → höger | maskinell |
| it | italienska | Italiano | vänster → höger | maskinell |
| pt | portugisiska (Portugal) | Português | vänster → höger | maskinell |
| nl | nederländska | Nederlands | vänster → höger | maskinell |
| pl | polska | Polski | vänster → höger | maskinell |
| sv | svenska | Svenska | vänster → höger | maskinell |
| da | danska | Dansk | vänster → höger | maskinell |
| nb | norska (bokmål) | Norsk bokmål | vänster → höger | maskinell |
| fi | finska | Suomi | vänster → höger | maskinell |
| cs | tjeckiska | Čeština | vänster → höger | maskinell |
| sk | slovakiska | Slovenčina | vänster → höger | maskinell |
| hu | ungerska | Magyar | vänster → höger | maskinell |
| ro | rumänska | Română | vänster → höger | maskinell |
| el | grekiska | Ελληνικά | vänster → höger | maskinell |
| bg | bulgariska | Български | vänster → höger | maskinell |
| hr | kroatiska | Hrvatski | vänster → höger | maskinell |
| sl | slovenska | Slovenščina | vänster → höger | maskinell |
| uk | ukrainska | Українська | vänster → höger | maskinell |
| ru | ryska | Русский | vänster → höger | maskinell |
| ar | arabiska | العربية | höger → vänster | maskinell |
| zh | kinesiska (förenklad) | [中文（简体）]{lang=zh} | vänster → höger | maskinell |
| ja | japanska | [日本語]{lang=ja} | vänster → höger | maskinell |

## Språk vid första starten {#language-at-the-first-start}

Vid första starten följer Isolarium visningsspråket i Windows. För en regional variant gäller själva språket – ett österrikiskt eller schweiziskt Windows på tyska visar alltså tyska. Om Isolarium inte stöder språket i Windows visas användargränssnittet på engelska. Det gäller även traditionell kinesiska (Taiwan, Hongkong).

## Byta språk {#changing-the-language}

Längst ned till höger i statusfältet finns knappen med jordgloben och det aktuella språket. Ett klick öppnar listan över alla språk, vart och ett med sitt eget namn.

![Språkvalet längst ned till höger i statusfältet.](../images/en/13-sprachmenue.png)

Användargränssnittet byts **direkt**, utan omstart. Det första alternativet, **Som systemet**, följer återigen språket i Windows. Isolarium sparar ditt val i filen `einstellungen.json` i datamappen `%LOCALAPPDATA%\Isolarium`.

## Arabiska: skrivriktning från höger till vänster {#arabic-right-to-left-writing}

På arabiska är hela fönstret spegelvänt: menyer, knappar och listan börjar till höger. Sökvägar, kommandon, filnamn, storlekar och tal behåller däremot sin ordning från vänster till höger och latinska siffror.

![Översikten på arabiska – fönstret är spegelvänt.](../images/alle/19-uebersicht-arabisch.png)

## Installationsprogrammets språk {#language-of-the-setup}

Installationsprogrammet startar på samma språk som Windows; på den första sidan kan du välja ett annat. Vid en **ny installation** tar Isolarium över det språket, om du har ändrat det. Vid en uppdatering förblir språket som är inställt i Isolarium oförändrat. Avinstallationen visas på det språk som är inställt i Isolarium.

## Rapportera översättningsfel {#reporting-translation-errors}

Fel och klumpiga formuleringar i en översättning rapporterar du via **Hjälp** › **Rapportera ett översättningsfel** eller via meddelandet längst ned i språkmenyn. Isolarium öppnar då ett förberett formulär på GitHub i webbläsaren, där språk och version redan är ifyllda. För att skicka det behöver du ett kostnadsfritt GitHub-konto. Rättelser är mycket välkomna!
