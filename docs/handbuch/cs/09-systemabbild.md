# Bitová kopie systému {#system-image}

Bitová kopie systému je kopie vašeho běžícího systému Windows ve formě virtuálního pevného disku (VHDX). Z ní můžete později vytvořit virtuální počítač – například abyste mohli starý počítač se všemi jeho programy dál používat i poté, co byl vyřazen.

Isolarium k tomu používá bezplatný program **Disk2vhd** od Microsoftu (Sysinternals). Není součástí Isolarium; pokud chybí, Isolarium nabídne jeho instalaci.

> **Důležité – přečtěte si před vytvořením první bitové kopie:**
>
> - Bitová kopie obsahuje **všechna data** tohoto počítače – dokumenty, uložená hesla, certifikáty – a to **nešifrovaně**. Soubor VHDX proto náležitě chraňte a nepředávejte ho dál.
> - Na pracovním počítači je třeba takovou kopii případně odsouhlasit v rámci firmy (například s oddělením IT).
> - Virtuální počítač z bitové kopie má stejný název počítače a stejné členství v doméně jako váš počítač. Proto **nesmí do stejné sítě** – Isolarium ho vytvoří bez sítě.
> - Před prvním spuštěním virtuálního počítače neotevírejte soubor VHDX ve svém počítači poklikáním. Tím se připojí jako jednotka a může se změnit konfigurace spouštění.

## Vytvoření bitové kopie {#creating-an-image}

Zvolte **Nový** › **Bitová kopie systému** › **Vytvořit od začátku …**.

![Dialogové okno „Vytvořit bitovou kopii systému“ s kontrolami před spuštěním.](../images/en/10-systemabbild.png){width=13cm}

1. **Cílová složka** (Target folder) – tlačítkem **Procházet …** (Browse …) vyberte složku s dostatkem volného místa, nejlépe na jiné jednotce nebo na externím pevném disku. **Název souboru** (File name) je předvyplněn názvem počítače a datem.
2. **Kontroly před spuštěním** (Checks before starting) – Isolarium zkontroluje, zda je Disk2vhd k dispozici a má pravý podpis, které svazky patří do bitové kopie, zda je aktivní BitLocker, zda je cílová složka vhodná (systém souborů, volné místo) a jaká práva jsou potřeba. Tlačítkem **Zkontrolovat znovu** (Check again) kontrolu zopakujete, například po instalaci Disk2vhd.

Pokud Disk2vhd chybí, máte tři možnosti: **Nainstalovat Disk2vhd (winget)** nainstaluje balík „Sysinternals Suite“ od Microsoftu; **Otevřít stránku pro stažení** vás zavede na stránku Microsoftu; pomocí tlačítka **Zvolit cestu k Disk2vhd …** zadáte již existující soubor.

V části **Výběr v Disk2vhd** Isolarium ukáže, které svazky máte v Disk2vhd zaškrtnout a které ne. Potom klikněte na **Spustit** a potvrďte bezpečnostní upozornění. Po výzvě nástroje Řízení uživatelských účtů se otevře Disk2vhd:

1. Zaškrtněte **Use Vhdx** a **Use Volume Shadow Copy**.
2. Do pole **VHD File name** zadejte cestu, kterou zobrazuje Isolarium (tlačítko **Kopírovat cestu**).
3. Zaškrtněte jen svazky, které uvádí Isolarium, a klikněte na **Create**.

Isolarium mezitím zobrazuje odhadovaný průběh; přesný stav ukazuje Disk2vhd ve vlastním okně. Podle množství dat to trvá od několika minut až po hodiny. Bitová kopie je úplná, když Disk2vhd nakonec ohlásí „Completed“.

## Vytvoření virtuálního počítače z bitové kopie {#creating-a-vm-from-the-image}

Hotové bitové kopie se zobrazí v přehledu s typem **Bitová kopie**. Vyberte jednu z nich a klikněte na **Vytvořit VM z bitové kopie** (nebo v dialogovém okně na **Vytvořit VM z této bitové kopie**). Otevře se dialogové okno „Nový virtuální počítač“ s vhodnými výchozími hodnotami: generace 2, soubor VHDX jako pevný disk, zabezpečené spouštění, TPM a **bez sítě**.

Bitovou kopii, kterou jste vytvořili jinde, přidáte do seznamu pomocí nabídky **Nový** › **Bitová kopie systému** › **Přidat existující bitovou kopii …**.

> **Poznámka:** Pokud se virtuální počítač z bitové kopie nespustí, je váš počítač možná ještě nainstalován ve starém režimu BIOS. Vytvořte pak virtuální počítač s volbou **Generace 1**.
