# Časté dotazy {#frequently-asked-questions}

**Stojí Isolarium něco?**
Ne. Isolarium je svobodný software pod licencí Apache 2.0 a zůstane zdarma – bez reklamy a bez předplatného.

**Funguje Isolarium ve Windows 11 Home?**
Ne. Windows 11 Home neobsahuje Hyper-V ani Windows Sandbox. Isolarium sice lze nainstalovat, ale nemůže tam nic spravovat.

**Potřebuji práva správce?**
Pro instalaci „Jen pro mě“ ne; instalace „Pro všechny uživatele“ si o ně jednou řekne. Pro práci s virtuálními počítači potřebujete buď práva správce, nebo členství ve skupině „Správci technologie Hyper-V“ (doporučeno). Sandbox funguje bez obojího.

**Mění Isolarium mé existující virtuální počítače?**
Jen když to výslovně zadáte, například pomocí příkazů **Spustit**, **Použít kontrolní bod** nebo **Odstranit**. Před každým krokem, který něco odstraní nebo přepíše, se Isolarium zeptá.

**Mohu dál používat Správce technologie Hyper-V?**
Ano. Isolarium pracuje se stejnými virtuálními počítači jako Správce technologie Hyper-V. Změny v jednom z obou programů jsou ve druhém vidět po příští aktualizaci.

**Jaký je rozdíl mezi virtuálním počítačem a sandboxem?**
Virtuální počítač je trvalý počítač: co v něm nainstalujete, zůstane zachováno. Může mít libovolný operační systém. Sandbox je vždy čistý systém Windows, který při zastavení beze stopy zmizí – ideální pro jednorázové, riskantní věci.

**Zůstanou mé soubory ze sandboxu zachovány?**
Jen když je uložíte do sdílené složky **s přístupem pro zápis**. Vše ostatní při zastavení sandboxu zmizí.

**Mohu spustit dva sandboxy současně?**
Ne, Windows dovoluje jen jeden sandbox současně.

**Kam Isolarium ukládá moje nastavení?**
Do složky `%LOCALAPPDATA%\Isolarium`. Viz kapitola [Odinstalace a složka dat](#uninstalling-and-the-data-folder).

**Mohu Isolarium nosit s sebou na USB flash disku?**
Přenosná verze (ZIP) běží bez instalace. Nastavení jsou ale vždy uložena v uživatelském profilu daného počítače.

**Odesílá Isolarium data na internet?**
Ne. Isolarium neobsahuje žádnou telemetrii. Na internet se připojí, jen když sami něco spustíte – například **Nahlásit chybu v překladu** (otevře prohlížeč) nebo instalaci Disk2vhd či qemu-img pomocí winget.

**Je Isolarium k dispozici také v češtině?**
Ano – Isolarium je k dispozici v 25 jazycích, mezi nimi v češtině (strojový překlad) a v angličtině (ručně zkontrolováno). Přepnout jazyk můžete vpravo dole na stavovém řádku (viz kapitola [Jazyky](#languages)).
