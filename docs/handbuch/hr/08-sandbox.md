# Windows Sandbox {#windows-sandbox}

Windows Sandbox novi je, prazni Windows u prozoru. Sve što u njemu radite nestaje pri zaustavljanju – programi, datoteke, postavke. Zato je prikladan za otvaranje datoteke iz nepoznatog izvora ili isprobavanje programa bez mijenjanja vašeg vlastitog sustava Windows.

U programu Isolarium za to stvarate **profile sandboxa**. Profil određuje koje mape vašeg računala sandbox smije vidjeti, smije li pristupiti internetu i koliko memorije dobiva. Profili se spremaju kao datoteka `.wsb` i mogu se pokrenuti i dvostrukim klikom u Eksploreru za datoteke.

![Odabrani profil sandboxa u pregledu s njegovim pojedinostima.](../images/en/06-sandbox-details.png)

1. **Pokreni** (Start) – provjerava profil i pokreće sandbox.
2. **Uredi** (Edit) – otvara profil za promjenu (isto čini i dvostruki klik na profil).

Pojedinosti desno prikazuju zajedničke mape, pristup internetu, memoriju, uključene uređaje, eventualnu naredbu nakon prijave i lokaciju datoteke profila.

## Stvaranje i uređivanje profila {#creating-and-editing-a-profile}

Odaberite **Novo** › **Sandbox** › **Novi profil …** ili odaberite postojeći profil i kliknite **Uredi**.

![Profil sandboxa s dvije zajedničke mape.](../images/en/07-sandbox-profil.png){width=13cm}

**Naziv profila** – pod tim se nazivom profil prikazuje u pregledu.

**Zajedničke mape** – mape vašeg računala koje se u sandboxu prikazuju na radnoj površini:

1. **Dodaj mapu …** (Add folder …) dijeli mapu.
2. **Dodaj pogon …** (Add drive …) dijeli cijeli pogon, pa i USB pogon ili mrežni pogon. Mrežni pogoni uključuju se putem svojeg puta na poslužitelju.
3. **Pristup za pisanje** (Write access) – nove zajedničke mape uvijek su **samo za čitanje**: programi u sandboxu mogu otvoriti datoteke, ali ih ne mogu mijenjati ni brisati. Potvrdite okvir samo ondje gdje sandbox zaista mora pisati, npr. za mapu za odlaganje. Isolarium upozorava na svaku zajedničku mapu s pristupom za pisanje.

Pomoću ikone koša za smeće uklanjate zajedničku mapu. Datoteke na vašem računalu pritom ostaju nepromijenjene.

**Postavke** – **Pristup internetu** (sandbox smije pristupiti internetu i mreži; za zajedničke mape to nije potrebno) i **Memorija (MB)**.

**Napredno** – otvara dodatne postavke:

![Napredne postavke profila sandboxa.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Postavka | Značenje | Zadano |
|---|---|---|
| **Međuspremnik** | kopiranje i lijepljenje između vašeg računala i sandboxa | uključeno |
| **Pisač** | pisači vašeg računala u sandboxu | isključeno |
| **Mikrofon**, **Kamera** | programi u sandboxu smiju ih koristiti | isključeno |
| **Grafička kartica (vGPU)** | brže, ali slabije izolirano | isključeno |
| **Naredba nakon prijave** | program koji se automatski izvodi nakon pokretanja. Datoteka se mora nalaziti u zajedničkoj mapi i biti navedena sa svojim putem *u sandboxu*. Ako ostane prazno, prva zajednička mapa otvara se u Eksploreru za datoteke. | prazno |

Na dnu dijaloškog okvira nalazi se **Rezultat provjere** (broj 2 na slici: **Ponovno provjeri** (Check again)). Pomoću gumba **Spremi** spremate profil, a pomoću gumba **Spremi i pokreni** odmah pokrećete sandbox.

## Provjera prije pokretanja {#the-check-before-starting}

Isolarium provjerava profil pri svakoj promjeni, pri priključivanju ili uklanjanju pogona i svakih deset sekundi – a da se prozor pritom ne zamrzne.

- **Pogreška** blokira pokretanje, npr. zajednička mapa koja više ne postoji, odspojeni mrežni pogon, nedostupni poslužitelj, više memorije nego što je ugrađeno ili postavka koju blokira pravilo grupe. Svaka poruka navodi kako ispraviti pogrešku.
- **Upozorenje** dopušta pokretanje nakon potvrde, npr. kod pristupa za pisanje zajedničkoj mapi, mrežnom pogonu ili USB pogonu.

## Dok je sandbox pokrenut {#while-the-sandbox-is-running}

Istodobno se uvijek može izvoditi samo **jedan** sandbox. Traka stanja programa Isolarium prikazuje pokrenuti sandbox i nudi gumbe **Zaustavi** i **Otvori prozor**.

> **Napomena:** Zatvaranje prozora sandboxa ne zaustavlja sandbox – nastavlja se izvoditi u pozadini i zauzima memoriju. Da biste ga zaustavili, odaberite **Zaustavi** na traci stanja ili **Ugasi** na traci s radnjama. Pritom se gube svi programi i promjene u sandboxu; zajedničke mape na vašem računalu se zadržavaju.

## Dodavanje postojećeg profila {#adding-an-existing-profile}

Ako već imate datoteku `.wsb` (npr. od nekoga iz vašeg tima), preuzmite je putem izbornika **Novo** › **Sandbox** › **Dodaj postojeći profil (.wsb) …**.

![Postojeća datoteka .wsb provjerava se prije preuzimanja.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium prethodno provjerava datoteku: format, nepoznate unose, zajedničke mape i naredbu nakon prijave. Posebno obratite pozornost na zajedničke mape s pristupom za pisanje i na naredbu nakon prijave – oboje bi trebalo potjecati iz pouzdanog izvora. Pomoću gumba **Dodaj** datoteka se nepromijenjena kopira u mapu profila programa Isolarium; izvornik ostaje kakav jest.

> **Savjet:** Bez nove verzije značajke Windows Sandbox (naredba `wsb.exe`) Isolarium pokreće profile putem datoteke `.wsb`. Sandbox se tada može zaustaviti samo putem vlastitog prozora. Aktualni Windows 11 donosi novu verziju.
