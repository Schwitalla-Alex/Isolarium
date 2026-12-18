# Virtuální počítače {#virtual-machines}

Virtuální počítač (VM) je plnohodnotný počítač, který běží jako program ve vašem počítači. Má vlastní paměť, vlastní procesory a vlastní pevný disk – *soubor VHDX* na vašem skutečném disku. Co se děje ve virtuálním počítači, zůstává ve virtuálním počítači.

## Vytvoření nového virtuálního počítače {#creating-a-new-vm}

Zvolte **Nový** › **Virtuální počítač** › **Vytvořit od začátku …**. Otevře se dialogové okno **Nový virtuální počítač**.

![Dialogové okno „Nový virtuální počítač“ po kliknutí na „Výchozí hodnoty pro Windows 11“.](../images/en/04-neue-vm.png){width=13cm}

1. **Název** (Name) – název virtuálního počítače, například „Windows 11 Test“. Zobrazí se v přehledu a ve Správci technologie Hyper-V.
2. **Výchozí hodnoty pro Windows 11** (Windows 11 defaults) – jedním kliknutím nastaví všechny hodnoty, které Windows 11 potřebuje jako hostovaný operační systém: generace 2, 4 GB paměti, 2 procesory, pevný disk 64 GB, zabezpečené spouštění a virtuální TPM. Síť zůstává záměrně vypnutá, aby se virtuální počítač nechtěně nedostal do sítě.
3. **Vytvořit VM** (Create VM) – vytvoří virtuální počítač. Tlačítko je aktivní, až když jsou všechny údaje v pořádku.

Další části dialogového okna:

| Část | Význam |
|---|---|
| **Umístění** | Kam Hyper-V ukládá soubory virtuálního počítače. Možnost **Výchozí** převezme složku z nastavení Hyper-V. Isolarium okamžitě zkontroluje, zda tam váš účet smí zapisovat. |
| **Generace** | **Generace 2 (UEFI, doporučeno)** pro všechny aktuální systémy; **Generace 1** jen pro velmi staré operační systémy. Generaci už později nelze změnit. |
| **Paměť a procesor** | Paměť při spuštění v MB a počet procesorů. S možností **Použít dynamickou paměť** vrací virtuální počítač nevyužitou paměť počítači. |
| **Pevný disk** | vytvořit nový soubor VHDX (roste až s obsahem), použít existující nebo zatím žádný |
| **Kontrolní body** | Možnost **Automatické kontrolní body** vytvoří při každém spuštění kontrolní bod (výchozí: vypnuto). |
| **Síť a instalace** | virtuální *přepínač* pro síť a **Instalační médium**, většinou soubor ISO se systémem Windows nebo Linux |
| **Zabezpečení** | **Zabezpečené spouštění** se šablonou „Microsoft Windows“ nebo – pro mnoho systémů Linux – „Microsoft UEFI Certificate Authority“ a k tomu **Povolit virtuální TPM** (vyžaduje Windows 11) |

Chybné údaje Isolarium okamžitě označí a vysvětlí, co je třeba změnit.

> **Tip:** Pokud má mít virtuální počítač přístup k síti, zvolte v části **Síť** přepínač „Default Switch“. Virtuální počítač se tak dostane na internet přes váš počítač, aniž by byl viditelný ve firemní síti.

## Spuštění a ukončení virtuálního počítače a připojení k němu {#starting-connecting-to-and-stopping-a-vm}

Vyberte virtuální počítač v seznamu. Panel akcí pak nabízí:

| Tlačítko | Účinek |
|---|---|
| **Spustit** | zapne virtuální počítač |
| **Ukončit** | řádně vypne operační systém ve virtuálním počítači (jako „Start“ › „Vypnout“) |
| **Vypnout** | okamžitě vypne virtuální počítač – jako vytažení zástrčky. Neuložená data ve virtuálním počítači se ztratí; Isolarium se proto zeptá. |
| **Pozastavit** / **Pokračovat** | zmrazí virtuální počítač, případně ho nechá běžet dál |
| **Připojit** | otevře okno virtuálního počítače (obrazovka, klávesnice, myš) |
| **Odstranit** | odstraní virtuální počítač (viz níže) |

Poklikáním na virtuální počítač se také otevře jeho okno.

## Kontrolní body {#checkpoints}

*Kontrolní bod* zachytí stav virtuálního počítače – jako bod obnovení. Vytvořte ho před aktualizací nebo experimentem; když se něco pokazí, vrátíte se k němu.

Kontrolní body vybraného virtuálního počítače se zobrazují vpravo v části **Kontrolní body** jako strom (viz obrázek přehledu). Údaj „Z tohoto bodu vychází aktuální stav virtuálního počítače“ ukazuje, od kterého kontrolního bodu virtuální počítač právě běží dál.

- **Vytvořit** – vytvoří nový kontrolní bod; Isolarium se zeptá na název.
- **Použít** – vrátí virtuální počítač do vybraného kontrolního bodu. Všechny změny od posledního kontrolního bodu se přitom ztratí. Pokud chcete aktuální stav zachovat, vytvořte předtím nový kontrolní bod.
- **Odstranit** – odstraní vybraný kontrolní bod. Aktuální stav virtuálního počítače zůstane zachován, k tomuto kontrolnímu bodu se ale už nemůžete vrátit.

> **Poznámka:** Kontrolní body nenahrazují zálohování dat. Jsou uložené vedle pevného disku virtuálního počítače a přijdete o ně spolu s ním.

## Odstranění virtuálního počítače {#deleting-a-vm}

Vyberte virtuální počítač a na panelu akcí klikněte na **Odstranit**.

![Před odstraněním se Isolarium zeptá; bez zaškrtnutí zůstanou pevné disky zachovány.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium odstraní virtuální počítač a jeho kontrolní body z Hyper-V. **Virtuální pevné disky zůstanou zachovány**, pokud výslovně nezaškrtnete **Trvale odstranit také virtuální pevné disky**. Dialogové okno pak přesně ukáže, které soubory budou odstraněny – trvale, ne do Koše. Pokud virtuální počítač ještě běží, před odstraněním se vypne.

## Import exportu Hyper-V {#importing-a-hyper-v-export}

Virtuální počítač, který byl zálohován příkazem **Exportovat** ve Správci technologie Hyper-V (například v jiném počítači), získáte zpět pomocí nabídky **Nový** › **Virtuální počítač** › **Importovat export Hyper-V …**. Nejprve vyberte složku exportu.

![Import exportu Hyper-V s kopií, novým názvem a volbou sítě.](../images/en/11-hyperv-import.png){width=13cm}

- **Kopírovat s novým ID (doporučeno)** – soubory se zkopírují do výchozích složek Hyper-V. Export zůstane beze změny a lze ho importovat znovu.
- **Zaregistrovat na místě** – nic se nekopíruje; virtuální počítač běží přímo ze složky exportu. Je to rychlé a šetří to místo, ale složku pak nelze přesunout ani odstranit.

Pokud název už existuje, Isolarium navrhne volný. Pokud chybí přepínač, ke kterému byl virtuální počítač v exportu připojen, zvolte v části **Síťové adaptéry** existující přepínač nebo „Bez sítě“. Před importem Hyper-V zkontroluje, zda virtuální počítač může v tomto počítači běžet (**Kontrola (Compare-VM)**). Tlačítkem **Importovat** import zahájíte; podle velikosti to trvá několik minut.
