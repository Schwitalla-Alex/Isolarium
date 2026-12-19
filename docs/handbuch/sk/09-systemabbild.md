# Obraz systému {#system-image}

Obraz systému je kópia vášho spusteného systému Windows ako virtuálny pevný disk (VHDX). Neskôr z neho môžete vytvoriť virtuálny počítač – napríklad aby ste mohli ďalej používať starý počítač so všetkými jeho programami aj po jeho vyradení.

Isolarium na to používa bezplatný program **Disk2vhd** od spoločnosti Microsoft (Sysinternals). Nie je súčasťou aplikácie Isolarium; ak chýba, Isolarium ponúkne jeho inštaláciu.

> **Dôležité – prečítajte si pred prvým obrazom:**
>
> - Obraz obsahuje **všetky údaje** tohto počítača – dokumenty, uložené heslá, certifikáty – a to **nešifrované**. Súbor VHDX primerane chráňte a neposkytujte ho ďalej.
> - Na pracovnom počítači je takúto kópiu prípadne potrebné dohodnúť v rámci firmy (napríklad s oddelením IT).
> - Virtuálny počítač z obrazu má rovnaký názov počítača a rovnaké členstvo v doméne ako váš počítač. Preto **nesmie byť v tej istej sieti** – Isolarium ho vytvorí bez siete.
> - Pred prvým spustením virtuálneho počítača neotvárajte VHDX dvojitým kliknutím na svojom počítači. Tým sa pripojí ako jednotka a môže zmeniť konfiguráciu spúšťania.

## Vytvorenie obrazu {#creating-an-image}

Vyberte **Nový** › **Obraz systému** › **Vytvoriť nový …**.

![Dialógové okno „Vytvoriť obraz systému“ s kontrolami pred spustením.](../images/en/10-systemabbild.png){width=13cm}

1. **Cieľový priečinok** (Target folder) – pomocou tlačidla **Prehľadávať …** (Browse …) vyberte priečinok s dostatkom voľného miesta, najlepšie na inej jednotke alebo na externom pevnom disku. **Názov súboru** (File name) je vopred vyplnený názvom počítača a dátumom.
2. **Kontroly pred spustením** (Checks before starting) – Isolarium skontroluje, či je Disk2vhd k dispozícii a má pravý podpis, ktoré zväzky patria do obrazu, či je aktívny nástroj BitLocker, či je cieľový priečinok vhodný (systém súborov, voľné miesto) a aké práva sú potrebné. Tlačidlom **Skontrolovať znova** (Check again) kontrolu zopakujete, napríklad po inštalácii Disk2vhd.

Ak Disk2vhd chýba, máte tri možnosti: **Nainštalovať Disk2vhd (winget)** nainštaluje „Sysinternals Suite“ od spoločnosti Microsoft; **Otvoriť stránku na stiahnutie** vás prenesie na stránku spoločnosti Microsoft; pomocou tlačidla **Vybrať cestu k Disk2vhd …** zadáte už existujúci súbor.

V časti **Vybrať v Disk2vhd** Isolarium ukáže, ktoré zväzky máte v Disk2vhd začiarknuť a ktoré nie. Potom kliknite na **Spustiť** a potvrďte bezpečnostné upozornenie. Po výzve Kontroly používateľských kont sa otvorí Disk2vhd:

1. Začiarknite **Use Vhdx** a **Use Volume Shadow Copy**.
2. Do poľa **VHD File name** zadajte cestu, ktorú zobrazuje Isolarium (tlačidlo **Kopírovať cestu**).
3. Začiarknite iba zväzky, ktoré uvádza Isolarium, a kliknite na **Create**.

Isolarium medzitým zobrazuje odhadovaný priebeh; presný stav ukazuje Disk2vhd vo vlastnom okne. Podľa množstva údajov to trvá od niekoľkých minút až po hodiny. Obraz je úplný, keď Disk2vhd nakoniec ohlási „Completed“.

## Vytvorenie virtuálneho počítača z obrazu {#creating-a-vm-from-the-image}

Hotové obrazy sa v prehľade zobrazujú s typom **Obraz**. Vyberte jeden z nich a kliknite na **Vytvoriť VM z obrazu** (alebo v dialógovom okne na **Vytvoriť VM z tohto obrazu**). Otvorí sa dialógové okno „Nový virtuálny počítač“ s vhodnými predvoľbami: generácia 2, VHDX ako pevný disk, zabezpečené spustenie, TPM a **bez siete**.

Obraz, ktorý ste vytvorili inde, pridáte do zoznamu pomocou ponuky **Nový** › **Obraz systému** › **Pridať existujúci obraz …**.

> **Poznámka:** Ak sa virtuálny počítač z obrazu nespustí, váš počítač je možno ešte nainštalovaný v starom režime BIOS. Virtuálny počítač potom vytvorte s nastavením **Generácia 1**.
