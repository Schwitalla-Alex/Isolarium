# Jezici {#languages}

Isolarium postoji na 25 jezika. **Njemački** je izvorni jezik, **engleski** je ručno provjeren. Svi ostali jezici **strojno su prevedeni** (s pojmovnikom za svaki jezik i vizualnom provjerom dijaloških okvira), ali ih nisu provjerili izvorni govornici.

| Kod | Jezik | Izvorni naziv | Smjer pisanja | Prijevod |
|---|---|---|---|---|
| de | njemački | Deutsch | slijeva nadesno | izvornik |
| en | engleski | English | slijeva nadesno | ručno provjeren |
| fr | francuski | Français | slijeva nadesno | strojni |
| es | španjolski | Español | slijeva nadesno | strojni |
| it | talijanski | Italiano | slijeva nadesno | strojni |
| pt | portugalski (Portugal) | Português | slijeva nadesno | strojni |
| nl | nizozemski | Nederlands | slijeva nadesno | strojni |
| pl | poljski | Polski | slijeva nadesno | strojni |
| sv | švedski | Svenska | slijeva nadesno | strojni |
| da | danski | Dansk | slijeva nadesno | strojni |
| nb | norveški (bokmål) | Norsk bokmål | slijeva nadesno | strojni |
| fi | finski | Suomi | slijeva nadesno | strojni |
| cs | češki | Čeština | slijeva nadesno | strojni |
| sk | slovački | Slovenčina | slijeva nadesno | strojni |
| hu | mađarski | Magyar | slijeva nadesno | strojni |
| ro | rumunjski | Română | slijeva nadesno | strojni |
| el | grčki | Ελληνικά | slijeva nadesno | strojni |
| bg | bugarski | Български | slijeva nadesno | strojni |
| hr | hrvatski | Hrvatski | slijeva nadesno | strojni |
| sl | slovenski | Slovenščina | slijeva nadesno | strojni |
| uk | ukrajinski | Українська | slijeva nadesno | strojni |
| ru | ruski | Русский | slijeva nadesno | strojni |
| ar | arapski | العربية | zdesna nalijevo | strojni |
| zh | kineski (pojednostavljeni) | [中文（简体）]{lang=zh} | slijeva nadesno | strojni |
| ja | japanski | [日本語]{lang=ja} | slijeva nadesno | strojni |

## Jezik pri prvom pokretanju {#language-at-the-first-start}

Pri prvom pokretanju Isolarium se ravna prema jeziku prikaza sustava Windows. Za regionalnu varijantu vrijedi sam jezik – austrijski ili švicarski Windows na njemačkom stoga prikazuje njemački. Ako Isolarium ne podržava jezik sustava Windows, sučelje se prikazuje na engleskom. To vrijedi i za tradicionalni kineski (Tajvan, Hong Kong).

## Promjena jezika {#changing-the-language}

Dolje desno na traci stanja nalazi se gumb s globusom i trenutačnim jezikom. Klik otvara popis svih jezika, svaki pod svojim izvornim nazivom.

![Odabir jezika dolje desno na traci stanja.](../images/en/13-sprachmenue.png)

Sučelje se mijenja **odmah**, bez ponovnog pokretanja. Prva stavka, **Kao sustav**, ponovno slijedi jezik sustava Windows. Vaš odabir Isolarium sprema u datoteku `einstellungen.json` u mapi podataka `%LOCALAPPDATA%\Isolarium`.

## Arapski: smjer pisanja zdesna nalijevo {#arabic-right-to-left-writing}

Na arapskom je cijeli prozor zrcaljen: izbornici, gumbi i popis počinju zdesna. Putovi, naredbe, nazivi datoteka, veličine i brojevi, nasuprot tome, zadržavaju redoslijed slijeva nadesno i latinične znamenke.

![Pregled na arapskom – prozor je zrcaljen.](../images/alle/19-uebersicht-arabisch.png)

## Jezik instalacijskog programa {#language-of-the-setup}

Instalacijski program pokreće se na jeziku sustava Windows; na prvoj stranici možete odabrati drugi. Pri **novoj instalaciji** Isolarium preuzima taj jezik ako ste ga promijenili. Pri ažuriranju jezik postavljen u programu Isolarium ostaje nepromijenjen. Deinstalacija se prikazuje na jeziku koji je postavljen u programu Isolarium.

## Prijava pogrešaka u prijevodu {#reporting-translation-errors}

Pogreške i nespretne formulacije u prijevodu prijavljujete putem izbornika **Pomoć** › **Prijavi pogrešku u prijevodu** ili putem napomene na samom dnu izbornika jezika. Isolarium tada u pregledniku otvara pripremljeni obrazac na GitHubu u kojem su jezik i verzija već uneseni. Za slanje vam je potreban besplatni račun na GitHubu. Ispravci su vrlo dobrodošli!
