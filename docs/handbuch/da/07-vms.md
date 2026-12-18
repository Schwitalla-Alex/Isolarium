# Virtuelle maskiner {#virtual-machines}

En virtuel maskine (VM) er en komplet computer, der kører som et program på din computer. Den har sin egen hukommelse, sine egne processorer og sin egen harddisk – en *VHDX-fil* på din rigtige harddisk. Hvad der sker i VM’en, bliver i VM’en.

## Opret en ny VM {#creating-a-new-vm}

Vælg **Ny** › **Virtuel maskine** › **Opret ny …**. Dialogboksen **Ny virtuel maskine** åbnes.

![Dialogboksen »Ny virtuel maskine« efter et klik på »Standardværdier for Windows 11«.](../images/en/04-neue-vm.png){width=13cm}

1. **Navn** (Name) – et navn til VM’en, f.eks. »Windows 11 Test«. Det vises i oversigten og i Hyper-V-styring.
2. **Standardværdier for Windows 11** (Windows 11 defaults) – angiver med ét klik alle de værdier, som Windows 11 har brug for som gæst: generation 2, 4 GB hukommelse, 2 processorer, 64 GB harddisk, sikker start og virtuelt TPM. Netværket forbliver bevidst slået fra, så VM’en ikke utilsigtet kommer på netværket.
3. **Opret VM** (Create VM) – opretter VM’en. Knappen er først aktiv, når alle oplysninger er korrekte.

Dialogboksens øvrige afsnit:

| Afsnit | Betydning |
|---|---|
| **Placering** | Hvor Hyper-V gemmer VM’ens filer. **Standard** bruger mappen fra Hyper-V-indstillingerne. Isolarium kontrollerer med det samme, om din konto må skrive der. |
| **Generation** | **Generation 2 (UEFI, anbefales)** til alle aktuelle systemer; **Generation 1** kun til meget gamle operativsystemer. Generationen kan ikke ændres senere. |
| **Hukommelse og processor** | Starthukommelse i MB og antal processorer. Med **Brug dynamisk hukommelse** giver VM’en ubrugt hukommelse tilbage til computeren. |
| **Harddisk** | opret en ny VHDX (den vokser først i takt med indholdet), brug en eksisterende, eller foreløbig ingen |
| **Kontrolpunkter** | **Automatiske kontrolpunkter** opretter et gendannelsespunkt ved hver start (standard: fra). |
| **Netværk og installation** | den virtuelle *switch* til netværket og **Installationsmedie**, som regel en ISO-fil med Windows eller Linux |
| **Sikkerhed** | **Sikker start** (Secure Boot) med skabelonen »Microsoft Windows« eller – til mange Linux-systemer – »Microsoft UEFI Certificate Authority« samt **virtuelt TPM** (kræves til Windows 11) |

Isolarium markerer forkerte indtastninger med det samme og forklarer, hvad der skal ændres.

> **Tip:** Hvis VM’en skal have netværk, skal du vælge »Default Switch« under **Netværk**. Så kommer VM’en på internettet via din computer uden at være synlig på firmanetværket.

## Start en VM, opret forbindelse til den, og stop den {#starting-connecting-to-and-stopping-a-vm}

Vælg VM’en på listen. Værktøjslinjen tilbyder så:

| Knap | Virkning |
|---|---|
| **Start** | tænder VM’en |
| **Luk** | lukker operativsystemet i VM’en korrekt ned (som »Start« › »Luk computeren«) |
| **Sluk** | slukker VM’en med det samme – som at trække stikket ud. Data i VM’en, der ikke er gemt, går tabt; Isolarium spørger derfor først. |
| **Sæt på pause** / **Genoptag** | fryser VM’en eller lader den køre videre |
| **Opret forbindelse** | åbner VM’ens vindue (skærm, tastatur, mus) |
| **Slet** | fjerner VM’en (se nedenfor) |

Et dobbeltklik på en VM åbner også dens vindue.

## Kontrolpunkter {#checkpoints}

Et *kontrolpunkt* fastholder en VM’s tilstand – som et gendannelsespunkt. Før en opdatering eller et eksperiment opretter du et; hvis noget går galt, vender du tilbage til det.

Kontrolpunkterne for den valgte VM vises til højre under **Kontrolpunkter** som træ (se billedet af oversigten). Bemærkningen »VM’ens aktuelle tilstand er baseret på dette« viser, fra hvilket kontrolpunkt VM’en kører videre lige nu.

- **Opret** – opretter et nyt kontrolpunkt; Isolarium spørger efter et navn.
- **Anvend** – nulstiller VM’en til det valgte kontrolpunkt. Alle ændringer siden det seneste kontrolpunkt går tabt. Opret først et nyt kontrolpunkt, hvis du vil beholde den aktuelle tilstand.
- **Slet** – fjerner det valgte kontrolpunkt. VM’ens aktuelle tilstand bevares, men du kan ikke længere vende tilbage til dette kontrolpunkt.

> **Bemærk:** Kontrolpunkter erstatter ikke en sikkerhedskopi. De ligger ved siden af VM’ens harddisk og går tabt sammen med den.

## Slet en VM {#deleting-a-vm}

Vælg VM’en, og klik på **Slet** på værktøjslinjen.

![Før sletningen spørger Isolarium først; uden markering bevares harddiskene.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium fjerner VM’en og dens kontrolpunkter fra Hyper-V. De **virtuelle harddiske bevares**, medmindre du udtrykkeligt markerer **Slet også de virtuelle harddiske permanent**. Dialogboksen viser så præcis, hvilke filer der slettes – permanent, ikke til Papirkurv. Hvis VM’en stadig kører, slukkes den før sletningen.

## Importér en Hyper-V-eksport {#importing-a-hyper-v-export}

En VM, der er gemt med **Eksportér** i Hyper-V-styring (f.eks. på en anden computer), henter du tilbage med **Ny** › **Virtuel maskine** › **Importér Hyper-V-eksport …**. Vælg først eksportens mappe.

![Import af en Hyper-V-eksport med kopi, nyt navn og valg af netværk.](../images/en/11-hyperv-import.png){width=13cm}

- **Kopiér med nyt id (anbefales)** – filerne kopieres til Hyper-V’s standardmapper. Eksporten forbliver uændret og kan importeres igen.
- **Registrer på stedet** – intet kopieres; VM’en kører direkte fra eksportmappen. Det går hurtigt og sparer plads, men mappen må ikke flyttes eller slettes bagefter.

Hvis navnet allerede findes, foreslår Isolarium et ledigt navn. Hvis der mangler en switch, som VM’en var forbundet med i eksporten, vælger du en eksisterende under **Netværkskort** eller »Intet netværk«. Hyper-V kontrollerer før importen, om VM’en kan køre på denne computer (**Kontrol (Compare-VM)**). Med **Importér** går det i gang; afhængigt af størrelsen tager det nogle minutter.
