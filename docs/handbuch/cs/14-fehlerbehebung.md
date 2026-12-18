# Řešení potíží {#troubleshooting}

## Čtení chybových zpráv {#reading-error-messages}

Když se něco pokazí, zobrazí Isolarium zprávu, která srozumitelně vysvětlí příčinu a řekne, co můžete udělat. Tlačítkem **Zobrazit podrobnosti** uvidíte navíc technický text a odpovídající záznamy z protokolu událostí Hyper-V. **Kopírovat** vloží vše do schránky – praktické, když hledáte pomoc nebo hlásíte chybu.

Neočekávané chyby Isolarium navíc zapisuje do souboru protokolu ve složce `%LOCALAPPDATA%\Isolarium\Logs`.

## Časté potíže a jejich řešení {#common-problems-and-solutions}

| Potíž | Příčina a řešení |
|---|---|
| Při spuštění se zobrazí „Žádné oprávnění pro Hyper-V“. | Váš účet není správcem ani členem skupiny „Správci technologie Hyper-V“ – nebo členství ještě neplatí. Jednou se odhlaste ze systému Windows a znovu se přihlaste. Viz kapitola [První spuštění a oprávnění](#first-start-and-permissions). |
| V přehledu se nezobrazují žádné virtuální počítače. | Hyper-V není zapnuté nebo Isolarium běží bez potřebných práv („Přesto pokračovat“). Zkontrolujte stavový řádek vlevo dole a kapitolu [Systémové požadavky](#system-requirements). |
| Virtuální počítač se nespustí: „nedostatek paměti“. | Snižte paměť virtuálního počítače, zastavte jiné virtuální počítače nebo sandbox, nebo zavřete programy náročné na paměť. |
| Virtuální počítač se spustí, ale zobrazí jen „No operating system was loaded“ nebo se nespustí systém. | Není vloženo instalační médium, nebo zabezpečené spouštění neodpovídá hostovanému operačnímu systému. Pro Linux zvolte šablonu „Microsoft UEFI Certificate Authority“ nebo zabezpečené spouštění vypněte. |
| Windows 11 nelze ve virtuálním počítači nainstalovat („Tento počítač nesplňuje požadavky“). | Virtuální počítač potřebuje generaci 2, zabezpečené spouštění, virtuální TPM a nejméně 4 GB paměti. Nejjednodušší je vytvořit ho pomocí tlačítka **Výchozí hodnoty pro Windows 11**. |
| Virtuální počítač nemá internet. | Není mu přiřazen žádný přepínač. Ve Správci technologie Hyper-V nebo při vytváření zvolte v části **Síť** přepínač „Default Switch“. |
| Sandbox se nespustí, profil ukazuje chybu. | Přečtěte si výsledek kontroly v profilu: většinou chybí sdílená složka, síťová jednotka je odpojená nebo je nastaveno příliš mnoho paměti. Chybu odstraňte a klikněte na **Zkontrolovat znovu**. |
| „Sandbox už běží (…) – nejprve ho zastavte.“ | Windows dovoluje jen jeden sandbox současně. Běžící sandbox zastavte tlačítkem **Zastavit** na stavovém řádku. |
| Okno sandboxu je zavřené, ale počítač zůstává pomalý. | Sandbox běží dál na pozadí. Zastavte ho tlačítkem **Zastavit** na stavovém řádku. |
| Bitová kopie systému: „Disk2vhd je k dispozici – Chyba“. | Disk2vhd není nainstalovaný. Klikněte na **Nainstalovat Disk2vhd (winget)** a potom na **Zkontrolovat znovu**. |
| Převzetí: soubor `.vdi` nebo `.vmdk` nelze převést. | Chybí nástroj qemu-img. Isolarium nabídne jeho instalaci; potom **Zkontrolovat znovu**. |
| Windows při spuštění hlásí „Windows ochránil váš počítač“. | Isolarium není digitálně podepsané. Viz kapitola [Instalace](#installation), oddíl o upozornění SmartScreen. |

## Nahlášení chyby {#reporting-a-problem}

Pokud nic z toho nepomůže, nahlaste prosím chybu prostřednictvím *Issues* projektu na GitHubu (viz kapitola [Licence, ochrana osobních údajů a kontakt](#license-privacy-and-contact)). Užitečné jsou:

- verze z nabídky **Nápověda** › **O aplikaci Isolarium**,
- co jste udělali a co se stalo místo toho,
- text chybové zprávy (tlačítko **Kopírovat**).

> **Poznámka:** Chybové zprávy a protokoly mohou obsahovat názvy uživatelů, počítačů nebo složek. Před zveřejněním text zkontrolujte a osobní údaje nahraďte. Pro snímky obrazovky můžete Isolarium spustit s parametrem `--screenshot`; pak tyto údaje samo nahradí zástupnými texty.
