# Machines virtuelles {#virtual-machines}

Une machine virtuelle (VM) est un ordinateur complet qui s’exécute comme un programme sur votre ordinateur. Elle a sa propre mémoire, ses propres processeurs et son propre disque dur – un *fichier VHDX* sur votre vrai disque dur. Ce qui se passe dans la VM reste dans la VM.

## Créer une VM {#creating-a-new-vm}

Choisissez **Nouveau** › **Machine virtuelle** › **Créer …**. La boîte de dialogue **Nouvelle machine virtuelle** s’ouvre.

![La boîte de dialogue « Nouvelle machine virtuelle » après un clic sur « Valeurs Windows 11 ».](../images/en/04-neue-vm.png){width=13cm}

1. **Nom** (Name) – un nom pour la VM, par exemple « Windows 11 Test ». Il apparaît dans la vue d’ensemble et dans le Gestionnaire Hyper-V.
2. **Valeurs Windows 11** (Windows 11 defaults) – définit d’un clic toutes les valeurs dont Windows 11 a besoin comme système invité : génération 2, 4 Go de mémoire, 2 processeurs, disque dur de 64 Go, démarrage sécurisé et TPM virtuel. Le réseau reste volontairement désactivé, afin que la VM n’accède pas au réseau par inadvertance.
3. **Créer la VM** (Create VM) – crée la VM. Le bouton n’est actif que lorsque toutes les indications sont correctes.

Les autres sections de la boîte de dialogue :

| Section | Signification |
|---|---|
| **Emplacement** | L’endroit où Hyper-V enregistre les fichiers de la VM. **Par défaut** reprend le dossier des paramètres Hyper-V. Isolarium vérifie immédiatement si votre compte a le droit d’y écrire. |
| **Génération** | **Génération 2 (UEFI, recommandée)** pour tous les systèmes actuels ; **Génération 1** uniquement pour de très anciens systèmes d’exploitation. La génération ne peut plus être modifiée par la suite. |
| **Mémoire et processeur** | Mémoire de démarrage en Mo et nombre de processeurs. Avec **Utiliser la mémoire dynamique**, la VM rend la mémoire inutilisée à l’ordinateur. |
| **Disque dur** | créer un nouveau VHDX (il ne grandit qu’avec son contenu), utiliser un disque existant ou aucun pour l’instant |
| **Points de contrôle** | **Points de contrôle automatiques** crée un point de restauration à chaque démarrage (par défaut : désactivé). |
| **Réseau et installation** | le *commutateur* virtuel pour le réseau et le **Support d’installation**, le plus souvent un fichier ISO de Windows ou de Linux |
| **Sécurité** | **Démarrage sécurisé** avec le modèle « Microsoft Windows » ou – pour de nombreux systèmes Linux – « Autorité de certification UEFI Microsoft », ainsi que le **TPM virtuel** (obligatoire pour Windows 11) |

Isolarium signale immédiatement les saisies erronées et explique ce qu’il faut modifier.

> **Conseil :** Pour que la VM ait accès au réseau, choisissez le « Default Switch » sous **Réseau**. La VM accède ainsi à Internet via votre ordinateur, sans être visible sur le réseau de l’entreprise.

## Démarrer une VM, s’y connecter et l’arrêter {#starting-connecting-to-and-stopping-a-vm}

Sélectionnez la VM dans la liste. La barre d’actions propose alors :

| Bouton | Effet |
|---|---|
| **Démarrer** | met la VM sous tension |
| **Arrêter** | arrête correctement le système d’exploitation de la VM (comme « Démarrer » › « Arrêter ») |
| **Éteindre** | éteint immédiatement la VM – comme si vous débranchiez la prise. Les données non enregistrées dans la VM sont perdues ; c’est pourquoi Isolarium vous demande confirmation. |
| **Suspendre** / **Reprendre** | fige la VM ou la laisse continuer |
| **Se connecter** | ouvre la fenêtre de la VM (écran, clavier, souris) |
| **Supprimer** | supprime la VM (voir ci-dessous) |

Un double-clic sur une VM ouvre également sa fenêtre.

## Points de contrôle {#checkpoints}

Un *point de contrôle* enregistre l’état d’une VM – comme un point de restauration. Créez-en un avant une mise à jour ou une expérience ; si quelque chose tourne mal, revenez-y.

Les points de contrôle de la VM sélectionnée apparaissent à droite sous **Points de contrôle**, sous forme d’arborescence (voir l’image de la vue d’ensemble). La mention « L’état actuel de la VM est basé sur celui-ci » indique à partir de quel point de contrôle la VM continue de fonctionner.

- **Créer** – crée un nouveau point de contrôle ; Isolarium vous demande un nom.
- **Appliquer** – rétablit la VM au point de contrôle sélectionné. Toutes les modifications depuis le dernier point de contrôle sont alors perdues. Créez d’abord un nouveau point de contrôle si vous voulez conserver l’état actuel.
- **Supprimer** – supprime le point de contrôle sélectionné. L’état actuel de la VM est conservé, mais vous ne pouvez plus revenir à ce point de contrôle.

> **Remarque :** Les points de contrôle ne remplacent pas une sauvegarde. Ils se trouvent à côté du disque dur de la VM et sont perdus avec lui.

## Supprimer une VM {#deleting-a-vm}

Sélectionnez la VM et cliquez sur **Supprimer** dans la barre d’actions.

![Avant la suppression, Isolarium demande confirmation ; sans la case cochée, les disques durs sont conservés.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium supprime la VM et ses points de contrôle d’Hyper-V. Les **disques durs virtuels sont conservés**, sauf si vous cochez explicitement la case **Supprimer aussi définitivement les disques durs virtuels**. La boîte de dialogue indique alors précisément quels fichiers seront supprimés – définitivement, pas dans la Corbeille. Si la VM est encore en cours d’exécution, elle est éteinte avant la suppression.

## Importer un export Hyper-V {#importing-a-hyper-v-export}

Une VM sauvegardée avec **Exporter** dans le Gestionnaire Hyper-V (par exemple sur un autre ordinateur) se récupère avec **Nouveau** › **Machine virtuelle** › **Importer un export Hyper-V …**. Choisissez d’abord le dossier de l’export.

![Importation d’un export Hyper-V avec copie, nouveau nom et choix du réseau.](../images/en/11-hyperv-import.png){width=13cm}

- **Copier avec un nouvel ID (recommandé)** – les fichiers sont copiés dans les dossiers par défaut d’Hyper-V. L’export reste inchangé et peut être importé une nouvelle fois.
- **Inscrire sur place** – rien n’est copié ; la VM s’exécute directement depuis le dossier de l’export. C’est rapide et économise de la place, mais le dossier ne doit ensuite être ni déplacé ni supprimé.

Si le nom existe déjà, Isolarium en propose un libre. S’il manque un commutateur auquel la VM était connectée dans l’export, choisissez sous **Carte réseau** un commutateur existant ou « Aucun réseau ». Avant l’importation, Hyper-V vérifie si la VM peut s’exécuter sur cet ordinateur (**Vérification (Compare-VM)**). **Importer** lance l’opération ; selon la taille, elle dure quelques minutes.
