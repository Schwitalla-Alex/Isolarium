# Hvad er Isolarium? {#what-is-isolarium}

Isolarium er et gratis program til Windows 11, som gør det nemt for dig at bruge to indbyggede funktioner i Windows:

- **Hyper-V** – med den kører komplette *virtuelle maskiner* (forkortet VM’er) på din computer, altså en anden (tredje, fjerde …) computer i et vindue. En VM er velegnet til at afprøve et andet operativsystem, til at teste programmer eller til et isoleret arbejdsmiljø, der bevares.
- **Windows Sandbox** – et nyt, tomt Windows-miljø, der forsvinder sporløst, når det lukkes. Ideelt til at åbne en ukendt fil eller et ukendt program uden risiko.

Begge funktioner er en del af Windows, men uden hjælpeværktøjer kan de kun betjenes via den noget uoverskuelige Hyper-V-administration eller med kommandoer i PowerShell. Isolarium samler det hele i **ét vindue** og forklarer i hvert trin, hvad der sker. Du behøver **ingen kendskab til PowerShell**.

Det kan Isolarium:

- oprette, starte, lukke, oprette forbindelse til og slette virtuelle maskiner,
- oprette, anvende og slette *kontrolpunkter* (gendannelsespunkter) for en VM,
- oprette profiler til Windows Sandbox – med delte mapper, internetadgang og flere indstillinger,
- overføre VM’er fra **VirtualBox** eller **VMware** og importere eksisterende **Hyper-V-eksporter**,
- oprette et **systembillede** af det kørende Windows, som senere kan køre videre som VM.

> **Bemærk:** Isolarium ændrer intet ved dine VM’er, harddiske eller indstillinger, uden at du udtrykkeligt bekræfter det. Før hvert trin, der sletter eller overskriver noget, spørger programmet først.

## Om denne vejledning {#about-this-manual}

Vejledningen beskriver Isolarium i den version, der står på titelbladet. Billederne viser den engelske brugerflade i det lyse tema (der findes endnu ingen billeder på dansk); de røde numre i billederne hjælper dig med at knytte elementerne til beskrivelserne i teksten. Navne, der begynder med **TEST-**, er eksempler; dine egne poster hedder noget andet. Personlige oplysninger er erstattet af pladsholdere i billederne: »User« for brugernavnet og »PC01« for computerens navn.

Skrivemåder i denne vejledning:

- Med **fed** skrift står knapper, menupunkter og felter, som de hedder i Isolarium, f.eks. **Ny** › **Sandkasse**.
- Tegnet › adskiller trinene i en menu.
- `Skrift med fast bredde` angiver fil- og mappenavne samt indtastninger.
- Bokse med **Bemærk** eller **Tip** indeholder vigtige tilføjelser.

Begreber som *VHDX*, *kontrolpunkt* eller *switch* forklares i [Ordliste](#glossary) til sidst.
