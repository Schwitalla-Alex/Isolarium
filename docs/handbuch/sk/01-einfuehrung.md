# Čo je Isolarium? {#what-is-isolarium}

Isolarium je bezplatný program pre Windows 11, pomocou ktorého môžete pohodlne ovládať dve vstavané funkcie systému Windows:

- **Hyper-V** – vďaka nemu bežia na vašom počítači úplné *virtuálne počítače* (skrátene VM), teda druhý (tretí, štvrtý …) počítač v okne. Virtuálny počítač je vhodný na vyskúšanie iného operačného systému, na testovanie programov alebo ako izolované pracovné prostredie, ktoré sa zachová.
- **Windows Sandbox** – čerstvé, prázdne prostredie Windows, ktoré po zatvorení zmizne bez stopy. Ideálne na bezpečné otvorenie neznámeho súboru alebo programu.

Obe funkcie patria k systému Windows, no bez pomocných nástrojov sa dajú ovládať iba cez trochu neprehľadnú správu Hyper-V alebo príkazmi v PowerShelli. Isolarium spája všetko do **jedného okna** a pri každom kroku vysvetľuje, čo sa deje. Nepotrebujete na to **žiadne znalosti PowerShellu**.

Čo Isolarium dokáže:

- vytvárať, spúšťať, vypínať, pripájať a odstraňovať virtuálne počítače,
- vytvárať, obnovovať a odstraňovať *kontrolné body* (body obnovenia) virtuálneho počítača,
- vytvárať profily pre Windows Sandbox – so zdieľanými priečinkami, prístupom na internet a ďalšími nastaveniami,
- preberať virtuálne počítače z programov **VirtualBox** alebo **VMware** a importovať existujúce **exporty Hyper-V**,
- vytvoriť **obraz systému** spusteného systému Windows, ktorý neskôr pobeží ďalej ako virtuálny počítač.

> **Poznámka:** Isolarium nič nezmení na vašich virtuálnych počítačoch, pevných diskoch ani nastaveniach bez vášho výslovného potvrdenia. Pred každým krokom, ktorý niečo odstráni alebo prepíše, sa program opýta.

## O tejto príručke {#about-this-manual}

Príručka opisuje Isolarium vo verzii uvedenej na titulnej strane. Obrázky zobrazujú anglické rozhranie vo svetlom motíve (obrázky v slovenčine zatiaľ neexistujú) a červené čísla na obrázkoch pomáhajú priradiť prvky k popisom v texte. Názvy, ktoré sa začínajú na **TEST-**, sú príklady; vaše vlastné položky sa volajú inak. Osobné údaje sú na obrázkoch nahradené zástupnými textami: „User“ pre meno používateľa a „PC01“ pre názov počítača.

Zápis v tejto príručke:

- **Tučným písmom** sú vyznačené tlačidlá, položky ponuky a polia tak, ako sa volajú v aplikácii Isolarium, napríklad **Nový** › **Sandbox**.
- Znak › oddeľuje kroky ponuky.
- `Neproporcionálne písmo` označuje názvy súborov a priečinkov, ako aj zadávaný text.
- Rámčeky s nadpisom **Poznámka** alebo **Tip** obsahujú dôležité doplnenia.

Pojmy ako *VHDX*, *kontrolný bod* alebo *prepínač* vysvetľuje [Slovník pojmov](#glossary) na konci.
