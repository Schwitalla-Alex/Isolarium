# Image système {#system-image}

Une image système est une copie de votre Windows en cours d’exécution sous forme de disque dur virtuel (VHDX). Vous pouvez ensuite en faire une VM – par exemple pour continuer à utiliser un ancien ordinateur avec tous ses programmes après sa mise au rebut.

Isolarium utilise pour cela le programme gratuit **Disk2vhd** de Microsoft (Sysinternals). Il ne fait pas partie d’Isolarium ; s’il manque, Isolarium propose de l’installer.

> **Important – à lire avant la première image :**
>
> - L’image contient **toutes les données** de cet ordinateur – documents, mots de passe enregistrés, certificats – et ce **sans chiffrement**. Protégez le fichier VHDX en conséquence et ne le transmettez pas.
> - Sur un ordinateur professionnel, une telle copie doit le cas échéant être convenue au sein de l’entreprise (par exemple avec le service informatique).
> - Une VM créée à partir de l’image a le même nom d’ordinateur et la même appartenance au domaine que votre ordinateur. Elle ne doit donc **pas être connectée au même réseau** – Isolarium la crée sans réseau.
> - N’ouvrez pas le VHDX par un double-clic sur votre ordinateur avant le premier démarrage de la VM. Cela le monte comme lecteur et peut modifier la configuration de démarrage.

## Créer une image {#creating-an-image}

Choisissez **Nouveau** › **Image système** › **Créer …**.

![La boîte de dialogue « Créer une image système » avec les vérifications avant le démarrage.](../images/en/10-systemabbild.png){width=13cm}

1. **Dossier cible** (Target folder) – avec **Parcourir …** (Browse …), choisissez un dossier disposant de suffisamment d’espace libre, de préférence sur un autre lecteur ou un disque dur externe. **Nom de fichier** (File name) est prérempli avec le nom de l’ordinateur et la date.
2. **Vérifications avant le démarrage** (Checks before starting) – Isolarium vérifie si Disk2vhd est présent et authentiquement signé, quels volumes font partie de l’image, si BitLocker est actif, si le dossier cible convient (système de fichiers, espace libre) et quels droits sont nécessaires. **Vérifier à nouveau** (Check again) répète la vérification, par exemple après l’installation de Disk2vhd.

S’il manque Disk2vhd, vous avez trois possibilités : **Installer Disk2vhd (winget)** installe la « Sysinternals Suite » de Microsoft ; **Ouvrir la page de téléchargement** mène à la page de Microsoft ; avec **Choisir le chemin de Disk2vhd …**, vous indiquez un fichier déjà présent.

Sous **À sélectionner dans Disk2vhd**, Isolarium indique quels volumes cocher dans Disk2vhd et lesquels ne pas cocher. Cliquez ensuite sur **Démarrer** et confirmez l’avertissement de sécurité. Après l’invite du contrôle de compte d’utilisateur, Disk2vhd s’ouvre :

1. Cochez **Use Vhdx** et **Use Volume Shadow Copy**.
2. Saisissez comme **VHD File name** le chemin qu’Isolarium affiche (bouton **Copier le chemin**).
3. Cochez uniquement les volumes qu’Isolarium indique et cliquez sur **Create**.

Pendant ce temps, Isolarium affiche une progression estimée ; Disk2vhd montre l’état exact dans sa propre fenêtre. Selon la quantité de données, cela dure de quelques minutes à plusieurs heures. L’image est complète lorsque Disk2vhd affiche finalement « Completed ».

## Créer une VM à partir de l’image {#creating-a-vm-from-the-image}

Les images terminées apparaissent dans la vue d’ensemble avec le type **Image**. Sélectionnez-en une et cliquez sur **Créer une VM depuis l’image** (ou, dans la boîte de dialogue, sur **Créer une VM depuis cette image**). La boîte de dialogue « Nouvelle machine virtuelle » s’ouvre avec des valeurs adaptées : génération 2, le VHDX comme disque dur, démarrage sécurisé, TPM et **aucun réseau**.

Une image que vous avez créée ailleurs s’ajoute à la liste avec **Nouveau** › **Image système** › **Ajouter une image existante …**.

> **Remarque :** Si la VM créée à partir d’une image ne démarre pas, votre ordinateur est peut-être encore installé dans l’ancien mode BIOS. Créez alors la VM avec **Génération 1**.
