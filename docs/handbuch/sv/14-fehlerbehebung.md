# Felsökning {#troubleshooting}

## Läsa felmeddelanden {#reading-error-messages}

Om något går fel visar Isolarium ett meddelande som förklarar orsaken med begripliga ord och talar om vad du kan göra. Med **Visa information** ser du dessutom den tekniska texten och relevanta poster från händelseloggen för Hyper-V. **Kopiera** lägger allt i Urklipp – praktiskt när du söker hjälp eller rapporterar ett fel.

Oväntade fel skriver Isolarium dessutom till en loggfil i mappen `%LOCALAPPDATA%\Isolarium\Logs`.

## Vanliga problem och lösningar {#common-problems-and-solutions}

| Problem | Orsak och lösning |
|---|---|
| Vid starten visas ”Ingen behörighet för Hyper-V”. | Ditt konto är varken administratör eller medlem i gruppen ”Hyper-V-administratörer” – eller så gäller medlemskapet ännu inte. Logga ut från Windows en gång och logga in igen. Se kapitlet [Första start och behörigheter](#first-start-and-permissions). |
| Inga virtuella datorer visas i översikten. | Hyper-V är inte aktiverat, eller Isolarium körs utan de nödvändiga behörigheterna (”Fortsätt ändå”). Kontrollera statusfältet längst ned till vänster och kapitlet [Systemkrav](#system-requirements). |
| En virtuell dator startar inte: ”inte tillräckligt med minne”. | Minska den virtuella datorns minne, stoppa andra virtuella datorer eller sandlådan, eller stäng program som använder mycket minne. |
| En virtuell dator startar, men visar bara ”No operating system was loaded” eller startar inte operativsystemet. | Inget installationsmedium är isatt, eller så passar inte säker start till gästoperativsystemet. För Linux väljer du mallen ”Microsoft UEFI Certificate Authority” eller stänger av säker start. |
| Windows 11 kan inte installeras i den virtuella datorn (”Den här datorn kan inte köra Windows 11”). | Den virtuella datorn behöver generation 2, säker start, en virtuell TPM och minst 4 GB minne. Enklast är att skapa den med **Standardvärden för Windows 11**. |
| Den virtuella datorn har ingen internetanslutning. | Ingen växel är tilldelad. Välj ”Default Switch” i Hyper-V-hanteraren eller när du skapar den virtuella datorn under **Nätverk**. |
| Sandlådan startar inte, profilen visar ett fel. | Läs resultatet av kontrollen i profilen: oftast saknas en delad mapp, en nätverksenhet är frånkopplad eller minnet är inställt för högt. Åtgärda felet och klicka på **Kontrollera igen**. |
| ”En sandlåda körs redan … – stoppa den först.” | Windows tillåter bara en sandlåda åt gången. Stoppa den som körs med **Stoppa** i statusfältet. |
| Sandlådans fönster är stängt, men datorn är fortfarande långsam. | Sandlådan fortsätter att köras i bakgrunden. Stoppa den med **Stoppa** i statusfältet. |
| Systemavbildning: ”Disk2vhd tillgängligt – Fel”. | Disk2vhd är inte installerat. Klicka på **Installera Disk2vhd (winget)** och sedan på **Kontrollera igen**. |
| Migrering: `.vdi` eller `.vmdk` kan inte konverteras. | Verktyget qemu-img saknas. Isolarium erbjuder att installera det; därefter **Kontrollera igen**. |
| Windows visar ”Windows skyddade datorn” vid starten. | Isolarium är inte digitalt signerat. Se kapitlet [Installation](#installation), avsnittet om SmartScreen-varningen. |

## Rapportera ett fel {#reporting-a-problem}

Om inget av detta hjälper rapporterar du felet via projektets *Issues* på GitHub (se kapitlet [Licens, dataskydd och kontakt](#license-privacy-and-contact)). Det är till hjälp att ange:

- versionen från **Hjälp** › **Om Isolarium**,
- vad du gjorde och vad som hände i stället,
- texten i felmeddelandet (knappen **Kopiera**).

> **Anmärkning:** Felmeddelanden och loggar kan innehålla användar-, dator- eller mappnamn. Kontrollera texten innan du publicerar den och ersätt personliga uppgifter. För skärmbilder kan du starta Isolarium med `--screenshot`; då ersätter programmet själv dessa uppgifter med platshållare.
