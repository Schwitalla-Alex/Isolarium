# Jeziki {#languages}

Isolarium je na voljo v 25 jezikih. **Nemščina** je izvirni jezik, **angleščina** je ročno preverjena. Vsi drugi jeziki so **strojno prevedeni** (s slovarjem za vsak jezik in vizualnim pregledom pogovornih oken), vendar jih naravni govorci niso pregledali.

| Koda | Jezik | Lastno ime | Smer pisanja | Prevod |
|---|---|---|---|---|
| de | nemščina | Deutsch | levo → desno | izvirnik |
| en | angleščina | English | levo → desno | ročno preverjeno |
| fr | francoščina | Français | levo → desno | strojno |
| es | španščina | Español | levo → desno | strojno |
| it | italijanščina | Italiano | levo → desno | strojno |
| pt | portugalščina (Portugalska) | Português | levo → desno | strojno |
| nl | nizozemščina | Nederlands | levo → desno | strojno |
| pl | poljščina | Polski | levo → desno | strojno |
| sv | švedščina | Svenska | levo → desno | strojno |
| da | danščina | Dansk | levo → desno | strojno |
| nb | norveščina (bokmål) | Norsk bokmål | levo → desno | strojno |
| fi | finščina | Suomi | levo → desno | strojno |
| cs | češčina | Čeština | levo → desno | strojno |
| sk | slovaščina | Slovenčina | levo → desno | strojno |
| hu | madžarščina | Magyar | levo → desno | strojno |
| ro | romunščina | Română | levo → desno | strojno |
| el | grščina | Ελληνικά | levo → desno | strojno |
| bg | bolgarščina | Български | levo → desno | strojno |
| hr | hrvaščina | Hrvatski | levo → desno | strojno |
| sl | slovenščina | Slovenščina | levo → desno | strojno |
| uk | ukrajinščina | Українська | levo → desno | strojno |
| ru | ruščina | Русский | levo → desno | strojno |
| ar | arabščina | العربية | desno → levo | strojno |
| zh | kitajščina (poenostavljena) | [中文（简体）]{lang=zh} | levo → desno | strojno |
| ja | japonščina | [日本語]{lang=ja} | levo → desno | strojno |

## Jezik ob prvem zagonu {#language-at-the-first-start}

Ob prvem zagonu se Isolarium ravna po jeziku prikaza sistema Windows. Za regionalno različico velja jezik sam – avstrijski ali švicarski Windows torej prikaže nemščino. Če Isolarium jezika sistema Windows ne podpira, se uporabniški vmesnik prikaže v angleščini. To velja tudi za tradicionalno kitajščino (Tajvan, Hongkong).

## Preklop jezika {#changing-the-language}

Desno spodaj v vrstici stanja je gumb z globusom in trenutnim jezikom. Klik odpre seznam vseh jezikov, vsakega v njegovem lastnem imenu.

![Izbira jezika desno spodaj v vrstici stanja.](../images/en/13-sprachmenue.png)

Uporabniški vmesnik se preklopi **takoj**, brez ponovnega zagona. Prvi vnos **Kot sistem** spet sledi jeziku sistema Windows. Vašo izbiro Isolarium shrani v datoteko `einstellungen.json` v podatkovni mapi `%LOCALAPPDATA%\Isolarium`.

## Arabščina: pisanje od desne proti levi {#arabic-right-to-left-writing}

V arabščini je celotno okno zrcaljeno: meniji, gumbi in seznam se začnejo na desni. Poti, ukazi, imena datotek, velikosti in številke pa ohranijo zaporedje od leve proti desni in latinične števke.

![Pregled v arabščini – okno je zrcaljeno.](../images/alle/19-uebersicht-arabisch.png)

## Jezik namestitvenega programa {#language-of-the-setup}

Namestitveni program se zažene v jeziku sistema Windows; na prvi strani lahko izberete drugega. Pri **novi namestitvi** Isolarium prevzame ta jezik, če je bil spremenjen. Pri posodobitvi jezik, nastavljen v programu Isolarium, ostane nespremenjen. Odstranitev se prikaže v jeziku, ki je nastavljen v programu Isolarium.

## Prijava napake v prevodu {#reporting-translation-errors}

Napake in okorne formulacije v prevodu prijavite prek menija **Pomoč** › **Prijavi napako v prevodu** ali prek opombe čisto spodaj v meniju jezikov. Isolarium nato v brskalniku odpre pripravljen obrazec v GitHubu, v katerem sta jezik in različica že vnesena. Za pošiljanje potrebujete brezplačen račun GitHub. Popravki so zelo dobrodošli!
