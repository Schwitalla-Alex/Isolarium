# Windows Sandbox {#windows-sandbox}

Windows Sandbox je čistý, prázdný systém Windows v okně. Vše, co v něm uděláte, při zastavení zmizí – programy, soubory, nastavení. Hodí se proto k otevření souboru z neznámého zdroje nebo k vyzkoušení programu, aniž byste změnili svůj vlastní systém Windows.

V Isolarium k tomu vytváříte **profily sandboxu**. Profil určuje, které složky vašeho počítače smí sandbox vidět, zda smí na internet a kolik paměti dostane. Profily se ukládají jako soubory `.wsb` a lze je spustit i poklikáním v Průzkumníku souborů.

![Vybraný profil sandboxu v přehledu s podrobnostmi.](../images/en/06-sandbox-details.png)

1. **Spustit** (Start) – zkontroluje profil a spustí sandbox.
2. **Upravit** (Edit) – otevře profil ke změně (stejně jako poklikání na profil).

Podrobnosti vpravo ukazují sdílené složky, přístup k internetu, paměť, zapnutá zařízení, případný příkaz po přihlášení a umístění souboru profilu.

## Vytvoření a úprava profilu {#creating-and-editing-a-profile}

Zvolte **Nový** › **Sandbox** › **Nový profil …**, nebo vyberte existující profil a klikněte na **Upravit**.

![Profil sandboxu se dvěma sdílenými složkami.](../images/en/07-sandbox-profil.png){width=13cm}

**Název profilu** – pod tímto názvem se profil zobrazí v přehledu.

**Sdílené složky** – složky vašeho počítače, které se v sandboxu zobrazí na ploše:

1. **Přidat složku …** (Add folder …) sdílí složku.
2. **Přidat jednotku …** (Add drive …) sdílí celou jednotku, také jednotku USB nebo síťovou jednotku. Síťové jednotky se připojují pomocí cesty na serveru.
3. **Přístup pro zápis** (Write access) – nové sdílené složky jsou vždy **jen pro čtení**: programy v sandboxu mohou soubory otevřít, ale ne změnit ani odstranit. Políčko zaškrtněte jen tam, kde sandbox opravdu musí zapisovat, například u složky pro odkládání souborů. Isolarium upozorní na každou sdílenou složku s přístupem pro zápis.

Ikonou koše sdílenou složku odeberete. Soubory ve vašem počítači přitom zůstanou beze změny.

**Nastavení** – **Přístup k internetu** (sandbox smí na internet a do sítě; pro sdílené složky to není potřeba) a **Paměť (MB)**.

**Upřesnit** – rozbalí další nastavení:

![Upřesňující nastavení profilu sandboxu.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Nastavení | Význam | Výchozí |
|---|---|---|
| **Schránka** | kopírování a vkládání mezi vaším počítačem a sandboxem | zapnuto |
| **Tiskárna** | tiskárny vašeho počítače v sandboxu | vypnuto |
| **Mikrofon**, **Kamera** | programy v sandboxu je smí používat | vypnuto |
| **Grafická karta (vGPU)** | rychlejší, ale méně oddělené | vypnuto |
| **Příkaz po přihlášení** | program, který se po spuštění automaticky spustí. Soubor musí ležet ve sdílené složce a musí být zadán svou cestou *v sandboxu*. Pokud pole zůstane prázdné, otevře se v Průzkumníku souborů první sdílená složka. | prázdné |

Dole v dialogovém okně je **Výsledek kontroly** (číslo 2 na obrázku: **Zkontrolovat znovu** (Check again)). Tlačítkem **Uložit** profil uložíte, tlačítkem **Uložit a spustit** sandbox rovnou spustíte.

## Kontrola před spuštěním {#the-check-before-starting}

Isolarium kontroluje profil při každé změně, při připojení nebo odpojení jednotky a každých deset sekund – aniž by okno přitom přestalo reagovat.

- Zprávy typu **Chyba** blokují spuštění, například sdílená složka, která už neexistuje, odpojená síťová jednotka, nedostupný server, více paměti, než je v počítači nainstalováno, nebo nastavení, které blokují zásady skupiny. Každá zpráva říká, jak chybu odstranit.
- Zprávy typu **Upozornění** umožní spuštění po potvrzení, například u přístupu pro zápis do sdílené složky, na síťovou jednotku nebo na jednotku USB.

## Když sandbox běží {#while-the-sandbox-is-running}

Současně může běžet vždy jen **jeden** sandbox. Stavový řádek Isolarium zobrazuje běžící sandbox a nabízí tlačítka **Zastavit** a **Otevřít okno**.

> **Poznámka:** Zavřením okna sandboxu se sandbox nezastaví – běží dál na pozadí a zabírá paměť. K zastavení zvolte **Zastavit** na stavovém řádku nebo **Vypnout** na panelu akcí. Všechny programy a změny v sandboxu se přitom ztratí; sdílené složky ve vašem počítači zůstanou zachovány.

## Přidání existujícího profilu {#adding-an-existing-profile}

Pokud už máte soubor `.wsb` (například od někoho z vašeho týmu), převezmete ho pomocí nabídky **Nový** › **Sandbox** › **Přidat existující profil (.wsb) …**.

![Existující soubor .wsb se před převzetím zkontroluje.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium soubor nejprve zkontroluje: formát, neznámé položky, sdílené složky a příkaz po přihlášení. Dejte pozor hlavně na sdílené složky s přístupem pro zápis a na příkaz po přihlášení – obojí by mělo pocházet z důvěryhodného zdroje. Tlačítkem **Přidat** se soubor beze změny zkopíruje do složky profilů Isolarium; originál zůstane, jak je.

> **Tip:** Bez nové verze funkce Windows Sandbox (příkaz `wsb.exe`) spouští Isolarium profily pomocí souboru `.wsb`. Sandbox pak lze zastavit jen v jeho vlastním okně. Aktuální Windows 11 novou verzi obsahuje.
