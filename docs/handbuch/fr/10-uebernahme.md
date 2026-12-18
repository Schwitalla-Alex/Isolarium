# Migrer des VM depuis VirtualBox ou VMware {#migrating-vms-from-virtualbox-or-vmware}

Les machines virtuelles de **VirtualBox** ou de **VMware** peuvent continuer à servir dans Hyper-V. Pour cela, Isolarium lit les paramètres de la VM, convertit ses disques durs en fichiers VHDX et crée une VM Hyper-V adaptée. **Les fichiers sources sont uniquement lus, jamais modifiés.**

Sont pris en charge les fichiers `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` et `.ova` (format d’exportation des deux programmes), ainsi que des disques durs isolés aux formats `.vdi`, `.vmdk` et `.vhd`.

Choisissez **Nouveau** › **Machine virtuelle** › **Migrer depuis VirtualBox/VMware …**, puis le fichier de la VM.

![Migration d’une VM VMware : valeurs lues, nouvelle VM et vérifications.](../images/en/12-uebernahme.png){width=13cm}

**Source** – Isolarium affiche ce qu’il a lu dans le fichier : mémoire, processeurs, microprogramme (BIOS ou UEFI), système invité et disques durs.

**Nouvelle VM** – le nom de la nouvelle VM (il détermine aussi les noms des fichiers VHDX), le **Dossier de destination des fichiers VHDX** et la **Génération**. Isolarium propose la génération adaptée au microprogramme de la source.

**Vérifications avant le démarrage** – Isolarium vérifie entre autres si la VM source est encore en cours d’exécution, si elle a des instantanés (seul l’état actuel est migré), s’il y a assez d’espace libre et s’il faudrait supprimer les extensions invité de l’ancien programme.

Avec **Convertir et créer la VM …**, Isolarium convertit les disques durs en fichiers VHDX à extension dynamique. La boîte de dialogue « Nouvelle machine virtuelle » s’ouvre ensuite avec les valeurs reprises. Le réseau y est volontairement désactivé ; choisissez un commutateur si nécessaire.

> **Remarque :** Pour les disques durs `.vdi` et `.vmdk`, Isolarium a besoin de l’outil **qemu-img** du programme libre QEMU. Il ne fait pas partie d’Isolarium ; s’il manque, Isolarium propose de l’installer avec winget.

> **Conseil :** Désinstallez au préalable dans l’ancienne VM les « VirtualBox Guest Additions » ou les « VMware Tools ». Ils sont inutiles dans Hyper-V et peuvent gêner au premier démarrage.
