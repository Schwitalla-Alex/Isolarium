# Bac à sable Windows {#windows-sandbox}

Le Bac à sable Windows est un Windows neuf et vide dans une fenêtre. Tout ce que vous y faites disparaît à l’arrêt – programmes, fichiers, paramètres. Il convient donc pour ouvrir un fichier de source inconnue ou essayer un programme sans modifier votre propre Windows.

Dans Isolarium, vous créez pour cela des **profils de bac à sable**. Un profil définit quels dossiers de votre ordinateur le bac à sable peut voir, s’il peut accéder à Internet et combien de mémoire il reçoit. Les profils sont enregistrés sous forme de fichier `.wsb` et peuvent aussi être lancés par un double-clic dans l’Explorateur de fichiers.

![Un profil de bac à sable sélectionné dans la vue d’ensemble, avec ses détails.](../images/en/06-sandbox-details.png)

1. **Démarrer** (Start) – vérifie le profil et démarre le bac à sable.
2. **Modifier** (Edit) – ouvre le profil pour le modifier (un double-clic sur le profil fait de même).

Les détails à droite montrent les dossiers partagés, l’accès à Internet, la mémoire, les périphériques activés, une éventuelle commande d’ouverture de session et l’emplacement du fichier de profil.

## Créer et modifier un profil {#creating-and-editing-a-profile}

Choisissez **Nouveau** › **Bac à sable** › **Nouveau profil …** ou sélectionnez un profil existant et cliquez sur **Modifier**.

![Un profil de bac à sable avec deux dossiers partagés.](../images/en/07-sandbox-profil.png){width=13cm}

**Nom du profil** – le profil apparaît sous ce nom dans la vue d’ensemble.

**Dossiers partagés** – des dossiers de votre ordinateur qui apparaissent sur le Bureau du bac à sable :

1. **Ajouter un dossier …** (Add folder …) partage un dossier.
2. **Ajouter un lecteur …** (Add drive …) partage un lecteur entier, y compris un lecteur USB ou un lecteur réseau. Les lecteurs réseau sont intégrés par leur chemin de serveur.
3. **Accès en écriture** (Write access) – les nouveaux dossiers partagés sont toujours en **lecture seule** : les programmes du bac à sable peuvent ouvrir les fichiers, mais pas les modifier ni les supprimer. Ne cochez la case que là où le bac à sable doit vraiment écrire, par exemple pour un dossier de dépôt. Isolarium signale chaque dossier partagé avec accès en écriture.

L’icône de corbeille retire un dossier partagé. Les fichiers sur votre ordinateur restent inchangés.

**Paramètres** – **Accès à Internet** (le bac à sable peut accéder à Internet et au réseau ; ce n’est pas nécessaire pour les dossiers partagés) et **Mémoire (Mo)**.

**Avancé** – déplie d’autres paramètres :

![Les paramètres avancés d’un profil de bac à sable.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Paramètre | Signification | Par défaut |
|---|---|---|
| **Presse-papiers** | copier et coller entre votre ordinateur et le bac à sable | activé |
| **Imprimante** | les imprimantes de votre ordinateur dans le bac à sable | désactivé |
| **Microphone**, **Caméra** | les programmes du bac à sable peuvent les utiliser | désactivé |
| **Carte graphique (vGPU)** | plus rapide, mais moins isolé | désactivé |
| **Commande d’ouverture de session** | un programme qui s’exécute automatiquement après le démarrage. Le fichier doit se trouver dans un dossier partagé et être indiqué avec son chemin *dans le bac à sable*. Si le champ reste vide, le premier dossier partagé s’ouvre dans l’Explorateur de fichiers. | vide |

En bas de la boîte de dialogue figure le **Résultat de la vérification** (numéro 2 dans l’image : **Vérifier à nouveau** (Check again)). **Enregistrer** enregistre le profil, **Enregistrer et démarrer** démarre aussitôt le bac à sable.

## La vérification avant le démarrage {#the-check-before-starting}

Isolarium vérifie un profil à chaque modification, lors du branchement ou du retrait d’un lecteur et toutes les dix secondes – sans que la fenêtre se fige.

- Une **Erreur** bloque le démarrage, par exemple un dossier partagé qui n’existe plus, un lecteur réseau déconnecté, un serveur inaccessible, plus de mémoire que l’ordinateur n’en possède ou un paramètre bloqué par une stratégie de groupe. Chaque message indique comment corriger l’erreur.
- Un **Avertissement** permet le démarrage après confirmation, par exemple en cas d’accès en écriture à un dossier partagé, à un lecteur réseau ou à un lecteur USB.

## Pendant l’exécution du bac à sable {#while-the-sandbox-is-running}

Un **seul** bac à sable peut s’exécuter à la fois. La barre d’état d’Isolarium affiche le bac à sable en cours d’exécution et propose **Arrêter** et **Ouvrir la fenêtre**.

> **Remarque :** Fermer la fenêtre du bac à sable n’arrête pas le bac à sable – il continue de s’exécuter en arrière-plan et occupe de la mémoire. Pour l’arrêter, choisissez **Arrêter** dans la barre d’état ou **Éteindre** dans la barre d’actions. Tous les programmes et toutes les modifications du bac à sable sont alors perdus ; les dossiers partagés sur votre ordinateur sont conservés.

## Ajouter un profil existant {#adding-an-existing-profile}

Si vous avez déjà un fichier `.wsb` (par exemple de votre équipe), ajoutez-le avec **Nouveau** › **Bac à sable** › **Ajouter un profil existant (.wsb) …**.

![Un fichier .wsb existant est vérifié avant d’être ajouté.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium vérifie d’abord le fichier : format, entrées inconnues, dossiers partagés et commande d’ouverture de session. Soyez particulièrement attentif aux dossiers partagés avec accès en écriture et à une commande d’ouverture de session – les deux doivent provenir d’une source fiable. **Ajouter** copie le fichier tel quel dans le dossier des profils d’Isolarium ; l’original reste inchangé.

> **Conseil :** Sans la nouvelle version du Bac à sable Windows (commande `wsb.exe`), Isolarium démarre les profils au moyen d’un fichier `.wsb`. Le bac à sable ne peut alors être arrêté que depuis sa propre fenêtre. Un Windows 11 récent inclut la nouvelle version.
