# Virtuella datorer {#virtual-machines}

En virtuell dator (VM) är en fullständig dator som körs som ett program på din dator. Den har eget minne, egna processorer och en egen hårddisk – en *VHDX-fil* på din riktiga hårddisk. Det som händer i den virtuella datorn stannar i den virtuella datorn.

## Skapa en ny virtuell dator {#creating-a-new-vm}

Välj **Ny** › **Virtuell dator** › **Skapa ny …**. Dialogrutan **Ny virtuell dator** öppnas.

![Dialogrutan ”Ny virtuell dator” efter ett klick på ”Standardvärden för Windows 11”.](../images/en/04-neue-vm.png){width=13cm}

1. **Namn** (Name) – ett namn på den virtuella datorn, till exempel ”Windows 11 Test”. Det visas i översikten och i Hyper-V-hanteraren.
2. **Standardvärden för Windows 11** (Windows 11 defaults) – ställer med ett klick in alla värden som Windows 11 behöver som gäst: generation 2, 4 GB minne, 2 processorer, 64 GB hårddisk, säker start och virtuell TPM. Nätverket förblir avsiktligt avstängt, så att den virtuella datorn inte hamnar i nätverket av misstag.
3. **Skapa VM** (Create VM) – skapar den virtuella datorn. Knappen blir aktiv först när alla uppgifter är korrekta.

Övriga avsnitt i dialogrutan:

| Avsnitt | Betydelse |
|---|---|
| **Plats** | Var Hyper-V lagrar den virtuella datorns filer. **Standard** använder mappen från Hyper-V-inställningarna. Isolarium kontrollerar direkt om ditt konto får skriva där. |
| **Generation** | **Generation 2 (UEFI, rekommenderas)** för alla aktuella system; **Generation 1** bara för mycket gamla operativsystem. Generationen kan inte ändras i efterhand. |
| **Minne och processor** | Minne vid start i MB och antal processorer. Med **Använd dynamiskt minne** lämnar den virtuella datorn tillbaka oanvänt minne till datorn. |
| **Hårddisk** | skapa en ny VHDX (den växer först i takt med innehållet), använda en befintlig eller ingen för tillfället |
| **Kontrollpunkter** | **Automatiska kontrollpunkter** skapar en återställningspunkt vid varje start (standard: av). |
| **Nätverk och installation** | den virtuella *växeln* för nätverket och **Installationsmedium**, oftast en ISO-fil för Windows eller Linux |
| **Säkerhet** | **Säker start** med mallen ”Microsoft Windows” eller – för många Linux-system – ”Microsoft UEFI Certificate Authority”, samt **virtuell TPM** (krävs för Windows 11) |

Felaktiga uppgifter markerar Isolarium direkt och förklarar vad som behöver ändras.

> **Tips:** Om den virtuella datorn ska ha nätverk väljer du ”Default Switch” under **Nätverk**. Då kommer den virtuella datorn ut på internet via din dator, utan att synas i företagsnätverket.

## Starta, ansluta till och stoppa en virtuell dator {#starting-connecting-to-and-stopping-a-vm}

Markera den virtuella datorn i listan. Åtgärdsfältet erbjuder då:

| Knapp | Verkan |
|---|---|
| **Starta** | slår på den virtuella datorn |
| **Stäng ned** | stänger ned operativsystemet i den virtuella datorn på korrekt sätt (som ”Start” › ”Stäng av”) |
| **Stäng av** | stänger av den virtuella datorn direkt – som att dra ur kontakten. Osparade data i den virtuella datorn går förlorade; därför frågar Isolarium först. |
| **Pausa** / **Återuppta** | fryser den virtuella datorn respektive låter den fortsätta köras |
| **Anslut** | öppnar den virtuella datorns fönster (skärm, tangentbord, mus) |
| **Ta bort** | tar bort den virtuella datorn (se nedan) |

Ett dubbelklick på en virtuell dator öppnar också dess fönster.

## Kontrollpunkter {#checkpoints}

En *kontrollpunkt* sparar tillståndet för en virtuell dator – som en återställningspunkt. Skapa en före en uppdatering eller ett experiment; om något går fel går du tillbaka till den.

Kontrollpunkterna för den markerade virtuella datorn visas till höger under **Kontrollpunkter** som ett träd (se bilden av översikten). Texten ”Den virtuella datorns aktuella tillstånd bygger på den här” visar från vilken kontrollpunkt den virtuella datorn för närvarande fortsätter att köras.

- **Skapa** – skapar en ny kontrollpunkt; Isolarium frågar efter ett namn.
- **Tillämpa** – återställer den virtuella datorn till den markerade kontrollpunkten. Alla ändringar sedan den senaste kontrollpunkten går då förlorade. Skapa först en ny kontrollpunkt om du vill behålla det aktuella tillståndet.
- **Ta bort** – tar bort den markerade kontrollpunkten. Den virtuella datorns aktuella tillstånd finns kvar, men du kan inte längre gå tillbaka till den här kontrollpunkten.

> **Anmärkning:** Kontrollpunkter ersätter inte en säkerhetskopia. De ligger bredvid den virtuella datorns hårddisk och går förlorade tillsammans med den.

## Ta bort en virtuell dator {#deleting-a-vm}

Markera den virtuella datorn och klicka på **Ta bort** i åtgärdsfältet.

![Innan den virtuella datorn tas bort frågar Isolarium först; utan markering finns hårddiskarna kvar.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium tar bort den virtuella datorn och dess kontrollpunkter från Hyper-V. De **virtuella hårddiskarna finns kvar**, såvida du inte uttryckligen markerar kryssrutan **Ta även bort de virtuella hårddiskarna permanent**. Dialogrutan visar då exakt vilka filer som tas bort – permanent, inte till Papperskorgen. Om den virtuella datorn fortfarande körs stängs den av innan den tas bort.

## Importera en Hyper-V-export {#importing-a-hyper-v-export}

En virtuell dator som har sparats med **Exportera** i Hyper-V-hanteraren (till exempel på en annan dator) hämtar du tillbaka med **Ny** › **Virtuell dator** › **Importera Hyper-V-export …**. Välj först exportens mapp.

![Import av en Hyper-V-export med kopia, nytt namn och val av nätverk.](../images/en/11-hyperv-import.png){width=13cm}

- **Kopiera med nytt ID (rekommenderas)** – filerna kopieras till standardmapparna för Hyper-V. Exporten förblir oförändrad och kan importeras en gång till.
- **Registrera på plats** – ingenting kopieras; den virtuella datorn körs direkt från exportmappen. Det går snabbt och sparar utrymme, men mappen får sedan inte flyttas eller tas bort.

Om namnet redan finns föreslår Isolarium ett ledigt namn. Om en växel som den virtuella datorn var ansluten till i exporten saknas väljer du en befintlig växel eller ”Inget nätverk” under **Nätverkskort**. Före importen kontrollerar Hyper-V om den virtuella datorn kan köras på den här datorn (**Kontroll (Compare-VM)**). Med **Importera** sätter importen i gång; beroende på storleken tar det några minuter.
