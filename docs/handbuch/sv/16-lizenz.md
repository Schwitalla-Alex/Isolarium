# Licens, dataskydd och kontakt {#license-privacy-and-contact}

## Licens {#license}

Isolarium är fri programvara under **Apache License 2.0**. Du får använda, sprida och ändra programmet kostnadsfritt; detaljerna finns i filen `LICENSE`, som medföljer varje nedladdning. Isolarium tillhandahålls utan garanti.

Bibliotek som Isolarium använder och deras licenser anges i filen `THIRD-PARTY-NOTICES.md`. **Disk2vhd** (Microsoft Sysinternals) och **qemu-img** (QEMU) är fristående program med egna licenser. De ingår inte i Isolarium och installeras bara om du vill det.

Hyper-V, Windows och Windows Sandbox är varumärken som tillhör Microsoft. VirtualBox är ett varumärke som tillhör Oracle, VMware ett varumärke som tillhör Broadcom. Isolarium är ett oberoende projekt och har ingen koppling till något av dessa företag.

## Dataskydd {#privacy}

- Isolarium samlar **inte** in några användningsdata och skickar ingenting till utvecklaren eller till tredje part.
- Alla inställningar stannar på din dator i datamappen `%LOCALAPPDATA%\Isolarium`.
- Isolarium går bara ut på internet när du själv startar det: till exempel när du öppnar en sida i webbläsaren eller vid en installation med winget.
- En **systemavbildning** innehåller alla data på din dator okrypterat. Förvara den säkert och lämna inte ut den (se kapitlet [Systemavbildning](#system-image)).

## Kontakt och källkod {#contact-and-source-code}

Källkod, nedladdningar och alla versioner hittar du på GitHub:

**<https://github.com/Schwitalla-Alex/Isolarium>**

Felrapporter, frågor och idéer är välkomna – helst som *Issue*:

**<https://github.com/Schwitalla-Alex/Isolarium/issues>**

Rapportera inte säkerhetsluckor offentligt, utan så som det beskrivs i projektets fil `SECURITY.md`.
