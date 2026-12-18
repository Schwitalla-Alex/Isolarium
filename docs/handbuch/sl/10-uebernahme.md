# Prenos navideznih računalnikov iz VirtualBox ali VMware {#migrating-vms-from-virtualbox-or-vmware}

Navidezne računalnike iz **VirtualBox** ali **VMware** lahko uporabljate naprej v Hyper-V. Isolarium za to prebere nastavitve navideznega računalnika, pretvori njegove trde diske v datoteke VHDX in ustvari ustrezen navidezni računalnik Hyper-V. **Izvorne datoteke se pri tem samo berejo, nikoli ne spremenijo.**

Podprte so datoteke `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` in `.ova` (oblika izvoza obeh programov) ter posamezni trdi diski v oblikah `.vdi`, `.vmdk` in `.vhd`.

Izberite **Novo** › **Navidezni računalnik** › **Prenesi iz VirtualBox/VMware …** in nato datoteko navideznega računalnika.

![Prenos navideznega računalnika VMware: prebrane vrednosti, nov navidezni računalnik in preverjanja.](../images/en/12-uebernahme.png){width=13cm}

**Vir** – Isolarium pokaže, kaj je prebral iz datoteke: pomnilnik, procesorje, vdelano programsko opremo (BIOS ali UEFI), gostujoči sistem in trde diske.

**Nov navidezni računalnik** – ime novega navideznega računalnika (določa tudi imena datotek VHDX), **Ciljna mapa za datoteke VHDX** in **Generacija**. Isolarium predlaga generacijo glede na vdelano programsko opremo vira.

**Preverjanja pred začetkom** – Isolarium med drugim preveri, ali se izvorni navidezni računalnik še izvaja, ali ima posnetke (prenese se samo trenutno stanje), ali je dovolj prostega prostora in ali bi bilo treba odstraniti razširitve za goste starega programa.

Z gumbom **Pretvori in ustvari VM …** Isolarium pretvori trde diske v dinamično rastoče datoteke VHDX. Nato se odpre pogovorno okno „Nov navidezni računalnik“ s prevzetimi vrednostmi. Omrežje je pri tem namerno izklopljeno; po potrebi izberite stikalo.

> **Opomba:** Za trde diske `.vdi` in `.vmdk` Isolarium potrebuje orodje **qemu-img** iz prostega programa QEMU. Ni del programa Isolarium; če manjka, Isolarium ponudi namestitev z winget.

> **Namig:** V starem navideznem računalniku prej odstranite „VirtualBox Guest Additions“ oziroma „VMware Tools“. V Hyper-V niso potrebni in lahko motijo ob prvem zagonu.
