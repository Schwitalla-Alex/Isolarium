# Jazyky {#languages}

Isolarium je k dispozici v 25 jazycích. **Němčina** je původní jazyk, **angličtina** je ručně zkontrolovaná. Všechny ostatní jazyky jsou **přeloženy strojově** (se slovníkem pojmů pro každý jazyk a vizuální kontrolou dialogových oken), ale nezkontrolovali je rodilí mluvčí.

| Kód | Jazyk | Vlastní název | Směr písma | Překlad |
|---|---|---|---|---|
| de | němčina | Deutsch | zleva doprava | originál |
| en | angličtina | English | zleva doprava | ručně zkontrolováno |
| fr | francouzština | Français | zleva doprava | strojový |
| es | španělština | Español | zleva doprava | strojový |
| it | italština | Italiano | zleva doprava | strojový |
| pt | portugalština (Portugalsko) | Português | zleva doprava | strojový |
| nl | nizozemština | Nederlands | zleva doprava | strojový |
| pl | polština | Polski | zleva doprava | strojový |
| sv | švédština | Svenska | zleva doprava | strojový |
| da | dánština | Dansk | zleva doprava | strojový |
| nb | norština (bokmål) | Norsk bokmål | zleva doprava | strojový |
| fi | finština | Suomi | zleva doprava | strojový |
| cs | čeština | Čeština | zleva doprava | strojový |
| sk | slovenština | Slovenčina | zleva doprava | strojový |
| hu | maďarština | Magyar | zleva doprava | strojový |
| ro | rumunština | Română | zleva doprava | strojový |
| el | řečtina | Ελληνικά | zleva doprava | strojový |
| bg | bulharština | Български | zleva doprava | strojový |
| hr | chorvatština | Hrvatski | zleva doprava | strojový |
| sl | slovinština | Slovenščina | zleva doprava | strojový |
| uk | ukrajinština | Українська | zleva doprava | strojový |
| ru | ruština | Русский | zleva doprava | strojový |
| ar | arabština | العربية | zprava doleva | strojový |
| zh | čínština (zjednodušená) | [中文（简体）]{lang=zh} | zleva doprava | strojový |
| ja | japonština | [日本語]{lang=ja} | zleva doprava | strojový |

## Jazyk při prvním spuštění {#language-at-the-first-start}

Při prvním spuštění se Isolarium řídí jazykem zobrazení systému Windows. Pro regionální variantu platí samotný jazyk – rakouský nebo švýcarský Windows tedy zobrazí němčinu. Pokud Isolarium jazyk systému Windows nepodporuje, zobrazí se rozhraní v angličtině. To platí i pro tradiční čínštinu (Tchaj-wan, Hongkong).

## Přepnutí jazyka {#changing-the-language}

Vpravo dole na stavovém řádku je tlačítko se zeměkoulí a aktuálním jazykem. Kliknutím se otevře seznam všech jazyků, každý pod svým vlastním názvem.

![Výběr jazyka vpravo dole na stavovém řádku.](../images/en/13-sprachmenue.png)

Rozhraní se přepne **okamžitě**, bez restartu. První položka **Podle systému** opět sleduje jazyk systému Windows. Vaši volbu Isolarium uloží do souboru `einstellungen.json` ve složce dat `%LOCALAPPDATA%\Isolarium`.

## Arabština: směr písma zprava doleva {#arabic-right-to-left-writing}

V arabštině je celé okno zrcadlově převrácené: nabídky, tlačítka a seznam začínají vpravo. Cesty, příkazy, názvy souborů, velikosti a čísla si naopak zachovávají pořadí zleva doprava a latinské číslice.

![Přehled v arabštině – okno je zrcadlově převrácené.](../images/alle/19-uebersicht-arabisch.png)

## Jazyk instalačního programu {#language-of-the-setup}

Instalační program se spustí v jazyce systému Windows; na první stránce můžete zvolit jiný. Při **nové instalaci** převezme Isolarium tento jazyk, pokud jste ho změnili. Při aktualizaci zůstane jazyk nastavený v Isolarium beze změny. Odinstalace se zobrazí v jazyce, který je nastaven v Isolarium.

## Nahlášení chyby v překladu {#reporting-translation-errors}

Chyby a neobratné formulace v překladu nahlásíte pomocí nabídky **Nápověda** › **Nahlásit chybu v překladu** nebo pomocí upozornění úplně dole v nabídce jazyků. Isolarium pak v prohlížeči otevře připravený formulář na GitHubu, ve kterém jsou jazyk a verze už vyplněny. K odeslání potřebujete bezplatný účet GitHub. Opravy jsou velmi vítány!
