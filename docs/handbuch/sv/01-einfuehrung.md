# Vad är Isolarium? {#what-is-isolarium}

Isolarium är ett kostnadsfritt program för Windows 11 som gör det enkelt att använda två inbyggda funktioner i Windows:

- **Hyper-V** – med den kör du fullständiga *virtuella datorer* (förkortat VM) på din dator, alltså en andra (tredje, fjärde …) dator i ett fönster. En virtuell dator passar för att prova ett annat operativsystem, testa program eller ha en isolerad arbetsmiljö som finns kvar.
- **Windows-sandlåda** – en ny, tom Windows-miljö som försvinner spårlöst när du stänger den. Perfekt för att öppna en okänd fil eller ett okänt program utan risk.

Båda funktionerna ingår i Windows, men utan hjälpmedel kan de bara användas via den något svåröverskådliga Hyper-V-hanteringen eller med kommandon i PowerShell. Isolarium samlar allt i **ett fönster** och förklarar vid varje steg vad som händer. Du behöver **inga kunskaper i PowerShell**.

Det här kan Isolarium:

- skapa, starta, stänga ned, ansluta till och ta bort virtuella datorer,
- skapa, tillämpa och ta bort *kontrollpunkter* (återställningspunkter) för en virtuell dator,
- skapa profiler för Windows-sandlådan – med delade mappar, internetåtkomst och andra inställningar,
- migrera virtuella datorer från **VirtualBox** eller **VMware** och importera befintliga **Hyper-V-exporter**,
- skapa en **systemavbildning** av det Windows som körs, som sedan kan fortsätta köras som virtuell dator.

> **Anmärkning:** Isolarium ändrar ingenting i dina virtuella datorer, hårddiskar eller inställningar utan att du uttryckligen bekräftar det. Före varje steg som tar bort eller skriver över något frågar programmet först.

## Om den här handboken {#about-this-manual}

Handboken beskriver Isolarium i den version som anges på titelsidan. Bilderna visar det engelska användargränssnittet i ljust tema (det finns ännu inga bilder på svenska); de röda siffrorna i bilderna hjälper dig att koppla elementen till beskrivningarna i texten. Namn som börjar med **TEST-** är exempel; dina egna poster heter något annat. Personliga uppgifter har ersatts med platshållare i bilderna: ”User” för användarnamnet och ”PC01” för datornamnet.

Skrivsätt i den här handboken:

- **Fetstil** används för knappar, menyalternativ och fält, så som de heter i Isolarium, till exempel **Ny** › **Sandlåda**.
- Tecknet › skiljer stegen i en meny åt.
- `Teckensnitt med fast bredd` används för fil- och mappnamn samt för det du skriver in.
- Rutor med **Anmärkning** eller **Tips** innehåller viktiga tillägg.

Begrepp som *VHDX*, *kontrollpunkt* eller *växel* förklaras i [Ordlista](#glossary) i slutet.
