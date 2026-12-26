# Instalacija {#installation}

Isolarium postoji u dva oblika. Oba ćete pronaći na stranici izdanja projekta:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Datoteka | Namjena |
|---|---|
| `Isolarium-<Version>-Setup.exe` (i kao `Isolarium-Setup.exe`) | **Instalacijski program (preporučeno).** Jedna datoteka, instalira Isolarium samo za vaš korisnički račun ili za sve korisnike računala. |
| `Isolarium-<Version>-win-x64.zip` | **Bez instalacije (prijenosna verzija).** Raspakirajte i pokrenite. |

Umjesto `<Version>` u nazivu datoteke stoji broj verzije, npr. `0.3.0`.

## Provjera preuzimanja (preporučeno) {#verifying-the-download-recommended}

Uz svaku datoteku na stranici izdanja nalazi se *kontrolni zbroj* (SHA-256). Pomoću njega utvrđujete da je datoteka do vas stigla potpuna i nepromijenjena:

1. Otvorite mapu s preuzetom datotekom u Eksploreru za datoteke.
2. Desnom tipkom miša kliknite prazno mjesto u mapi i odaberite **Otvori u terminalu**.
3. Upišite sljedeću naredbu (s nazivom svoje datoteke) i pritisnite Enter:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Usporedite prikazani dugi niz znakova (*hash*) s vrijednošću na stranici izdanja ili u datoteci `….sha256`. Ako se podudaraju, sve je u redu.

## Instalacijski program (Setup) {#installer-setup}

Sam instalacijski program radi bez administratorskih prava. Ne mijenja virtualne strojeve, tvrde diskove, kontrolne točke ni prekidače.

![Instalacijski program počinje dobrodošlicom i odabirom jezika.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Dobro došli:** Pokrenite `Isolarium-<Version>-Setup.exe`. Instalacijski program koristi jezik vašeg sustava Windows. U polju **Jezik** možete odabrati drugi; pri novoj instalaciji vrijedi i za Isolarium. Kliknite **Dalje**.
2. **Provjera sustava:** Instalacijski program prikazuje što je spremno na vašem računalu: izdanje sustava Windows, Hyper-V, Windows Sandbox i članstvo u grupi „Hyper-V administratori“. Provjera ništa ne mijenja, a instalacija je moguća u svakom slučaju.

   ![Provjera sustava pokazuje jesu li Hyper-V i Windows Sandbox spremni.](../images/en/16-setup-systempruefung.png){width=13cm}

   Ako vaš račun još nije član grupe, instalacijski program nudi okvir **Dodaj moj račun u grupu „Hyper-V administratori“**. Ako ga potvrdite, kontrola korisničkog računa nakon instalacije jednom traži potvrdu. Članstvo stupa na snagu tek kada se odjavite iz sustava Windows i ponovno prijavite.
3. **Vrsta instalacije i mapa:** Odaberite za koga se instalira Isolarium (pogledajte u nastavku).

   ![Na ovoj stranici birate „Samo za mene“ ili „Za sve korisnike“.](../images/en/20-setup-installationsart.png){width=13cm}

4. **Mogućnosti:** Odaberite hoće li se stvoriti prečaci u izborniku Start i na radnoj površini. Sažetak još jednom prikazuje sve. Kliknite **Instaliraj**.
5. **Gotovo:** Nakon nekoliko sekundi Isolarium je instaliran i prikazuje se u odjeljku **Postavke** › **Aplikacije** › **Instalirane aplikacije**. Pomoću gumba **Završi** zatvarate instalacijski program.

### Samo za mene ili za sve korisnike? {#just-for-me-or-for-all-users}

| Vrsta instalacije | Mapa | Što to znači |
|-----|------------|--------|
| **Samo za mene** (unaprijed odabrano) | `%LOCALAPPDATA%\Programs\Isolarium` (u vašem korisničkom profilu, može se promijeniti) | Administratorska prava nisu potrebna. Isolarium je dostupan samo vašem korisničkom računu. |
| **Za sve korisnike** | `C:\Program Files\Isolarium` (fiksna) | Isolarium je dostupan svim korisničkim računima na računalu. Programske datoteke mogu mijenjati samo administratori. Windows tijekom instalacije jednom traži administratorska prava. |

**Za sve korisnike** sigurniji je izbor ako će se Isolarium povremeno pokretati s administratorskim pravima: mapu u vašem korisničkom profilu mogli bi mijenjati i drugi programi bez administratorskih prava (pogledajte poglavlje [Prvo pokretanje i prava](#first-start-and-permissions)).

Upit kontrole korisničkog računa kod mogućnosti **Za sve korisnike** (i pri dodavanju u grupu) navodi program **Windows PowerShell** tvrtke Microsoft. To je namjerno: Windows PowerShell najprije kopira instalacijski program u mapu koju mogu mijenjati samo administratori i tek ga ondje pokreće s administratorskim pravima. Tako se nijedna datoteka iz vaše mape Preuzimanja ne može učitati s administratorskim pravima. Prije toga provjerava odgovara li kopija točno instalacijskom programu koji ste pokrenuli; ako je datoteka u međuvremenu promijenjena, prekida bez instaliranja ičega. Sažetak prije gumba **Instaliraj** upozorava na taj upit.

Ako je Isolarium već instaliran **samo za vas**, a odaberete **Za sve korisnike**, instalacijski program nudi uklanjanje dosadašnje instalacije. Vaše postavke i profili sandboxa pritom se zadržavaju. Ako zadržite obje, vaša se vlastita instalacija u izborniku Start zove „Isolarium (samo za mene)“.

## Ažuriranje na novu verziju {#updating-to-a-new-version}

Preuzmite instalacijski program nove verzije i pokrenite ga. Prepoznaje postojeću instalaciju zajedno s vrstom instalacije i zamjenjuje programske datoteke u istoj mapi. **Vaše postavke i profili sandboxa se zadržavaju.**

Instalacijski program najprije potpuno raspakira novu verziju, a tek zatim zamjenjuje datoteke. Ako pritom nešto pođe po zlu, prethodna verzija ponovno je tu, nepromijenjena.

Prethodno zatvorite Isolarium. Ako je Isolarium još pokrenut – čak i u drugom prijavljenom korisničkom računu –, instalacijski program ništa ne mijenja i javlja u čemu je problem.

## Prijenosna verzija (ZIP) {#portable-version-zip}

1. Preuzmite `Isolarium-<Version>-win-x64.zip` i provjerite kontrolni zbroj kao što je opisano gore.
2. Desnom tipkom miša kliknite datoteku ZIP i odaberite **Izdvoji sve …**. Odaberite mapu, npr. `C:\Tools\Isolarium`.
3. U raspakiranoj mapi pokrenite `Isolarium.exe`. Ne pokrećite program izravno iz datoteke ZIP.

Instalacijski program i ZIP koriste istu mapu podataka. Stoga u bilo kojem trenutku možete prijeći s jedne verzije na drugu bez gubitka postavki.

## Upozorenje „Windows je zaštitio vaše računalo“ {#warning-windows-protected-your-pc}

Isolarium i instalacijski program nisu digitalno potpisani. Zato Windows pri prvom pokretanju možda prikaže plavu poruku **Windows je zaštitio vaše računalo** (SmartScreen). Tada kliknite **Više informacija**, a zatim **Svejedno pokreni** – ali samo ako se kontrolni zbroj datoteke podudara s onim na stranici izdanja.

## Tiha instalacija (za administratore) {#silent-installation-for-administrators}

Za distribuciju softvera i skripte instalacijski program instalira i bez prozora. Rezultat se nalazi u povratnom kodu.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language hr] [--log C:\Putanja\setup.log]
```

| Mogućnost | Učinak |
|---|---|
| `--silent` | Instalacija ili ažuriranje bez prozora. Bez daljnje mogućnosti: samo za račun koji izvršava naredbu. |
| `--all-users` | Za sve korisnike, u mapu `C:\Program Files\Isolarium`. Naredba za to već mora raditi s administratorskim pravima (npr. kao SYSTEM u distribuciji softvera); bez prozora nema upita kontrole korisničkog računa. |
| `--no-start-menu-shortcut` | Bez prečaca u izborniku Start. |
| `--no-desktop-shortcut` | Bez prečaca na radnoj površini. |
| `--language <kod>` | Jezik zapisnika i prečaca, npr. `de` ili `en`. Ako račun koji izvršava naredbu još nema postavke, Isolarium se ondje pokreće i na tom jeziku. Bez ove mogućnosti vrijedi jezik sustava Windows. |
| `--log <datoteka>` | Zapisuje rezultat i poruku u tu datoteku. |

Deinstalacija se jednako tako može izvršiti tiho, programom za deinstalaciju u programskoj mapi:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Putanja\deinstalacija.log]
```

Bez `--all-users` naredba uklanja instalaciju „samo za mene“ računa koji je izvršava. Tiha deinstalacija nikad ne briše podatke korisnika.

**Povratni kodovi:**

| Kod | Značenje |
|---|---|
| `0` | Uspješno. |
| `10` | Isolarium je još pokrenut (u računu koji izvršava naredbu). Ništa nije promijenjeno. |
| `11` | Isolarium je još pokrenut u drugom prijavljenom korisničkom računu. Ništa nije promijenjeno. |
| `12` | Instalacija nije pronađena (deinstalacija). |
| `13` | Instalacijski paket nedostaje ili je oštećen – npr. pokrenut je program za deinstalaciju umjesto instalacijskog programa. |
| `14` | Nema prava pisanja u instalacijsku mapu. |
| `15` | Instalacijska mapa nije upotrebljiva (npr. tuđa mapa koja nije prazna). |
| `16` | Instalacijska datoteka promijenjena je tijekom upita kontrole korisničkog računa; iz sigurnosnih razloga ništa nije instalirano (samo s prozorom). |
| `87` | Nepoznate ili nedopuštene mogućnosti. |
| `740` | „Za sve korisnike“ bez administratorskih prava. |
| `1223` | Upit kontrole korisničkog računa je odbijen (samo s prozorom). |
| `1603` | Ostala pogreška; pojedinosti u zapisniku (`--log`). |
| `1618` | Upravo je pokrenut drugi instalacijski program za Isolarium. |

> **Sigurnost:** Tihu instalaciju za sve korisnike pokrećite samo iz mape koju mogu mijenjati isključivo administratori – ne iz mape Preuzimanja nekog korisnika. Inače bi se tuđa DLL datoteka postavljena ondje mogla učitati s administratorskim pravima. Alati za distribuciju softvera koji rade kao SYSTEM to u pravilu već ispunjavaju.
