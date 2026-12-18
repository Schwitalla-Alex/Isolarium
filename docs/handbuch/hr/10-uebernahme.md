# Preuzimanje virtualnih strojeva iz programa VirtualBox ili VMware {#migrating-vms-from-virtualbox-or-vmware}

Virtualni strojevi iz programa **VirtualBox** ili **VMware** mogu se dalje koristiti u sustavu Hyper-V. Isolarium za to čita postavke virtualnog stroja, pretvara njegove tvrde diskove u datoteke VHDX i stvara odgovarajući virtualni stroj u sustavu Hyper-V. **Izvorne datoteke pritom se samo čitaju, nikada ne mijenjaju.**

Podržane su datoteke `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` i `.ova` (format izvoza obaju programa) te pojedinačni tvrdi diskovi u formatu `.vdi`, `.vmdk` i `.vhd`.

Odaberite **Novo** › **Virtualni stroj** › **Preuzmi iz VirtualBox/VMware …**, a zatim datoteku virtualnog stroja.

![Preuzimanje virtualnog stroja iz programa VMware: pročitane vrijednosti, novi virtualni stroj i provjere.](../images/en/12-uebernahme.png){width=13cm}

**Izvor** – Isolarium prikazuje što je pročitao iz datoteke: memoriju, procesore, firmver (BIOS ili UEFI), gostujući operacijski sustav i tvrde diskove.

**Novi VM** – naziv novog virtualnog stroja (određuje i nazive datoteka VHDX), **Odredišna mapa za datoteke VHDX** i **Generacija**. Isolarium predlaže generaciju u skladu s firmverom izvora.

**Provjere prije početka** – Isolarium među ostalim provjerava je li izvorni virtualni stroj još pokrenut, ima li snimke (preuzima se samo trenutačno stanje), ima li dovoljno slobodnog prostora i bi li trebalo ukloniti dodatke za goste staroga programa.

Pomoću gumba **Pretvori i stvori VM …** Isolarium pretvara tvrde diskove u dinamički rastuće datoteke VHDX. Zatim se otvara dijaloški okvir „Novi virtualni stroj“ s preuzetim vrijednostima. Mreža je pritom namjerno isključena; po potrebi odaberite prekidač.

> **Napomena:** Za tvrde diskove `.vdi` i `.vmdk` Isolarium treba alat **qemu-img** iz slobodnog programa QEMU. On nije dio programa Isolarium; ako nedostaje, Isolarium nudi instalaciju pomoću alata winget.

> **Savjet:** U starom virtualnom stroju prethodno deinstalirajte „VirtualBox Guest Additions“ odnosno „VMware Tools“. U sustavu Hyper-V nisu potrebni i mogu smetati pri prvom pokretanju.
