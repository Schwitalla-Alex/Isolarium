# Namestitev {#installation}

Isolarium je na voljo v dveh oblikah. Obe najdete na strani z izdajami projekta:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Datoteka | Namen |
|---|---|
| `Isolarium-<Version>-Setup.exe` (tudi kot `Isolarium-Setup.exe`) | **Namestitveni program (priporočeno).** Ena datoteka, ki namesti Isolarium samo za vaš uporabniški račun ali za vse uporabnike računalnika. |
| `Isolarium-<Version>-win-x64.zip` | **Brez namestitve (prenosna različica).** Razširite in zaženite. |

Namesto `<Version>` je v imenu datoteke številka različice, na primer `0.3.0`.

## Preverjanje prenosa (priporočeno) {#verifying-the-download-recommended}

Ob vsaki datoteki je na strani z izdajami *kontrolna vsota* (SHA-256). Z njo ugotovite, ali je datoteka prispela do vas popolna in nespremenjena:

1. V Raziskovalcu odprite mapo s preneseno datoteko.
2. Z desno tipko miške kliknite prazno mesto v mapi in izberite **Odpri v terminalu**.
3. Vnesite ta ukaz (z imenom svoje datoteke) in pritisnite tipko Enter:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Prikazani dolgi niz znakov (*zgoščeno vrednost*) primerjajte z vrednostjo na strani z izdajami ali v datoteki `….sha256`. Če se ujemata, je vse v redu.

## Namestitveni program (Setup) {#installer-setup}

Sam namestitveni program se izvaja brez skrbniških pravic. Ne spreminja navideznih računalnikov, trdih diskov, kontrolnih točk ali stikal.

![Namestitveni program se začne s pozdravom in izbiro jezika.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Dobrodošli:** Zaženite `Isolarium-<Version>-Setup.exe`. Namestitveni program uporablja jezik vašega sistema Windows. V polju **Jezik** lahko izberete drugega; pri novi namestitvi velja tudi za Isolarium. Kliknite **Naprej**.
2. **Preverjanje sistema:** Namestitveni program pokaže, kaj je v vašem računalniku pripravljeno: izdaja sistema Windows, Hyper-V, Peskovnik Windows in članstvo v skupini „Skrbniki za Hyper-V“. Preverjanje ničesar ne spremeni in namestitev je mogoča v vsakem primeru.

   ![Preverjanje sistema pokaže, ali sta Hyper-V in Peskovnik Windows pripravljena.](../images/en/16-setup-systempruefung.png){width=13cm}

   Če vaš račun še ni član skupine, namestitveni program ponudi potrditveno polje **Dodaj moj račun v skupino „Skrbniki za Hyper-V“**. Če ga potrdite, nadzor uporabniškega računa po namestitvi enkrat vpraša za potrditev. Članstvo začne veljati šele po odjavi iz sistema Windows in ponovni prijavi.
3. **Vrsta namestitve in mapa:** Izberite, za koga se namesti Isolarium (glejte spodaj).

   ![Na tej strani izberete „Samo zame“ ali „Za vse uporabnike“.](../images/en/20-setup-installationsart.png){width=13cm}

4. **Možnosti:** Izberite, ali naj se ustvarijo bližnjice v meniju Start in na namizju. Povzetek še enkrat prikaže vse. Kliknite **Namesti**.
5. **Končano:** Po nekaj sekundah je Isolarium nameščen in se prikaže v razdelku **Nastavitve** › **Aplikacije** › **Nameščene aplikacije**. Z gumbom **Dokončaj** zaprete namestitveni program.

### Samo zame ali za vse uporabnike? {#just-for-me-or-for-all-users}

| Vrsta namestitve | Mapa | Kaj to pomeni |
|-----|------------|--------|
| **Samo zame** (privzeto izbrano) | `%LOCALAPPDATA%\Programs\Isolarium` (v vašem uporabniškem profilu, mogoče spremeniti) | Skrbniške pravice niso potrebne. Isolarium je na voljo samo vašemu uporabniškemu računu. |
| **Za vse uporabnike** | `C:\Program Files\Isolarium` (fiksna) | Isolarium je na voljo vsem uporabniškim računom v računalniku. Programske datoteke lahko spreminjajo samo skrbniki. Windows med namestitvijo enkrat zahteva skrbniške pravice. |

**Za vse uporabnike** je varnejša izbira, če se bo Isolarium občasno izvajal s skrbniškimi pravicami: mapo v vašem uporabniškem profilu bi lahko spremenili tudi drugi programi brez skrbniških pravic (glejte poglavje [Prvi zagon in pravice](#first-start-and-permissions)).

Poziv nadzora uporabniškega računa pri možnosti **Za vse uporabnike** (in pri dodajanju v skupino) navaja program **Windows PowerShell** podjetja Microsoft. To je namerno: Windows PowerShell najprej kopira namestitveni program v mapo, ki jo lahko spreminjajo samo skrbniki, in ga šele tam zažene s skrbniškimi pravicami. Tako se s skrbniškimi pravicami ne more naložiti nobena datoteka iz vaše mape Prenosi. Pred tem preveri, ali se kopija natančno ujema z namestitvenim programom, ki ste ga zagnali; če je bila datoteka medtem spremenjena, prekine, ne da bi kar koli namestil. Povzetek pred gumbom **Namesti** opozori na ta poziv.

Če je Isolarium že nameščen **samo za vas** in izberete **Za vse uporabnike**, namestitveni program ponudi odstranitev dosedanje namestitve. Vaše nastavitve in profili peskovnika se pri tem ohranijo. Če obdržite obe, se vaša lastna namestitev v meniju Start imenuje „Isolarium (samo zame)“.

## Posodobitev na novo različico {#updating-to-a-new-version}

Prenesite namestitveni program nove različice in ga zaženite. Prepozna obstoječo namestitev skupaj z vrsto namestitve in zamenja programske datoteke v isti mapi. **Vaše nastavitve in profili peskovnika se ohranijo.**

Namestitveni program najprej v celoti razširi novo različico in šele nato zamenja datoteke. Če pri tem kaj ne uspe, je prejšnja različica spet tu, nespremenjena.

Prej zaprite Isolarium. Če se Isolarium še izvaja – tudi v drugem prijavljenem uporabniškem računu –, namestitveni program ničesar ne spremeni in sporoči, zakaj.

## Prenosna različica (ZIP) {#portable-version-zip}

1. Prenesite `Isolarium-<Version>-win-x64.zip` in preverite kontrolno vsoto, kot je opisano zgoraj.
2. Z desno tipko miške kliknite datoteko ZIP in izberite **Ekstrahiraj vse …**. Izberite mapo, na primer `C:\Tools\Isolarium`.
3. V razširjeni mapi zaženite `Isolarium.exe`. Programa ne zaganjajte neposredno iz datoteke ZIP.

Namestitveni program in ZIP uporabljata isto podatkovno mapo. Tako lahko kadar koli preklopite z ene različice na drugo, brez izgube nastavitev.

## Opozorilo „Windows je zaščitil vaš računalnik“ {#warning-windows-protected-your-pc}

Isolarium in namestitveni program nista digitalno podpisana. Ob prvem zagonu zato Windows morda prikaže modro sporočilo **Windows je zaščitil vaš računalnik** (SmartScreen). Kliknite **Več informacij** in nato **Vseeno zaženi** – vendar samo, če se kontrolna vsota datoteke ujema s tisto na strani z izdajami.

## Tiha namestitev (za skrbnike) {#silent-installation-for-administrators}

Za distribucijo programske opreme in skripte namestitveni program namešča tudi brez okna. Rezultat je v izhodni kodi.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language sl] [--log C:\Pot\setup.log]
```

| Možnost | Učinek |
|---|---|
| `--silent` | Namestitev ali posodobitev brez okna. Brez nadaljnje možnosti: samo za račun, ki izvede ukaz. |
| `--all-users` | Za vse uporabnike, v mapo `C:\Program Files\Isolarium`. Ukaz se mora za to že izvajati s skrbniškimi pravicami (na primer kot SYSTEM v distribuciji programske opreme); brez okna ni poziva nadzora uporabniškega računa. |
| `--no-start-menu-shortcut` | Brez bližnjice v meniju Start. |
| `--no-desktop-shortcut` | Brez bližnjice na namizju. |
| `--language <koda>` | Jezik dnevnika in bližnjic, na primer `de` ali `en`. Če račun, ki izvede ukaz, še nima nastavitev, se Isolarium tam zažene tudi v tem jeziku. Brez te možnosti velja jezik sistema Windows. |
| `--log <datoteka>` | Zapiše rezultat in sporočilo v to datoteko. |

Odstranitev je prav tako mogoča tiho, s programom za odstranitev v programski mapi:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Pot\odstranitev.log]
```

Brez `--all-users` ukaz odstrani namestitev „samo zame“ računa, ki ga izvede. Tiha odstranitev nikoli ne izbriše podatkov uporabnikov.

**Izhodne kode:**

| Koda | Pomen |
|---|---|
| `0` | Uspešno. |
| `10` | Isolarium se še izvaja (v računu, ki izvede ukaz). Nič ni bilo spremenjeno. |
| `11` | Isolarium se še izvaja v drugem prijavljenem uporabniškem računu. Nič ni bilo spremenjeno. |
| `12` | Namestitev ni bila najdena (odstranitev). |
| `13` | Manjkajoč ali poškodovan namestitveni paket – na primer je bil namesto namestitvenega programa zagnan program za odstranitev. |
| `14` | Ni pravice pisanja v namestitveno mapo. |
| `15` | Namestitvene mape ni mogoče uporabiti (na primer tuja mapa, ki ni prazna). |
| `16` | Namestitvena datoteka je bila spremenjena med pozivom nadzora uporabniškega računa; iz varnostnih razlogov ni bilo nič nameščeno (samo z oknom). |
| `87` | Neznane ali nedovoljene možnosti. |
| `740` | „Za vse uporabnike“ brez skrbniških pravic. |
| `1223` | Poziv nadzora uporabniškega računa je bil zavrnjen (samo z oknom). |
| `1603` | Druga napaka; podrobnosti v dnevniku (`--log`). |
| `1618` | Trenutno se izvaja drug namestitveni program za Isolarium. |

> **Varnost:** Tiho namestitev za vse uporabnike zaženite samo iz mape, ki jo lahko spreminjajo izključno skrbniki – ne iz mape Prenosi kakega uporabnika. Sicer bi se lahko tuja knjižnica DLL, ki je tam shranjena, naložila s skrbniškimi pravicami. Orodja za distribucijo programske opreme, ki se izvajajo kot SYSTEM, to običajno že izpolnjujejo.
