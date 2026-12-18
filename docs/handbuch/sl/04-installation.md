# Namestitev {#installation}

Isolarium je na voljo v dveh oblikah. Obe najdete na strani z izdajami projekta:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Datoteka | Namen |
|---|---|
| `Isolarium-<Version>-Setup.exe` (tudi kot `Isolarium-Setup.exe`) | **Namestitveni program (priporočeno).** Ena datoteka, ki namesti Isolarium za vaš uporabniški račun. |
| `Isolarium-<Version>-win-x64.zip` | **Brez namestitve (prenosna različica).** Razširite in zaženite. |

Namesto `<Version>` je v imenu datoteke številka različice, na primer `0.2.4`.

## Preverjanje prenosa (priporočeno) {#verifying-the-download-recommended}

Ob vsaki datoteki je na strani z izdajami *kontrolna vsota* (SHA-256). Z njo ugotovite, ali je datoteka prispela do vas popolna in nespremenjena:

1. V Raziskovalcu odprite mapo s preneseno datoteko.
2. Z desno tipko miške kliknite prazno mesto v mapi in izberite **Odpri v terminalu**.
3. Vnesite ta ukaz (z imenom svoje datoteke) in pritisnite tipko Enter:

   ```
   Get-FileHash .\Isolarium-0.2.4-Setup.exe -Algorithm SHA256
   ```

4. Prikazani dolgi niz znakov (*zgoščeno vrednost*) primerjajte z vrednostjo na strani z izdajami ali v datoteki `….sha256`. Če se ujemata, je vse v redu.

## Namestitveni program (Setup) {#installer-setup}

Namestitveni program **ne potrebuje skrbniških pravic**: Isolarium se namesti samo za vaš uporabniški račun. Ne spreminja navideznih računalnikov, trdih diskov, kontrolnih točk ali stikal.

![Namestitveni program se začne s pozdravom in izbiro jezika.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Dobrodošli:** Zaženite `Isolarium-<Version>-Setup.exe`. Namestitveni program uporablja jezik vašega sistema Windows. V polju **Jezik** lahko izberete drugega; pri novi namestitvi velja tudi za Isolarium. Kliknite **Naprej**.
2. **Preverjanje sistema:** Namestitveni program pokaže, kaj je v vašem računalniku pripravljeno: izdaja sistema Windows, Hyper-V, Peskovnik Windows in članstvo v skupini „Skrbniki za Hyper-V“. Preverjanje ničesar ne spremeni in namestitev je mogoča v vsakem primeru.

   ![Preverjanje sistema pokaže, ali sta Hyper-V in Peskovnik Windows pripravljena.](../images/en/16-setup-systempruefung.png){width=13cm}

   Če vaš račun še ni član skupine, namestitveni program ponudi potrditveno polje **Dodaj moj račun v skupino „Skrbniki za Hyper-V“**. Če ga potrdite, nadzor uporabniškega računa po namestitvi enkrat vpraša za potrditev. Članstvo začne veljati šele po odjavi iz sistema Windows in ponovni prijavi.
3. **Namestitvena mapa:** Privzeta je `%LOCALAPPDATA%\Programs\Isolarium` (mapa v vašem uporabniškem profilu). Najbolje jo obdržite.
4. **Možnosti:** Izberite, ali naj se ustvarijo bližnjice v meniju Start in na namizju. Povzetek še enkrat prikaže vse. Kliknite **Namesti**.
5. **Končano:** Po nekaj sekundah je Isolarium nameščen in se prikaže v razdelku **Nastavitve** › **Aplikacije** › **Nameščene aplikacije**. Z gumbom **Dokončaj** zaprete namestitveni program.

## Posodobitev na novo različico {#updating-to-a-new-version}

Prenesite namestitveni program nove različice in ga zaženite. Prepozna obstoječo namestitev in zamenja programske datoteke. **Vaše nastavitve in profili peskovnika se ohranijo.** Prej zaprite Isolarium – namestitveni program vas opozori, če se še izvaja.

## Prenosna različica (ZIP) {#portable-version-zip}

1. Prenesite `Isolarium-<Version>-win-x64.zip` in preverite kontrolno vsoto, kot je opisano zgoraj.
2. Z desno tipko miške kliknite datoteko ZIP in izberite **Ekstrahiraj vse …**. Izberite mapo, na primer `C:\Tools\Isolarium`.
3. V razširjeni mapi zaženite `Isolarium.exe`. Programa ne zaganjajte neposredno iz datoteke ZIP.

Namestitveni program in ZIP uporabljata isto podatkovno mapo. Tako lahko kadar koli preklopite z ene različice na drugo, brez izgube nastavitev.

## Opozorilo „Windows je zaščitil vaš računalnik“ {#warning-windows-protected-your-pc}

Isolarium in namestitveni program nista digitalno podpisana. Ob prvem zagonu zato Windows morda prikaže modro sporočilo **Windows je zaščitil vaš računalnik** (SmartScreen). Kliknite **Več informacij** in nato **Vseeno zaženi** – vendar samo, če se kontrolna vsota datoteke ujema s tisto na strani z izdajami.
