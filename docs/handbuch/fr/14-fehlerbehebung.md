# Résolution des problèmes {#troubleshooting}

## Lire les messages d’erreur {#reading-error-messages}

Si quelque chose ne fonctionne pas, Isolarium affiche un message qui explique la cause en termes compréhensibles et indique ce que vous pouvez faire. Avec **Afficher les détails**, vous voyez en plus le texte technique et les entrées correspondantes du journal des événements Hyper-V. **Copier** place le tout dans le presse-papiers – pratique si vous cherchez de l’aide ou signalez une erreur.

Isolarium écrit en outre les erreurs inattendues dans un fichier journal du dossier `%LOCALAPPDATA%\Isolarium\Logs`.

## Problèmes fréquents et solutions {#common-problems-and-solutions}

| Problème | Cause et solution |
|---|---|
| Au démarrage, « Aucune autorisation pour Hyper-V » s’affiche. | Votre compte n’est ni administrateur ni membre du groupe « Administrateurs Hyper-V » – ou l’appartenance n’a pas encore pris effet. Déconnectez-vous une fois de Windows et reconnectez-vous. Voir le chapitre [Premier démarrage et droits](#first-start-and-permissions). |
| Aucune VM n’apparaît dans la vue d’ensemble. | Hyper-V n’est pas activé, ou Isolarium s’exécute sans les droits nécessaires (« Continuer quand même »). Vérifiez la barre d’état en bas à gauche et le chapitre [Configuration requise](#system-requirements). |
| Une VM ne démarre pas : « mémoire insuffisante ». | Réduisez la mémoire de la VM, arrêtez d’autres VM ou le bac à sable, ou fermez des programmes gourmands en mémoire. |
| Une VM démarre, mais affiche seulement « No operating system was loaded » ou ne démarre pas le système. | Aucun support d’installation n’est inséré, ou le démarrage sécurisé ne convient pas au système invité. Pour Linux, choisissez le modèle « Autorité de certification UEFI Microsoft » ou désactivez le démarrage sécurisé. |
| Windows 11 ne s’installe pas dans la VM (« Ce PC ne répond actuellement pas à la configuration système requise pour Windows 11 »). | La VM a besoin de la génération 2, du démarrage sécurisé, d’un TPM virtuel et d’au moins 4 Go de mémoire. Le plus simple est de la créer avec **Valeurs Windows 11**. |
| La VM n’a pas d’accès à Internet. | Aucun commutateur ne lui est attribué. Choisissez le « Default Switch » dans le Gestionnaire Hyper-V ou, lors de la création, sous **Réseau**. |
| Le bac à sable ne démarre pas, le profil affiche une erreur. | Lisez le résultat de la vérification dans le profil : le plus souvent, un dossier partagé manque, un lecteur réseau est déconnecté ou la mémoire est réglée trop haut. Corrigez l’erreur et cliquez sur **Vérifier à nouveau**. |
| « Un bac à sable est déjà en cours d’exécution … – arrêtez-le d’abord. » | Windows n’autorise qu’un seul bac à sable à la fois. Arrêtez celui qui s’exécute avec **Arrêter** dans la barre d’état. |
| La fenêtre du bac à sable est fermée, mais l’ordinateur reste lent. | Le bac à sable continue de s’exécuter en arrière-plan. Arrêtez-le avec **Arrêter** dans la barre d’état. |
| Image système : « Disk2vhd disponible – Erreur ». | Disk2vhd n’est pas installé. Cliquez sur **Installer Disk2vhd (winget)**, puis sur **Vérifier à nouveau**. |
| Migration : un `.vdi` ou un `.vmdk` ne peut pas être converti. | L’outil qemu-img manque. Isolarium propose de l’installer ; ensuite, **Vérifier à nouveau**. |
| Au démarrage, Windows affiche « Windows a protégé votre ordinateur ». | Isolarium n’est pas signé numériquement. Voir le chapitre [Installation](#installation), section sur l’avertissement SmartScreen. |

## Signaler une erreur {#reporting-a-problem}

Si rien de tout cela n’aide, signalez l’erreur via les *Issues* du projet sur GitHub (voir le chapitre [Licence, confidentialité et contact](#license-privacy-and-contact)). Sont utiles :

- la version indiquée dans **Aide** › **À propos d’Isolarium**,
- ce que vous avez fait et ce qui s’est passé à la place,
- le texte du message d’erreur (bouton **Copier**).

> **Remarque :** Les messages d’erreur et les journaux peuvent contenir des noms d’utilisateurs, d’ordinateurs ou de dossiers. Vérifiez le texte avant de le publier et remplacez les informations personnelles. Pour les captures d’écran, vous pouvez démarrer Isolarium avec `--screenshot` ; il remplace alors lui-même ces informations par des espaces réservés.
