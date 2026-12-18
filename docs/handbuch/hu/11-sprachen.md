# Nyelvek {#languages}

Az Isolarium 25 nyelven érhető el. A **német** az eredeti nyelv, az **angol** kézzel ellenőrzött. Az összes többi nyelv **gépi fordítás** (nyelvenkénti szójegyzékkel és a párbeszédpanelek szemrevételezéses ellenőrzésével), de anyanyelvi beszélők nem ellenőrizték.

| Kód | Nyelv | Saját név | Írásirány | Fordítás |
|---|---|---|---|---|
| de | német | Deutsch | bal → jobb | eredeti |
| en | angol | English | bal → jobb | kézzel ellenőrzött |
| fr | francia | Français | bal → jobb | gépi |
| es | spanyol | Español | bal → jobb | gépi |
| it | olasz | Italiano | bal → jobb | gépi |
| pt | portugál (Portugália) | Português | bal → jobb | gépi |
| nl | holland | Nederlands | bal → jobb | gépi |
| pl | lengyel | Polski | bal → jobb | gépi |
| sv | svéd | Svenska | bal → jobb | gépi |
| da | dán | Dansk | bal → jobb | gépi |
| nb | norvég (bokmål) | Norsk bokmål | bal → jobb | gépi |
| fi | finn | Suomi | bal → jobb | gépi |
| cs | cseh | Čeština | bal → jobb | gépi |
| sk | szlovák | Slovenčina | bal → jobb | gépi |
| hu | magyar | Magyar | bal → jobb | gépi |
| ro | román | Română | bal → jobb | gépi |
| el | görög | Ελληνικά | bal → jobb | gépi |
| bg | bolgár | Български | bal → jobb | gépi |
| hr | horvát | Hrvatski | bal → jobb | gépi |
| sl | szlovén | Slovenščina | bal → jobb | gépi |
| uk | ukrán | Українська | bal → jobb | gépi |
| ru | orosz | Русский | bal → jobb | gépi |
| ar | arab | العربية | jobb → bal | gépi |
| zh | kínai (egyszerűsített) | [中文（简体）]{lang=zh} | bal → jobb | gépi |
| ja | japán | [日本語]{lang=ja} | bal → jobb | gépi |

## Nyelv az első indításkor {#language-at-the-first-start}

Az első indításkor az Isolarium a Windows megjelenítési nyelvéhez igazodik. Regionális változat esetén maga a nyelv érvényes – egy osztrák vagy svájci Windows esetén tehát német jelenik meg. Ha az Isolarium nem támogatja a Windows nyelvét, a felhasználói felület angolul jelenik meg. Ez a hagyományos kínaira (Tajvan, Hongkong) is vonatkozik.

## A nyelv váltása {#changing-the-language}

Jobbra lent, az állapotsoron található a földgömbös gomb az aktuális nyelvvel. Egy kattintással megnyílik az összes nyelv listája, mindegyik a saját nevén.

![A nyelvválasztó jobbra lent az állapotsoron.](../images/en/13-sprachmenue.png)

A felhasználói felület **azonnal** vált, újraindítás nélkül. Az első bejegyzés, a **Rendszer szerint**, ismét a Windows nyelvét követi. A választást az Isolarium az `einstellungen.json` fájlba menti, a `%LOCALAPPDATA%\Isolarium` adatmappában.

## Arab: jobbról balra írás {#arabic-right-to-left-writing}

Arab nyelven az egész ablak tükrözött: a menük, a gombok és a lista jobbról kezdődnek. Az elérési utak, parancsok, fájlnevek, méretek és számok viszont megtartják a balról jobbra haladó sorrendjüket és a latin számjegyeket.

![Az áttekintés arabul – az ablak tükrözött.](../images/alle/19-uebersicht-arabisch.png)

## A telepítő nyelve {#language-of-the-setup}

A telepítő a Windows nyelvén indul; az első oldalon másik nyelvet is választhat. **Új telepítés** esetén az Isolarium ezt a nyelvet veszi át, ha megváltoztatta. Frissítéskor az Isolarium programban beállított nyelv változatlan marad. Az eltávolítás az Isolarium programban beállított nyelven jelenik meg.

## Fordítási hibák bejelentése {#reporting-translation-errors}

A fordítás hibáit és döcögős megfogalmazásait a **Súgó** › **Fordítási hiba bejelentése** menüponttal vagy a nyelvi menü legalján található megjegyzésen keresztül jelentheti be. Az Isolarium ekkor a böngészőben megnyit egy előkészített űrlapot a GitHub oldalon, amelyben a nyelv és a verzió már ki van töltve. A beküldéshez ingyenes GitHub-fiókra van szüksége. A javításokat nagyon szívesen fogadjuk!
