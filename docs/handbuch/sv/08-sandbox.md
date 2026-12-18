# Windows-sandlåda {#windows-sandbox}

Windows-sandlåda är ett nytt, tomt Windows i ett fönster. Allt du gör i den försvinner när du stoppar den – program, filer, inställningar. Därför passar den för att öppna en fil från en okänd källa eller prova ett program utan att ändra ditt eget Windows.

I Isolarium skapar du **sandlådeprofiler** för detta. En profil bestämmer vilka mappar på din dator som sandlådan får se, om den får gå ut på internet och hur mycket minne den får. Profiler sparas som `.wsb`-filer och kan även startas med ett dubbelklick i Utforskaren.

![En markerad sandlådeprofil i översikten med dess detaljer.](../images/en/06-sandbox-details.png)

1. **Starta** (Start) – kontrollerar profilen och startar sandlådan.
2. **Redigera** (Edit) – öppnar profilen för ändringar (det gör även ett dubbelklick på profilen).

Detaljerna till höger visar de delade mapparna, internetåtkomsten, minnet, de aktiverade enheterna, ett eventuellt inloggningskommando och var profilfilen är lagrad.

## Skapa och redigera en profil {#creating-and-editing-a-profile}

Välj **Ny** › **Sandlåda** › **Ny profil …** eller markera en befintlig profil och klicka på **Redigera**.

![En sandlådeprofil med två delade mappar.](../images/en/07-sandbox-profil.png){width=13cm}

**Profilnamn** – under det här namnet visas profilen i översikten.

**Delade mappar** – mappar på din dator som visas på skrivbordet i sandlådan:

1. **Lägg till mapp …** (Add folder …) delar en mapp.
2. **Lägg till enhet …** (Add drive …) delar en hel enhet, även en USB-enhet eller en nätverksenhet. Nätverksenheter ansluts via sin serversökväg.
3. **Skrivåtkomst** (Write access) – en ny delad mapp är alltid **skrivskyddad**: program i sandlådan kan öppna filerna, men inte ändra eller ta bort dem. Markera kryssrutan bara där sandlådan verkligen måste skriva, till exempel för en mapp där resultat ska sparas. Isolarium påpekar varje delad mapp med skrivåtkomst.

Med papperskorgsikonen tar du bort en delad mapp. Filerna på din dator förblir då oförändrade.

**Inställningar** – **Internetåtkomst** (sandlådan får gå ut på internet och i nätverket; för delade mappar behövs det inte) och **Minne (MB)**.

**Avancerat** – fäller ut fler inställningar:

![De avancerade inställningarna för en sandlådeprofil.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Inställning | Betydelse | Standard |
|---|---|---|
| **Urklipp** | kopiera och klistra in mellan din dator och sandlådan | på |
| **Skrivare** | din dators skrivare i sandlådan | av |
| **Mikrofon**, **Kamera** | program i sandlådan får använda dem | av |
| **Grafikkort (vGPU)** | snabbare, men mindre isolerat | av |
| **Kommando efter inloggning** | ett program som körs automatiskt efter starten. Filen måste ligga i en delad mapp och anges med sin sökväg *i sandlådan*. Om fältet lämnas tomt öppnas den första delade mappen i Utforskaren. | tomt |

Längst ned i dialogrutan står **Resultat av kontrollen** (siffra 2 i bilden: **Kontrollera igen** (Check again)). Med **Spara** sparar du profilen, med **Spara och starta** startar du sandlådan direkt.

## Kontrollen före start {#the-check-before-starting}

Isolarium kontrollerar en profil vid varje ändring, när en enhet ansluts eller tas bort och var tionde sekund – utan att fönstret hänger sig.

- **Fel** spärrar starten, till exempel en delad mapp som inte längre finns, en frånkopplad nätverksenhet, en server som inte kan nås, mer minne än vad som finns installerat eller en inställning som en grupprincip spärrar. Varje meddelande talar om hur du åtgärdar felet.
- **Varningar** tillåter starten efter en fråga, till exempel vid skrivåtkomst till en delad mapp, till en nätverksenhet eller till en USB-enhet.

## Medan sandlådan körs {#while-the-sandbox-is-running}

Det kan bara köras **en** sandlåda åt gången. Statusfältet i Isolarium visar den sandlåda som körs och erbjuder **Stoppa** och **Öppna fönster**.

> **Anmärkning:** Om du stänger sandlådans fönster stoppas inte sandlådan – den fortsätter att köras i bakgrunden och använder minne. Om du vill stoppa den väljer du **Stoppa** i statusfältet eller **Stäng av** i åtgärdsfältet. Alla program och ändringar i sandlådan går då förlorade; de delade mapparna på din dator finns kvar.

## Lägga till en befintlig profil {#adding-an-existing-profile}

Om du redan har en `.wsb`-fil (till exempel från en kollega) lägger du till den med **Ny** › **Sandlåda** › **Lägg till befintlig profil (.wsb) …**.

![En befintlig .wsb-fil kontrolleras innan den läggs till.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium kontrollerar filen först: format, okända poster, delade mappar och inloggningskommando. Var särskilt uppmärksam på delade mappar med skrivåtkomst och på ett inloggningskommando – båda bör komma från en betrodd källa. Med **Lägg till** kopieras filen oförändrad till profilmappen i Isolarium; originalet förblir som det är.

> **Tips:** Utan den nya versionen av Windows-sandlåda (kommandot `wsb.exe`) startar Isolarium profiler via en `.wsb`-fil. Sandlådan kan då bara stoppas via sitt eget fönster. Ett aktuellt Windows 11 innehåller den nya versionen.
