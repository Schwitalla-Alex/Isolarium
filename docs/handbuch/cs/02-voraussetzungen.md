# Systémové požadavky {#system-requirements}

| Požadavek | Vysvětlení |
|---|---|
| Windows 11 **Pro**, **Enterprise** nebo **Education**, 64bitový | Windows 11 **Home** neobsahuje Hyper-V ani Windows Sandbox. Isolarium tam sice lze nainstalovat, ale k užitku bude až po upgradu. |
| **Hyper-V** zapnuto | pro virtuální počítače, kontrolní body, převzetí a import |
| **Windows Sandbox** zapnuto | pro profily sandboxu; nejlépe nová verze s příkazem `wsb.exe`, kterou obsahuje aktuální Windows 11 |
| Práva správce **nebo** členství ve skupině **„Správci technologie Hyper-V“** | Doporučuje se skupina: Isolarium se pak spustí bez výzvy nástroje Řízení uživatelských účtů (viz kapitola [První spuštění a oprávnění](#first-start-and-permissions)). |
| Paměť a místo na disku | Každý virtuální počítač a každý sandbox potřebuje vlastní paměť (pro Windows 11 jako hostovaný operační systém nejméně 4 GB) a místo pro své virtuální pevné disky. |

Instalace platformy .NET **není** potřeba – vše, co Isolarium potřebuje, je součástí staženého souboru.

## Zapnutí Hyper-V a Windows Sandbox {#turning-on-hyper-v-and-windows-sandbox}

Zda jsou Hyper-V a Windows Sandbox už zapnuté, vám ukáže instalační program Isolarium v kontrole systému (viz kapitola [Instalace](#installation)). Pokud něco chybí, zapněte to takto:

1. Otevřete nabídku Start a napište **Zapnout nebo vypnout funkce systému Windows**.
2. Zaškrtněte **Hyper-V** (se všemi podřízenými položkami) a/nebo **Windows Sandbox**.
3. Klikněte na **OK** a restartujte počítač, pokud vás k tomu Windows vyzve.

> **Poznámka:** Hyper-V potřebuje virtualizační funkci procesoru, která musí být zapnutá v systému BIOS nebo UEFI počítače (u Intelu „VT-x“, u AMD „SVM“ nebo „AMD-V“). U většiny novějších počítačů už je aktivní. Pokud Windows funkci Hyper-V nenabízí, pomůže příručka k vašemu počítači nebo vaše IT oddělení.

Na firemních počítačích mohou Hyper-V nebo sandbox zablokovat zásady skupiny. Isolarium pak zobrazí upozornění; změnit to může jen vaše IT oddělení.
