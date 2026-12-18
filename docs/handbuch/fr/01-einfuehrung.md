# Qu’est-ce qu’Isolarium ? {#what-is-isolarium}

Isolarium est un programme gratuit pour Windows 11 qui vous permet d’utiliser facilement deux fonctions intégrées de Windows :

- **Hyper-V** – permet d’exécuter des *machines virtuelles* complètes (VM en abrégé) sur votre ordinateur, c’est-à-dire un deuxième (troisième, quatrième …) ordinateur dans une fenêtre. Une VM convient pour essayer un autre système d’exploitation, tester des programmes ou disposer d’un environnement de travail isolé qui est conservé.
- **Bac à sable Windows** – un environnement Windows neuf et vide qui disparaît sans laisser de traces à sa fermeture. Idéal pour ouvrir sans risque un fichier ou un programme inconnu.

Les deux fonctions font partie de Windows, mais sans outil supplémentaire, elles ne s’utilisent qu’avec la gestion Hyper-V, assez peu claire, ou avec des commandes PowerShell. Isolarium réunit tout dans **une seule fenêtre** et explique à chaque étape ce qui se passe. Vous n’avez besoin d’**aucune connaissance de PowerShell**.

Ce que fait Isolarium :

- créer, démarrer, arrêter, connecter et supprimer des machines virtuelles,
- créer, appliquer et supprimer des *points de contrôle* (points de restauration) d’une VM,
- créer des profils pour le Bac à sable Windows – avec des dossiers partagés, l’accès à Internet et d’autres paramètres,
- migrer des VM depuis **VirtualBox** ou **VMware** et importer des **exports Hyper-V** existants,
- créer une **image système** du Windows en cours d’exécution, qui pourra ensuite continuer à fonctionner comme VM.

> **Remarque :** Isolarium ne modifie rien à vos VM, disques durs ou paramètres sans votre confirmation explicite. Avant chaque étape qui supprime ou écrase quelque chose, le programme vous le demande.

## À propos de ce manuel {#about-this-manual}

Ce manuel décrit Isolarium dans la version indiquée sur la page de titre. Les images montrent l’interface anglaise dans le thème clair (il n’existe pas encore d’images en français) ; les numéros rouges dans les images aident à associer les éléments aux descriptions du texte. Les noms qui commencent par **TEST-** sont des exemples ; vos propres entrées portent d’autres noms. Dans les images, les informations personnelles sont remplacées par des espaces réservés : « User » pour le nom d’utilisateur et « PC01 » pour le nom de l’ordinateur.

Conventions de ce manuel :

- Les boutons, éléments de menu et champs sont en **gras**, tels qu’ils s’appellent dans Isolarium, par exemple **Nouveau** › **Bac à sable**.
- Le caractère › sépare les étapes d’un menu.
- La `police à chasse fixe` signale les noms de fichiers et de dossiers ainsi que les saisies.
- Les encadrés **Remarque** ou **Conseil** contiennent des compléments importants.

Les termes comme *VHDX*, *point de contrôle* ou *commutateur* sont expliqués dans le [Glossaire](#glossary) à la fin.
