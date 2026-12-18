# Instalacija {#installation}

Isolarium postoji u dva oblika. Oba ćete pronaći na stranici izdanja projekta:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Datoteka | Namjena |
|---|---|
| `Isolarium-<Version>-Setup.exe` (i kao `Isolarium-Setup.exe`) | **Instalacijski program (preporučeno).** Jedna datoteka, instalira Isolarium za vaš korisnički račun. |
| `Isolarium-<Version>-win-x64.zip` | **Bez instalacije (prijenosna verzija).** Raspakirajte i pokrenite. |

Umjesto `<Version>` u nazivu datoteke stoji broj verzije, npr. `0.2.5`.

## Provjera preuzimanja (preporučeno) {#verifying-the-download-recommended}

Uz svaku datoteku na stranici izdanja nalazi se *kontrolni zbroj* (SHA-256). Pomoću njega utvrđujete da je datoteka do vas stigla potpuna i nepromijenjena:

1. Otvorite mapu s preuzetom datotekom u Eksploreru za datoteke.
2. Desnom tipkom miša kliknite prazno mjesto u mapi i odaberite **Otvori u terminalu**.
3. Upišite sljedeću naredbu (s nazivom svoje datoteke) i pritisnite Enter:

   ```
   Get-FileHash .\Isolarium-0.2.5-Setup.exe -Algorithm SHA256
   ```

4. Usporedite prikazani dugi niz znakova (*hash*) s vrijednošću na stranici izdanja ili u datoteci `….sha256`. Ako se podudaraju, sve je u redu.

## Instalacijski program (Setup) {#installer-setup}

Instalacijskom programu **nisu potrebna administratorska prava**: Isolarium se instalira samo za vaš korisnički račun. Ne mijenja virtualne strojeve, tvrde diskove, kontrolne točke ni prekidače.

![Instalacijski program počinje dobrodošlicom i odabirom jezika.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Dobro došli:** Pokrenite `Isolarium-<Version>-Setup.exe`. Instalacijski program koristi jezik vašeg sustava Windows. U polju **Jezik** možete odabrati drugi; pri novoj instalaciji vrijedi i za Isolarium. Kliknite **Dalje**.
2. **Provjera sustava:** Instalacijski program prikazuje što je spremno na vašem računalu: izdanje sustava Windows, Hyper-V, Windows Sandbox i članstvo u grupi „Hyper-V administratori“. Provjera ništa ne mijenja, a instalacija je moguća u svakom slučaju.

   ![Provjera sustava pokazuje jesu li Hyper-V i Windows Sandbox spremni.](../images/en/16-setup-systempruefung.png){width=13cm}

   Ako vaš račun još nije član grupe, instalacijski program nudi okvir **Dodaj moj račun u grupu „Hyper-V administratori“**. Ako ga potvrdite, kontrola korisničkog računa nakon instalacije jednom traži potvrdu. Članstvo stupa na snagu tek kada se odjavite iz sustava Windows i ponovno prijavite.
3. **Instalacijska mapa:** Zadana je mapa `%LOCALAPPDATA%\Programs\Isolarium` (mapa u vašem korisničkom profilu). Najbolje je zadržati je.
4. **Mogućnosti:** Odaberite hoće li se stvoriti prečaci u izborniku Start i na radnoj površini. Sažetak još jednom prikazuje sve. Kliknite **Instaliraj**.
5. **Gotovo:** Nakon nekoliko sekundi Isolarium je instaliran i prikazuje se u odjeljku **Postavke** › **Aplikacije** › **Instalirane aplikacije**. Pomoću gumba **Završi** zatvarate instalacijski program.

## Ažuriranje na novu verziju {#updating-to-a-new-version}

Preuzmite instalacijski program nove verzije i pokrenite ga. Prepoznaje postojeću instalaciju i zamjenjuje programske datoteke. **Vaše postavke i profili sandboxa se zadržavaju.** Prethodno zatvorite Isolarium – instalacijski program upozorit će vas ako je još pokrenut.

## Prijenosna verzija (ZIP) {#portable-version-zip}

1. Preuzmite `Isolarium-<Version>-win-x64.zip` i provjerite kontrolni zbroj kao što je opisano gore.
2. Desnom tipkom miša kliknite datoteku ZIP i odaberite **Izdvoji sve …**. Odaberite mapu, npr. `C:\Tools\Isolarium`.
3. U raspakiranoj mapi pokrenite `Isolarium.exe`. Ne pokrećite program izravno iz datoteke ZIP.

Instalacijski program i ZIP koriste istu mapu podataka. Stoga u bilo kojem trenutku možete prijeći s jedne verzije na drugu bez gubitka postavki.

## Upozorenje „Windows je zaštitio vaše računalo“ {#warning-windows-protected-your-pc}

Isolarium i instalacijski program nisu digitalno potpisani. Zato Windows pri prvom pokretanju možda prikaže plavu poruku **Windows je zaštitio vaše računalo** (SmartScreen). Tada kliknite **Više informacija**, a zatim **Svejedno pokreni** – ali samo ako se kontrolni zbroj datoteke podudara s onim na stranici izdanja.
