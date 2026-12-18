# Sprog {#languages}

Isolarium findes på 25 sprog. **Tysk** er originalsproget, **engelsk** er kontrolleret manuelt. Alle andre sprog er **maskinoversat** (med en ordliste for hvert sprog og en visuel kontrol af dialogboksene), men ikke kontrolleret af personer med sproget som modersmål.

| Kode | Sprog | Eget navn | Skriveretning | Oversættelse |
|---|---|---|---|---|
| de | tysk | Deutsch | venstre → højre | original |
| en | engelsk | English | venstre → højre | kontrolleret manuelt |
| fr | fransk | Français | venstre → højre | maskinel |
| es | spansk | Español | venstre → højre | maskinel |
| it | italiensk | Italiano | venstre → højre | maskinel |
| pt | portugisisk (Portugal) | Português | venstre → højre | maskinel |
| nl | nederlandsk | Nederlands | venstre → højre | maskinel |
| pl | polsk | Polski | venstre → højre | maskinel |
| sv | svensk | Svenska | venstre → højre | maskinel |
| da | dansk | Dansk | venstre → højre | maskinel |
| nb | norsk (bokmål) | Norsk bokmål | venstre → højre | maskinel |
| fi | finsk | Suomi | venstre → højre | maskinel |
| cs | tjekkisk | Čeština | venstre → højre | maskinel |
| sk | slovakisk | Slovenčina | venstre → højre | maskinel |
| hu | ungarsk | Magyar | venstre → højre | maskinel |
| ro | rumænsk | Română | venstre → højre | maskinel |
| el | græsk | Ελληνικά | venstre → højre | maskinel |
| bg | bulgarsk | Български | venstre → højre | maskinel |
| hr | kroatisk | Hrvatski | venstre → højre | maskinel |
| sl | slovensk | Slovenščina | venstre → højre | maskinel |
| uk | ukrainsk | Українська | venstre → højre | maskinel |
| ru | russisk | Русский | venstre → højre | maskinel |
| ar | arabisk | العربية | højre → venstre | maskinel |
| zh | kinesisk (forenklet) | [中文（简体）]{lang=zh} | venstre → højre | maskinel |
| ja | japansk | [日本語]{lang=ja} | venstre → højre | maskinel |

## Sprog ved første start {#language-at-the-first-start}

Ved første start retter Isolarium sig efter visningssproget i Windows. For en regional variant gælder selve sproget – et østrigsk eller schweizisk Windows viser altså tysk. Hvis Isolarium ikke understøtter sproget i Windows, vises brugerfladen på engelsk. Det gælder også for traditionelt kinesisk (Taiwan, Hongkong).

## Skift sprog {#changing-the-language}

Nederst til højre på statuslinjen står knappen med globussen og det aktuelle sprog. Et klik åbner listen over alle sprog, hver med sit eget navn.

![Sprogvalget nederst til højre på statuslinjen.](../images/en/13-sprachmenue.png)

Brugerfladen skifter **med det samme** uden genstart. Det første punkt, **Som systemet**, følger igen sproget i Windows. Isolarium gemmer dit valg i filen `einstellungen.json` i datamappen `%LOCALAPPDATA%\Isolarium`.

## Arabisk: skriveretning fra højre mod venstre {#arabic-right-to-left-writing}

På arabisk er hele vinduet spejlvendt: Menuer, knapper og liste begynder til højre. Stier, kommandoer, filnavne, størrelser og tal beholder derimod deres rækkefølge fra venstre mod højre og latinske cifre.

![Oversigten på arabisk – vinduet er spejlvendt.](../images/alle/19-uebersicht-arabisch.png)

## Installationsprogrammets sprog {#language-of-the-setup}

Installationsprogrammet starter på samme sprog som Windows; på den første side kan du vælge et andet. Ved en **ny installation** overtager Isolarium dette sprog, hvis du har ændret det. Ved en opdatering forbliver det sprog, der er indstillet i Isolarium, uændret. Afinstallationen vises på det sprog, der er indstillet i Isolarium.

## Rapportér oversættelsesfejl {#reporting-translation-errors}

Fejl og klodsede formuleringer i en oversættelse rapporterer du via **Hjælp** › **Rapportér en oversættelsesfejl** eller via bemærkningen helt nederst i sprogmenuen. Isolarium åbner så en forberedt formular på GitHub i browseren, hvor sprog og version allerede er udfyldt. For at sende den skal du have en gratis GitHub-konto. Rettelser er meget velkomne!
