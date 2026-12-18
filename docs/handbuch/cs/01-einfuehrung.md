# Co je Isolarium? {#what-is-isolarium}

Isolarium je bezplatný program pro Windows 11, se kterým můžete pohodlně ovládat dvě vestavěné funkce systému Windows:

- **Hyper-V** – díky této funkci běží ve vašem počítači plnohodnotné *virtuální počítače* (zkráceně VM), tedy druhý (třetí, čtvrtý …) počítač v okně. Virtuální počítač se hodí k vyzkoušení jiného operačního systému, k testování programů nebo jako oddělené pracovní prostředí, které zůstane zachované.
- **Windows Sandbox** – čisté, prázdné prostředí Windows, které po zavření beze stopy zmizí. Ideální k bezpečnému otevření neznámého souboru nebo programu.

Obě funkce jsou součástí systému Windows, ale bez pomocných nástrojů je lze ovládat jen přes poněkud nepřehlednou správu technologie Hyper-V nebo pomocí příkazů v prostředí PowerShell. Isolarium spojuje vše v **jednom okně** a u každého kroku vysvětluje, co se děje. **Znalost prostředí PowerShell** k tomu nepotřebujete.

Co Isolarium umí:

- vytvářet, spouštět, ukončovat a odstraňovat virtuální počítače a připojovat se k nim,
- vytvářet, obnovovat a odstraňovat *kontrolní body* (body obnovení) virtuálního počítače,
- vytvářet profily pro funkci Windows Sandbox – se sdílenými složkami, přístupem k internetu a dalšími nastaveními,
- převzít virtuální počítače z programů **VirtualBox** nebo **VMware** a importovat existující **exporty Hyper-V**,
- vytvořit kopii běžícího systému Windows (**bitová kopie systému**), která později poběží dál jako virtuální počítač.

> **Poznámka:** Isolarium nic nemění na vašich virtuálních počítačích, discích ani nastaveních, aniž byste to výslovně potvrdili. Před každým krokem, který něco odstraní nebo přepíše, se program zeptá.

## O této příručce {#about-this-manual}

Příručka popisuje Isolarium ve verzi uvedené na titulní straně. Obrázky zobrazují anglické rozhraní ve světlém motivu (obrázky v češtině zatím nejsou); červená čísla na obrázcích pomáhají přiřadit prvky k popisům v textu. Názvy začínající na **TEST-** jsou příklady; vaše vlastní položky se jmenují jinak. Osobní údaje jsou na obrázcích nahrazeny zástupnými texty: „User“ místo uživatelského jména a „PC01“ místo názvu počítače.

Způsoby zápisu v této příručce:

- **Tučně** jsou vyznačena tlačítka, položky nabídek a pole tak, jak se jmenují v Isolarium, například **Nový** › **Sandbox**.
- Znak › odděluje jednotlivé kroky v nabídce.
- `Neproporcionální písmo` označuje názvy souborů a složek a zadávaný text.
- Rámečky s nápisem **Poznámka** nebo **Tip** obsahují důležitá doplnění.

Pojmy jako *VHDX*, *kontrolní bod* nebo *přepínač* vysvětluje [Glosář](#glossary) na konci.
