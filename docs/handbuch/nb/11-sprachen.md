# Språk {#languages}

Isolarium finnes på 25 språk. **Tysk** er originalspråket, **engelsk** er kontrollert manuelt. Alle andre språk er **maskinoversatt** (med en ordliste per språk og en visuell kontroll av dialogboksene), men ikke kontrollert av personer med språket som morsmål.

| Kode | Språk | Eget navn | Skriveretning | Oversettelse |
|---|---|---|---|---|
| de | tysk | Deutsch | venstre → høyre | original |
| en | engelsk | English | venstre → høyre | kontrollert manuelt |
| fr | fransk | Français | venstre → høyre | maskinell |
| es | spansk | Español | venstre → høyre | maskinell |
| it | italiensk | Italiano | venstre → høyre | maskinell |
| pt | portugisisk (Portugal) | Português | venstre → høyre | maskinell |
| nl | nederlandsk | Nederlands | venstre → høyre | maskinell |
| pl | polsk | Polski | venstre → høyre | maskinell |
| sv | svensk | Svenska | venstre → høyre | maskinell |
| da | dansk | Dansk | venstre → høyre | maskinell |
| nb | norsk (bokmål) | Norsk bokmål | venstre → høyre | maskinell |
| fi | finsk | Suomi | venstre → høyre | maskinell |
| cs | tsjekkisk | Čeština | venstre → høyre | maskinell |
| sk | slovakisk | Slovenčina | venstre → høyre | maskinell |
| hu | ungarsk | Magyar | venstre → høyre | maskinell |
| ro | rumensk | Română | venstre → høyre | maskinell |
| el | gresk | Ελληνικά | venstre → høyre | maskinell |
| bg | bulgarsk | Български | venstre → høyre | maskinell |
| hr | kroatisk | Hrvatski | venstre → høyre | maskinell |
| sl | slovensk | Slovenščina | venstre → høyre | maskinell |
| uk | ukrainsk | Українська | venstre → høyre | maskinell |
| ru | russisk | Русский | venstre → høyre | maskinell |
| ar | arabisk | العربية | høyre → venstre | maskinell |
| zh | kinesisk (forenklet) | [中文（简体）]{lang=zh} | venstre → høyre | maskinell |
| ja | japansk | [日本語]{lang=ja} | venstre → høyre | maskinell |

## Språk ved første oppstart {#language-at-the-first-start}

Ved første oppstart retter Isolarium seg etter visningsspråket i Windows. For en regional variant gjelder selve språket – et østerriksk eller sveitsisk Windows på tysk viser altså tysk. Hvis Isolarium ikke støtter språket i Windows, vises grensesnittet på engelsk. Det gjelder også for tradisjonell kinesisk (Taiwan, Hongkong).

## Bytt språk {#changing-the-language}

Nederst til høyre på statuslinjen står knappen med jordkloden og det gjeldende språket. Et klikk åpner listen over alle språk, hvert med sitt eget navn.

![Språkvalget nederst til høyre på statuslinjen.](../images/en/13-sprachmenue.png)

Grensesnittet bytter **umiddelbart**, uten omstart. Det første elementet, **Som systemet**, følger igjen språket i Windows. Isolarium lagrer valget ditt i filen `einstellungen.json` i datamappen `%LOCALAPPDATA%\Isolarium`.

## Arabisk: skriveretning fra høyre mot venstre {#arabic-right-to-left-writing}

På arabisk er hele vinduet speilvendt: Menyer, knapper og listen begynner til høyre. Baner, kommandoer, filnavn, størrelser og tall beholder derimot rekkefølgen fra venstre mot høyre og latinske sifre.

![Oversikten på arabisk – vinduet er speilvendt.](../images/alle/19-uebersicht-arabisch.png)

## Språket i installasjonsprogrammet {#language-of-the-setup}

Installasjonsprogrammet starter på språket i Windows; på den første siden kan du velge et annet. Ved en **ny installasjon** bruker Isolarium dette språket hvis du har endret det. Ved en oppdatering forblir språket som er valgt i Isolarium, uendret. Avinstalleringen vises på språket som er valgt i Isolarium.

## Rapporter oversettelsesfeil {#reporting-translation-errors}

Feil og klønete formuleringer i en oversettelse rapporterer du via **Hjelp** › **Rapporter oversettelsesfeil** eller via merknaden helt nederst i språkmenyen. Isolarium åpner da et forhåndsutfylt skjema på GitHub i nettleseren, der språk og versjon allerede er fylt ut. For å sende det trenger du en gratis GitHub-konto. Rettelser er svært velkomne!
