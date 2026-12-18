# Jazyky {#languages}

Isolarium je k dispozícii v 25 jazykoch. **Nemčina** je pôvodný jazyk, **angličtina** je skontrolovaná ručne. Všetky ostatné jazyky sú **preložené strojovo** (so slovníkom pojmov pre každý jazyk a vizuálnou kontrolou dialógových okien), ale neskontrolovali ich rodení hovoriaci.

| Kód | Jazyk | Vlastný názov | Smer písma | Preklad |
|---|---|---|---|---|
| de | nemčina | Deutsch | zľava doprava | originál |
| en | angličtina | English | zľava doprava | skontrolovaný ručne |
| fr | francúzština | Français | zľava doprava | strojový |
| es | španielčina | Español | zľava doprava | strojový |
| it | taliančina | Italiano | zľava doprava | strojový |
| pt | portugalčina (Portugalsko) | Português | zľava doprava | strojový |
| nl | holandčina | Nederlands | zľava doprava | strojový |
| pl | poľština | Polski | zľava doprava | strojový |
| sv | švédčina | Svenska | zľava doprava | strojový |
| da | dánčina | Dansk | zľava doprava | strojový |
| nb | nórčina (bokmål) | Norsk bokmål | zľava doprava | strojový |
| fi | fínčina | Suomi | zľava doprava | strojový |
| cs | čeština | Čeština | zľava doprava | strojový |
| sk | slovenčina | Slovenčina | zľava doprava | strojový |
| hu | maďarčina | Magyar | zľava doprava | strojový |
| ro | rumunčina | Română | zľava doprava | strojový |
| el | gréčtina | Ελληνικά | zľava doprava | strojový |
| bg | bulharčina | Български | zľava doprava | strojový |
| hr | chorvátčina | Hrvatski | zľava doprava | strojový |
| sl | slovinčina | Slovenščina | zľava doprava | strojový |
| uk | ukrajinčina | Українська | zľava doprava | strojový |
| ru | ruština | Русский | zľava doprava | strojový |
| ar | arabčina | العربية | sprava doľava | strojový |
| zh | čínština (zjednodušená) | [中文（简体）]{lang=zh} | zľava doprava | strojový |
| ja | japončina | [日本語]{lang=ja} | zľava doprava | strojový |

## Jazyk pri prvom spustení {#language-at-the-first-start}

Pri prvom spustení sa Isolarium riadi jazykom zobrazenia systému Windows. Pre regionálnu variantu platí samotný jazyk – rakúsky alebo švajčiarsky Windows teda zobrazí nemčinu. Ak Isolarium jazyk systému Windows nepodporuje, rozhranie sa zobrazí v angličtine. To platí aj pre tradičnú čínštinu (Taiwan, Hongkong).

## Prepnutie jazyka {#changing-the-language}

Vpravo dole v stavovom riadku je tlačidlo so zemeguľou a aktuálnym jazykom. Kliknutím sa otvorí zoznam všetkých jazykov, každý pod svojím vlastným názvom.

![Výber jazyka vpravo dole v stavovom riadku.](../images/en/13-sprachmenue.png)

Rozhranie sa prepne **okamžite**, bez reštartu. Prvá položka **Podľa systému** sa opäť riadi jazykom systému Windows. Váš výber Isolarium uloží do súboru `einstellungen.json` v priečinku s údajmi `%LOCALAPPDATA%\Isolarium`.

## Arabčina: písmo sprava doľava {#arabic-right-to-left-writing}

V arabčine je celé okno zrkadlovo otočené: ponuky, tlačidlá a zoznam sa začínajú vpravo. Cesty, príkazy, názvy súborov, veľkosti a čísla si naopak zachovávajú poradie zľava doprava a latinské číslice.

![Prehľad v arabčine – okno je zrkadlovo otočené.](../images/alle/19-uebersicht-arabisch.png)

## Jazyk inštalátora {#language-of-the-setup}

Inštalátor sa spustí v jazyku systému Windows; na prvej strane môžete vybrať iný. Pri **novej inštalácii** prevezme Isolarium tento jazyk, ak ste ho zmenili. Pri aktualizácii zostane jazyk nastavený v aplikácii Isolarium nezmenený. Odinštalovanie sa zobrazí v jazyku, ktorý je nastavený v aplikácii Isolarium.

## Nahlásenie chyby v preklade {#reporting-translation-errors}

Chyby a nešikovné formulácie v preklade nahlásite cez ponuku **Pomocník** › **Nahlásiť chybu v preklade** alebo cez poznámku úplne dole v ponuke jazykov. Isolarium potom v prehliadači otvorí pripravený formulár na GitHube, v ktorom sú jazyk a verzia už vyplnené. Na odoslanie potrebujete bezplatné konto GitHub. Opravy sú veľmi vítané!
