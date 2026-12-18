# Systémové požiadavky {#system-requirements}

| Požiadavka | Vysvetlenie |
|---|---|
| Windows 11 **Pro**, **Enterprise** alebo **Education**, 64-bitový | Windows 11 **Home** neobsahuje Hyper-V ani Windows Sandbox. Isolarium sa tam síce dá nainštalovať, ale bude užitočné až po inovácii. |
| **Hyper-V** zapnuté | pre virtuálne počítače, kontrolné body, prevzatie a import |
| **Windows Sandbox** zapnutý | pre profily sandboxu; najlepšie nová verzia s príkazom `wsb.exe`, ktorú obsahuje aktuálny Windows 11 |
| Práva správcu **alebo** členstvo v skupine **„Správcovia technológie Hyper-V“** | Odporúča sa skupina: Isolarium sa potom spustí bez výzvy Kontroly používateľských kont (pozrite si kapitolu [Prvé spustenie a práva](#first-start-and-permissions)). |
| Pamäť a miesto na disku | Každý virtuálny počítač a každý sandbox potrebuje vlastnú pamäť (pre Windows 11 ako hosťovský systém aspoň 4 GB) a miesto pre svoje virtuálne pevné disky. |

Inštalácia .NET **nie je** potrebná – všetko, čo Isolarium potrebuje, je súčasťou stiahnutého súboru.

## Zapnutie Hyper-V a Windows Sandbox {#turning-on-hyper-v-and-windows-sandbox}

Či sú Hyper-V a Windows Sandbox už zapnuté, vám ukáže inštalátor Isolarium pri kontrole systému (pozrite si kapitolu [Inštalácia](#installation)). Ak niečo chýba, zapnite to takto:

1. Otvorte ponuku Štart a napíšte **Zapnúť alebo vypnúť súčasti systému Windows**.
2. Začiarknite políčko **Hyper-V** (so všetkými podpoložkami) a/alebo **Windows Sandbox**.
3. Kliknite na **OK** a reštartujte počítač, ak vás o to Windows požiada.

> **Poznámka:** Hyper-V potrebuje funkciu virtualizácie procesora, ktorá musí byť zapnutá v systéme BIOS alebo UEFI počítača (pri procesoroch Intel „VT-x“, pri AMD „SVM“ alebo „AMD-V“). Na väčšine novších počítačov je už zapnutá. Ak Windows Hyper-V neponúka, pomôže vám príručka k počítaču alebo vaše oddelenie IT.

Na firemných počítačoch môžu skupinové politiky Hyper-V alebo sandbox zablokovať. Isolarium potom zobrazí upozornenie; zmeniť to môže iba vaše oddelenie IT.
