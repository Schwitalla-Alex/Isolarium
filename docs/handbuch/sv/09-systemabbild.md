# Systemavbildning {#system-image}

En systemavbildning är en kopia av ditt Windows som körs, i form av en virtuell hårddisk (VHDX). Från den kan du senare skapa en virtuell dator – till exempel för att kunna fortsätta använda en gammal dator med alla dess program efter att den har tagits ur bruk.

Isolarium använder för detta det kostnadsfria programmet **Disk2vhd** från Microsoft (Sysinternals). Det ingår inte i Isolarium; om det saknas erbjuder Isolarium att installera det.

> **Viktigt – läs detta före den första avbildningen:**
>
> - Avbildningen innehåller **alla data** på den här datorn – dokument, sparade lösenord, certifikat – och dessutom **okrypterat**. Skydda VHDX-filen väl och lämna inte ut den.
> - På en arbetsdator kan en sådan kopia behöva stämmas av inom företaget (till exempel med IT-avdelningen).
> - En virtuell dator som skapas från avbildningen har samma datornamn och samma domänmedlemskap som din dator. Den får därför **inte anslutas till samma nätverk** – Isolarium skapar den utan nätverk.
> - Öppna inte VHDX-filen med ett dubbelklick på din dator innan den virtuella datorn har startats första gången. Då monteras den som en enhet, vilket kan ändra startkonfigurationen.

## Skapa en avbildning {#creating-an-image}

Välj **Ny** › **Systemavbildning** › **Skapa ny …**.

![Dialogrutan ”Skapa systemavbildning” med kontrollerna före start.](../images/en/10-systemabbild.png){width=13cm}

1. **Målmapp** (Target folder) – välj med **Bläddra …** (Browse …) en mapp med tillräckligt mycket ledigt utrymme, helst på en annan enhet eller en extern hårddisk. **Filnamn** (File name) är förifyllt med datornamn och datum.
2. **Kontroller före start** (Checks before starting) – Isolarium kontrollerar om Disk2vhd finns och är äkta signerat, vilka volymer som ska ingå i avbildningen, om BitLocker är aktivt, om målmappen är lämplig (filsystem, ledigt utrymme) och vilka behörigheter som behövs. Med **Kontrollera igen** (Check again) upprepar du kontrollen, till exempel när du har installerat Disk2vhd.

Om Disk2vhd saknas har du tre möjligheter: **Installera Disk2vhd (winget)** installerar ”Sysinternals Suite” från Microsoft; **Öppna nedladdningssidan** leder till Microsofts sida; med **Välj sökväg till Disk2vhd …** anger du en fil som redan finns.

Under **Välj i Disk2vhd** visar Isolarium vilka volymer du ska markera i Disk2vhd och vilka inte. Klicka sedan på **Starta** och bekräfta säkerhetsmeddelandet. Efter frågan från Kontroll av användarkonto öppnas Disk2vhd:

1. Markera **Use Vhdx** och **Use Volume Shadow Copy**.
2. Ange den sökväg som Isolarium visar som **VHD File name** (knappen **Kopiera sökväg**).
3. Markera bara de volymer som Isolarium anger och klicka på **Create**.

Under tiden visar Isolarium ett uppskattat förlopp; det exakta läget visar Disk2vhd i sitt eget fönster. Beroende på datamängden tar det från några minuter till flera timmar. Avbildningen är klar när Disk2vhd till sist visar ”Completed”.

## Skapa en virtuell dator från avbildningen {#creating-a-vm-from-the-image}

Färdiga avbildningar visas i översikten med typen **Avbildning**. Markera en och klicka på **Skapa VM från avbildning** (eller i dialogrutan på **Skapa VM från den här avbildningen**). Dialogrutan ”Ny virtuell dator” öppnas med lämpliga standardvärden: generation 2, VHDX-filen som hårddisk, säker start, TPM och **inget nätverk**.

En avbildning som du har skapat någon annanstans lägger du till i listan med **Ny** › **Systemavbildning** › **Lägg till befintlig avbildning …**.

> **Anmärkning:** Om den virtuella datorn från en avbildning inte startar är din dator kanske fortfarande installerad i det gamla BIOS-läget. Skapa då den virtuella datorn med **Generation 1**.
