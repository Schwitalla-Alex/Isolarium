# Første start og rettigheder {#first-start-and-permissions}

Start Isolarium fra menuen Start eller med genvejen på skrivebordet.

I Windows kan Hyper-V kun styres af to grupper af brugere:

- af **administratorer** – så skal Isolarium køre »som administrator«, og Kontrol af brugerkonti spørger ved hver start, eller
- af medlemmer af gruppen **»Hyper-V-administratorer«** – så starter Isolarium helt normalt uden forespørgsel.

Gruppen er den anbefalede vej. Det nemmeste er at føje din konto til gruppen i installationsprogrammet (afkrydsningsfelt i systemkontrollen, se kapitlet [Installation](#installation)) og derefter logge af Windows én gang og logge på igen.

## Bemærkningen »Ingen tilladelse til Hyper-V« {#the-no-permission-for-hyper-v-message}

Hvis rettighederne mangler ved starten, viser Isolarium denne bemærkning:

![Uden rettigheder til Hyper-V forklarer Isolarium ved starten, hvad du skal gøre.](../images/en/17-rechte-fenster.png){width=12cm}

Du har tre muligheder:

- **Genstart som administrator** – Isolarium starter igen med administratorrettigheder; Windows beder om din tilladelse.
- **Fortsæt alligevel** – Isolarium åbnes uden adgang til Hyper-V. Du kan stadig bruge sandkasseprofiler og systembilleder; VM’er vises ikke.
- **Afslut** – Isolarium lukkes.

> **Anbefaling:** Hvis Isolarium kun er installeret til din brugerkonto (installationsprogrammet »Kun for mig« eller ZIP i en separat mappe), anbefaler bemærkningen gruppen frem for administratorrettigheder. Årsagen: Programmappen kan også ændres af andre programmer uden administratorrettigheder – hvis Isolarium blev startet med administratorrettigheder, ville en sådan ændring køre med fulde rettigheder. Kør i så fald installationsprogrammet igen, og markér afkrydsningsfeltet for gruppen der. Eller installer Isolarium med installationsprogrammet **For alle brugere**: Så kan kun administratorer ændre programfilerne (se kapitlet [Installation](#installation)).

> **Tip:** Hvis du lige er blevet føjet til gruppen, og bemærkningen alligevel vises, skal du logge af Windows én gang og logge på igen. Først derefter gælder medlemskabet.

På firmacomputere er det som regel it-afdelingen, der bestemmer, hvem der bliver medlem af gruppen.
