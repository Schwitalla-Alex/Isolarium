# Otklanjanje poteškoća {#troubleshooting}

## Čitanje poruka o pogreškama {#reading-error-messages}

Ako nešto pođe po zlu, Isolarium prikazuje poruku koja razumljivim riječima objašnjava uzrok i navodi što možete učiniti. Pomoću gumba **Prikaži pojedinosti** dodatno vidite tehnički tekst i odgovarajuće unose iz zapisnika događaja sustava Hyper-V. Gumb **Kopiraj** sve stavlja u međuspremnik – praktično kada tražite pomoć ili prijavljujete pogrešku.

Neočekivane pogreške Isolarium osim toga zapisuje u datoteku zapisnika u mapi `%LOCALAPPDATA%\Isolarium\Logs`.

## Česti problemi i rješenja {#common-problems-and-solutions}

| Problem | Uzrok i rješenje |
|---|---|
| Pri pokretanju se prikazuje „Nema dozvole za Hyper-V“. | Vaš račun nije ni administrator ni član grupe „Hyper-V administratori“ – ili članstvo još nije stupilo na snagu. Jednom se odjavite iz sustava Windows i ponovno prijavite. Pogledajte poglavlje [Prvo pokretanje i prava](#first-start-and-permissions). |
| U pregledu se ne prikazuju virtualni strojevi. | Hyper-V nije omogućen ili se Isolarium izvodi bez potrebnih prava („Ipak nastavi“). Provjerite traku stanja dolje lijevo i poglavlje [Preduvjeti sustava](#system-requirements). |
| Virtualni stroj se ne pokreće: „nema dovoljno memorije“. | Smanjite memoriju virtualnog stroja, zaustavite druge virtualne strojeve ili sandbox ili zatvorite programe koji troše mnogo memorije. |
| Virtualni stroj se pokreće, ali prikazuje samo „No operating system was loaded“ odnosno ne pokreće sustav. | Nije umetnut instalacijski medij ili sigurno pokretanje ne odgovara gostujućem operacijskom sustavu. Za Linux odaberite predložak „Microsoft UEFI Certificate Authority“ ili isključite sigurno pokretanje. |
| Windows 11 ne može se instalirati u virtualni stroj („Ovo računalo trenutačno ne zadovoljava zahtjeve sustava za Windows 11“). | Virtualni stroj treba generaciju 2, sigurno pokretanje, virtualni TPM i najmanje 4 GB memorije. Najjednostavnije ga je stvoriti pomoću gumba **Zadane postavke za Windows 11**. |
| Virtualni stroj nema pristup internetu. | Nije mu dodijeljen prekidač. U Upravitelju za Hyper-V ili pri stvaranju u polju **Mreža** odaberite „Default Switch“. |
| Sandbox se ne pokreće, profil prikazuje pogrešku. | Pročitajte rezultat provjere u profilu: najčešće nedostaje zajednička mapa, mrežni pogon je odspojen ili je memorija postavljena previsoko. Ispravite pogrešku i kliknite **Ponovno provjeri**. |
| „Sandbox se već izvodi … – najprije ga zaustavite.“ | Windows dopušta samo jedan sandbox istodobno. Zaustavite pokrenuti sandbox pomoću gumba **Zaustavi** na traci stanja. |
| Prozor sandboxa je zatvoren, ali računalo ostaje sporo. | Sandbox se nastavlja izvoditi u pozadini. Zaustavite ga pomoću gumba **Zaustavi** na traci stanja. |
| Slika sustava: „Disk2vhd dostupan – Pogreška“. | Disk2vhd nije instaliran. Kliknite **Instaliraj Disk2vhd (winget)**, a zatim **Ponovno provjeri**. |
| Preuzimanje: `.vdi` ili `.vmdk` ne može se pretvoriti. | Nedostaje alat qemu-img. Isolarium nudi instalaciju; zatim **Ponovno provjeri**. |
| Windows pri pokretanju javlja „Windows je zaštitio vaše računalo“. | Isolarium nije digitalno potpisan. Pogledajte poglavlje [Instalacija](#installation), odjeljak o upozorenju SmartScreen. |

## Prijava pogreške {#reporting-a-problem}

Ako ništa od toga ne pomaže, prijavite pogrešku putem *Issues* projekta na GitHubu (pogledajte poglavlje [Licenca, zaštita podataka i kontakt](#license-privacy-and-contact)). Korisni su:

- verzija iz izbornika **Pomoć** › **O aplikaciji Isolarium**,
- što ste učinili i što se umjesto toga dogodilo,
- tekst poruke o pogrešci (gumb **Kopiraj**).

> **Napomena:** Poruke o pogreškama i zapisnici mogu sadržavati nazive korisnika, računala ili mapa. Prije objavljivanja provjerite tekst i zamijenite osobne podatke. Za snimke zaslona Isolarium možete pokrenuti s `--screenshot`; tada te podatke sam zamjenjuje rezerviranim mjestima.
