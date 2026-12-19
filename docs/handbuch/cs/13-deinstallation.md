# Odinstalace a složka dat {#uninstalling-and-the-data-folder}

## Odinstalace Isolarium {#uninstalling-isolarium}

Pokud jste Isolarium nainstalovali instalačním programem, odeberete ho jako každý jiný program:

1. Otevřete **Nastavení** › **Aplikace** › **Nainstalované aplikace**.
2. U položky **Isolarium** klikněte na tři tečky a zvolte **Odinstalovat**.

![Odinstalace se zeptá, zda se mají odstranit i data Isolarium.](../images/en/18-deinstallation.png){width=13cm}

Vaše data ve složce dat zůstanou zachována, pokud nezaškrtnete **Odstranit také data Isolarium** a nepotvrdíte to podruhé.

Pokud je Isolarium nainstalováno **pro všechny uživatele**, vyžádá si Windows při odinstalaci práva správce. Isolarium pak zmizí pro všechny uživatelské účty. Zaškrtávací políčko odstraní jen vaše vlastní data; data ostatních uživatelů zůstanou zachována. Pokud Isolarium ještě běží – i v jiném přihlášeném uživatelském účtu –, odinstalace nic nezmění a sdělí, čím to je.

> **Poznámka:** Ani pak odinstalace **nikdy** neodstraní virtuální pevné disky a soubory virtuálních počítačů (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) a nic nezmění na Hyper-V. Vaše virtuální počítače, kontrolní body, přepínače a bitové kopie systému zůstanou tak, jak jsou. Zachováno zůstane i členství ve skupině „Správci technologie Hyper-V“.

Přenosnou verzi (ZIP) odeberete tak, že odstraníte její složku – a pokud chcete, i složku dat.

## Složka dat {#the-data-folder}

Isolarium ukládá vše, co nastavíte, do složky

`%LOCALAPPDATA%\Isolarium`

Otevřete ji tak, že tento řádek zadáte do adresního řádku Průzkumníka souborů. Obsahuje:

| Soubor nebo složka | Obsah |
|---|---|
| `Sandbox\Profile` | vaše profily sandboxu jako soubory `.wsb` |
| `einstellungen.json` | zvolený jazyk |
| `systemabbilder.json` | seznam bitových kopií systému v přehledu (samotné bitové kopie leží tam, kde jste je vytvořili) |
| `systemabbild.json`, `uebernahme.json` | naposledy použitá nastavení dialogových oken |
| `Logs` | protokoly pro hledání chyb |

Dočasné soubory jsou ve složce `%TEMP%\Isolarium`. Soubory programu z instalace jsou odděleně ve složce `%LOCALAPPDATA%\Programs\Isolarium` (jen pro mě), resp. `C:\Program Files\Isolarium` (pro všechny uživatele). Každý uživatelský účet má vlastní složku dat.

> **Tip:** Pokud chcete Isolarium vrátit do výchozího stavu, odstraňte složku dat. Pokud si chcete ponechat své profily, zálohujte předtím složku `Sandbox\Profile`.
