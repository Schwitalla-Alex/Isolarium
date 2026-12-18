# Preluarea mașinilor virtuale din VirtualBox sau VMware {#migrating-vms-from-virtualbox-or-vmware}

Mașinile virtuale din **VirtualBox** sau **VMware** pot fi folosite în continuare în Hyper-V. Pentru aceasta, Isolarium citește setările mașinii virtuale, convertește hard diskurile sale în fișiere VHDX și creează o mașină virtuală Hyper-V potrivită. **Fișierele sursă sunt doar citite, niciodată modificate.**

Sunt acceptate fișierele `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` și `.ova` (formatul de export al ambelor programe), precum și hard diskuri individuale în formatele `.vdi`, `.vmdk` și `.vhd`.

Alegeți **Nou** › **Mașină virtuală** › **Preluare din VirtualBox/VMware …** și apoi fișierul mașinii virtuale.

![Preluarea unei mașini virtuale VMware: valori citite, mașina virtuală nouă și verificări.](../images/en/12-uebernahme.png){width=13cm}

**Sursă** – Isolarium arată ce a citit din fișier: memoria, procesoarele, firmware-ul (BIOS sau UEFI), sistemul de operare invitat și hard diskurile.

**VM nouă** – numele mașinii virtuale noi (acesta determină și numele fișierelor VHDX), **Folder de destinație pentru fișierele VHDX** și **Generație**. Isolarium propune generația potrivită pentru firmware-ul sursei.

**Verificări înainte de pornire** – Isolarium verifică, printre altele, dacă mașina virtuală sursă mai rulează, dacă are instantanee (se preia doar starea curentă), dacă există suficient spațiu liber și dacă ar trebui eliminate extensiile pentru sistemul invitat ale programului vechi.

Cu **Conversie și creare VM …**, Isolarium convertește hard diskurile în fișiere VHDX cu extindere dinamică. Apoi se deschide caseta de dialog „Mașină virtuală nouă” cu valorile preluate. Rețeaua este intenționat dezactivată; alegeți un comutator, dacă este necesar.

> **Notă:** Pentru hard diskurile `.vdi` și `.vmdk`, Isolarium are nevoie de instrumentul **qemu-img** din programul gratuit QEMU. Acesta nu face parte din Isolarium; dacă lipsește, Isolarium oferă instalarea cu winget.

> **Sfat:** Dezinstalați înainte, în mașina virtuală veche, „VirtualBox Guest Additions”, respectiv „VMware Tools”. În Hyper-V sunt inutile și pot deranja la prima pornire.
