# Questions fréquentes {#frequently-asked-questions}

**Isolarium est-il payant ?**
Non. Isolarium est un logiciel libre sous Apache License 2.0 et reste gratuit – sans publicité et sans abonnement.

**Isolarium fonctionne-t-il sous Windows 11 Famille ?**
Non. Windows 11 Famille ne contient ni Hyper-V ni le Bac à sable Windows. Isolarium peut certes être installé, mais ne peut rien y gérer.

**Ai-je besoin de droits d’administrateur ?**
Pas pour l’installation « Pour moi uniquement » ; l’installation « Pour tous les utilisateurs » les demande une fois. Pour travailler avec des VM, vous avez besoin soit de droits d’administrateur, soit de l’appartenance au groupe « Administrateurs Hyper-V » (recommandé). Le bac à sable fonctionne sans l’un ni l’autre.

**Isolarium modifie-t-il mes VM existantes ?**
Seulement si vous le demandez explicitement, par exemple avec **Démarrer**, **Appliquer le point de contrôle** ou **Supprimer**. Avant chaque étape qui supprime ou écrase quelque chose, Isolarium vous le demande.

**Puis-je continuer à utiliser le Gestionnaire Hyper-V ?**
Oui. Isolarium travaille avec les mêmes VM que le Gestionnaire Hyper-V. Les modifications faites dans l’un des deux programmes sont visibles dans l’autre après la prochaine actualisation.

**Quelle est la différence entre une VM et le bac à sable ?**
Une VM est un ordinateur permanent : ce que vous y installez est conservé. Elle peut avoir n’importe quel système d’exploitation. Le bac à sable est toujours un Windows neuf qui disparaît sans laisser de traces à l’arrêt – idéal pour des actions ponctuelles et risquées.

**Mes fichiers du bac à sable sont-ils conservés ?**
Seulement si vous les enregistrez dans un dossier partagé **avec accès en écriture**. Tout le reste disparaît à l’arrêt du bac à sable.

**Puis-je démarrer deux bacs à sable en même temps ?**
Non, Windows n’autorise qu’un seul bac à sable à la fois.

**Où Isolarium enregistre-t-il mes paramètres ?**
Dans le dossier `%LOCALAPPDATA%\Isolarium`. Voir le chapitre [Désinstallation et dossier de données](#uninstalling-and-the-data-folder).

**Puis-je emporter Isolarium sur une clé USB ?**
La version portable (ZIP) fonctionne sans installation. Les paramètres se trouvent toutefois toujours dans le profil d’utilisateur de l’ordinateur concerné.

**Isolarium envoie-t-il des données sur Internet ?**
Non. Isolarium ne contient aucune télémétrie. Il n’accède à Internet que si vous le déclenchez vous-même – par exemple avec **Signaler une erreur de traduction** (ouvre le navigateur) ou l’installation de Disk2vhd ou de qemu-img avec winget.

**Isolarium existe-t-il aussi en français ?**
Oui – Isolarium existe en 25 langues, dont le français (traduit automatiquement) et l’anglais (vérifié manuellement). Vous pouvez changer de langue en bas à droite de la barre d’état (voir le chapitre [Langues](#languages)).
