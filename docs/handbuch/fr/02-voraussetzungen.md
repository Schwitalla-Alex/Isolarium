# Configuration requise {#system-requirements}

| Condition | Explication |
|---|---|
| Windows 11 **Professionnel**, **Entreprise** ou **Éducation**, 64 bits | Windows 11 **Famille** ne contient ni Hyper-V ni le Bac à sable Windows. Isolarium peut certes y être installé, mais ne sert à rien avant une mise à niveau. |
| **Hyper-V** activé | pour les machines virtuelles, les points de contrôle, la migration et l’importation |
| **Bac à sable Windows** activé | pour les profils de bac à sable ; de préférence la nouvelle version avec la commande `wsb.exe`, incluse dans un Windows 11 récent |
| Droits d’administrateur **ou** appartenance au groupe **« Administrateurs Hyper-V »** | Le groupe est recommandé : Isolarium démarre alors sans invite du contrôle de compte d’utilisateur (voir le chapitre [Premier démarrage et droits](#first-start-and-permissions)). |
| Mémoire et espace disque | Chaque VM et chaque bac à sable a besoin de sa propre mémoire (au moins 4 GB pour Windows 11 comme système invité) et de place pour ses disques durs virtuels. |

Il n’est **pas** nécessaire d’installer .NET – tout ce dont Isolarium a besoin est inclus dans le téléchargement.

## Activer Hyper-V et le Bac à sable Windows {#turning-on-hyper-v-and-windows-sandbox}

Le programme d’installation d’Isolarium vous indique dans la vérification du système si Hyper-V et le Bac à sable Windows sont déjà activés (voir le chapitre [Installation](#installation)). S’il manque quelque chose, activez-le ainsi :

1. Ouvrez le menu Démarrer et tapez **Activer ou désactiver des fonctionnalités Windows**.
2. Cochez **Hyper-V** (avec tous les sous-éléments) et/ou **Bac à sable Windows**.
3. Cliquez sur **OK** et redémarrez l’ordinateur si Windows vous le demande.

> **Remarque :** Hyper-V a besoin d’une fonction de virtualisation du processeur, qui doit être activée dans le BIOS ou l’UEFI de l’ordinateur (« VT-x » chez Intel, « SVM » ou « AMD-V » chez AMD). Sur la plupart des ordinateurs récents, elle est déjà active. Si Windows ne propose pas Hyper-V, consultez le manuel de votre ordinateur ou votre service informatique.

Sur les ordinateurs d’entreprise, des stratégies de groupe peuvent bloquer Hyper-V ou le bac à sable. Isolarium affiche alors une remarque ; seul votre service informatique peut modifier ce réglage.
