# Premier démarrage et droits {#first-start-and-permissions}

Démarrez Isolarium depuis le menu Démarrer ou avec le raccourci sur le Bureau.

Dans Windows, seuls deux groupes d’utilisateurs peuvent piloter Hyper-V :

- les **administrateurs** – Isolarium doit alors s’exécuter « en tant qu’administrateur », et le contrôle de compte d’utilisateur demande votre accord à chaque démarrage, ou
- les membres du groupe **« Administrateurs Hyper-V »** – Isolarium démarre alors tout à fait normalement, sans demande de confirmation.

Le groupe est la méthode recommandée. Le plus simple est d’ajouter votre compte dans le programme d’installation (case à cocher dans la vérification du système, voir le chapitre [Installation](#installation)), puis de vous déconnecter une fois de Windows et de vous reconnecter.

## Message « Aucune autorisation pour Hyper-V » {#the-no-permission-for-hyper-v-message}

S’il manque les droits au démarrage, Isolarium affiche ce message :

![Sans droits pour Hyper-V, Isolarium explique au démarrage ce qu’il faut faire.](../images/en/17-rechte-fenster.png){width=12cm}

Vous avez trois possibilités :

- **Redémarrer en tant qu’administrateur** – Isolarium redémarre avec des droits d’administrateur ; Windows demande votre accord.
- **Continuer quand même** – Isolarium s’ouvre sans accès à Hyper-V. Vous pouvez quand même utiliser les profils de bac à sable et les images système ; les VM ne sont pas affichées.
- **Quitter** – Isolarium se ferme.

> **Recommandation :** Si Isolarium est installé uniquement pour votre compte d’utilisateur (programme d’installation « Pour moi uniquement » ou ZIP dans un dossier à part), le message recommande le groupe plutôt que les droits d’administrateur. La raison : d’autres programmes sans droits d’administrateur pourraient aussi modifier le dossier du programme – lancée avec des droits d’administrateur, une telle modification s’exécuterait avec tous les droits. Dans ce cas, relancez le programme d’installation et cochez-y la case pour le groupe. Ou installez Isolarium avec le programme d’installation **Pour tous les utilisateurs** : seuls les administrateurs peuvent alors modifier les fichiers du programme (voir le chapitre [Installation](#installation)).

> **Conseil :** Si votre compte vient d’être ajouté au groupe et que le message s’affiche quand même, déconnectez-vous une fois de Windows et reconnectez-vous. Ce n’est qu’alors que l’appartenance prend effet.

Sur les ordinateurs d’entreprise, c’est en général le service informatique qui décide qui devient membre du groupe.
