# Odinštalovanie a priečinok s údajmi {#uninstalling-and-the-data-folder}

## Odinštalovanie aplikácie Isolarium {#uninstalling-isolarium}

Ak ste Isolarium nainštalovali pomocou inštalátora, odstránite ho ako každý iný program:

1. Otvorte **Nastavenia** › **Aplikácie** › **Nainštalované aplikácie**.
2. Pri položke **Isolarium** kliknite na tri bodky a vyberte **Odinštalovať**.

![Odinštalovanie sa opýta, či sa majú odstrániť aj údaje aplikácie Isolarium.](../images/en/18-deinstallation.png){width=13cm}

Vaše údaje v priečinku s údajmi sa zachovajú, pokiaľ nezačiarknete políčko **Odstrániť aj údaje Isolarium** a nepotvrdíte to druhýkrát.

Ak je Isolarium nainštalované **pre všetkých používateľov**, Windows si pri odinštalovaní vyžiada práva správcu. Isolarium potom zmizne pre všetky používateľské kontá. Políčko odstráni iba vaše vlastné údaje; údaje ostatných používateľov sa zachovajú. Ak je Isolarium ešte spustené – aj v inom prihlásenom používateľskom konte –, odinštalovanie nič nezmení a oznámi, čím to je.

> **Poznámka:** Ani vtedy odinštalovanie **nikdy** neodstráni virtuálne pevné disky a súbory virtuálnych počítačov (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) a nič nezmení na Hyper-V. Vaše virtuálne počítače, kontrolné body, prepínače a obrazy systému zostanú, aké sú. Zachová sa aj členstvo v skupine „Správcovia technológie Hyper-V“.

Prenosnú verziu (ZIP) odstránite tak, že odstránite jej priečinok – a ak chcete, aj priečinok s údajmi.

## Priečinok s údajmi {#the-data-folder}

Isolarium ukladá všetko, čo nastavíte, do priečinka

`%LOCALAPPDATA%\Isolarium`

Otvoríte ho tak, že tento riadok zadáte do panela s adresou v Prieskumníkovi. Nachádzajú sa v ňom:

| Súbor alebo priečinok | Obsah |
|---|---|
| `Sandbox\Profile` | vaše profily sandboxu ako súbory `.wsb` |
| `einstellungen.json` | vybratý jazyk |
| `systemabbilder.json` | zoznam obrazov systému v prehľade (samotné obrazy sú tam, kde ste ich vytvorili) |
| `systemabbild.json`, `uebernahme.json` | naposledy použité nastavenia dialógových okien |
| `Logs` | denníky na hľadanie chýb |

Dočasné súbory sú v `%TEMP%\Isolarium`. Súbory programu z inštalácie sú oddelene v `%LOCALAPPDATA%\Programs\Isolarium` (iba pre mňa), resp. v `C:\Program Files\Isolarium` (pre všetkých používateľov). Každé používateľské konto má vlastný priečinok s údajmi.

> **Tip:** Ak chcete Isolarium vrátiť do počiatočného stavu, odstráňte priečinok s údajmi. Ak si chcete ponechať profily, najprv si zálohujte priečinok `Sandbox\Profile`.
