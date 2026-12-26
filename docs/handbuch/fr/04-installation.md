# Installation {#installation}

Isolarium existe sous deux formes. Vous les trouverez toutes les deux sur la page des versions du projet :

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Fichier | Usage |
|---|---|
| `Isolarium-<Version>-Setup.exe` (aussi sous le nom `Isolarium-Setup.exe`) | **Programme d’installation (recommandé).** Un seul fichier, installe Isolarium uniquement pour votre compte d’utilisateur ou pour tous les utilisateurs de l’ordinateur. |
| `Isolarium-<Version>-win-x64.zip` | **Sans installation (portable).** Décompresser et lancer. |

À la place de `<Version>`, le nom du fichier contient le numéro de version, par exemple `0.3.0`.

## Vérifier le téléchargement (recommandé) {#verifying-the-download-recommended}

À côté de chaque fichier, la page des versions propose une *somme de contrôle* (SHA-256). Elle vous permet de vérifier que le fichier vous est parvenu complet et sans modification :

1. Ouvrez le dossier contenant le fichier téléchargé dans l’Explorateur de fichiers.
2. Cliquez avec le bouton droit sur un emplacement vide du dossier et choisissez **Ouvrir dans le Terminal**.
3. Tapez la commande suivante (avec le nom de votre fichier) et appuyez sur Entrée :

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Comparez la longue suite de caractères affichée (*hachage*) avec la valeur de la page des versions ou du fichier `….sha256`. Si les deux correspondent, tout est en ordre.

## Programme d’installation (Setup) {#installer-setup}

Le programme d’installation lui-même s’exécute sans droits d’administrateur. Il ne modifie aucune machine virtuelle, aucun disque dur, aucun point de contrôle ni aucun commutateur.

![Le programme d’installation commence par l’accueil et le choix de la langue.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Bienvenue :** Lancez `Isolarium-<Version>-Setup.exe`. Le programme d’installation s’affiche dans la langue de votre Windows. Sous **Langue**, vous pouvez en choisir une autre ; lors d’une nouvelle installation, elle s’applique aussi à Isolarium. Cliquez sur **Suivant**.
2. **Vérification du système :** Le programme d’installation montre ce qui est disponible sur votre ordinateur : édition de Windows, Hyper-V, Bac à sable Windows et appartenance au groupe « Administrateurs Hyper-V ». La vérification ne modifie rien, et l’installation est possible dans tous les cas.

   ![La vérification du système indique si Hyper-V et le Bac à sable Windows sont disponibles.](../images/en/16-setup-systempruefung.png){width=13cm}

   Si votre compte n’est pas encore membre du groupe, le programme d’installation propose la case **Ajouter mon compte au groupe « Administrateurs Hyper-V »**. Si vous la cochez, le contrôle de compte d’utilisateur demande une fois votre accord après l’installation. L’appartenance ne prend effet qu’après une déconnexion de Windows suivie d’une reconnexion.
3. **Type d’installation et dossier :** Choisissez pour qui Isolarium est installé (voir ci-dessous).

   ![Sur cette page, vous choisissez « Pour moi uniquement » ou « Pour tous les utilisateurs ».](../images/en/20-setup-installationsart.png){width=13cm}

4. **Options :** Choisissez si des raccourcis sont créés dans le menu Démarrer et sur le Bureau. Le récapitulatif affiche encore une fois l’ensemble. Cliquez sur **Installer**.
5. **Terminé :** Au bout de quelques secondes, Isolarium est installé et apparaît sous **Paramètres** › **Applications** › **Applications installées**. Cliquez sur **Terminer** pour fermer le programme d’installation.

### Pour moi uniquement ou pour tous les utilisateurs ? {#just-for-me-or-for-all-users}

| Type d’installation | Dossier | Ce que cela signifie |
|-----|------------|--------|
| **Pour moi uniquement** (présélectionné) | `%LOCALAPPDATA%\Programs\Isolarium` (dans votre profil d’utilisateur, modifiable) | Aucun droit d’administrateur nécessaire. Isolarium n’est disponible que pour votre compte d’utilisateur. |
| **Pour tous les utilisateurs** | `C:\Program Files\Isolarium` (fixe) | Isolarium est disponible pour tous les comptes d’utilisateur de l’ordinateur. Seuls les administrateurs peuvent modifier les fichiers du programme. Windows demande une fois des droits d’administrateur lors de l’installation. |

**Pour tous les utilisateurs** est le choix le plus sûr si Isolarium doit parfois s’exécuter avec des droits d’administrateur : un dossier de votre profil d’utilisateur pourrait aussi être modifié par d’autres programmes sans droits d’administrateur (voir le chapitre [Premier démarrage et droits](#first-start-and-permissions)).

Avec **Pour tous les utilisateurs** (et lors de l’ajout au groupe), la demande du contrôle de compte d’utilisateur indique le programme **Windows PowerShell** de Microsoft. C’est voulu : Windows PowerShell copie d’abord le programme d’installation dans un dossier que seuls les administrateurs peuvent modifier, et ne le lance avec des droits d’administrateur qu’à partir de là. Ainsi, aucun fichier de votre dossier Téléchargements ne peut être chargé avec des droits d’administrateur. Auparavant, il vérifie que la copie correspond exactement au programme d’installation que vous avez lancé ; si le fichier a été modifié entre-temps, il s’arrête sans rien installer. Le récapitulatif affiché avant **Installer** signale cette demande.

Si Isolarium est déjà installé **uniquement pour vous** et que vous choisissez **Pour tous les utilisateurs**, le programme d’installation propose de supprimer l’installation précédente. Vos paramètres et profils de bac à sable sont conservés. Si vous gardez les deux, votre propre installation s’appelle « Isolarium (pour moi uniquement) » dans le menu Démarrer.

## Mise à jour vers une nouvelle version {#updating-to-a-new-version}

Téléchargez le programme d’installation de la nouvelle version et lancez-le. Il détecte l’installation existante, y compris son type d’installation, et remplace les fichiers du programme dans le même dossier. **Vos paramètres et profils de bac à sable sont conservés.**

Le programme d’installation décompresse d’abord entièrement la nouvelle version et n’échange les fichiers qu’ensuite. Si quelque chose échoue, la version précédente est de nouveau là, inchangée.

Fermez Isolarium au préalable. Si Isolarium est encore ouvert – même dans un autre compte d’utilisateur connecté –, le programme d’installation ne modifie rien et en indique la raison.

## Version portable (ZIP) {#portable-version-zip}

1. Téléchargez `Isolarium-<Version>-win-x64.zip` et vérifiez la somme de contrôle comme indiqué ci-dessus.
2. Cliquez avec le bouton droit sur le fichier ZIP et choisissez **Extraire tout…**. Choisissez un dossier, par exemple `C:\Tools\Isolarium`.
3. Dans le dossier décompressé, lancez `Isolarium.exe`. Ne lancez pas le programme directement depuis le fichier ZIP.

Le programme d’installation et la version ZIP utilisent le même dossier de données. Vous pouvez donc passer à tout moment de l’une à l’autre sans perdre vos paramètres.

## Avertissement « Windows a protégé votre ordinateur » {#warning-windows-protected-your-pc}

Isolarium et son programme d’installation ne sont pas signés numériquement. C’est pourquoi, au premier démarrage, Windows peut afficher le message bleu **Windows a protégé votre ordinateur** (SmartScreen). Cliquez alors sur **Informations complémentaires**, puis sur **Exécuter quand même** – mais seulement si la somme de contrôle du fichier correspond à celle de la page des versions.

## Installation silencieuse (pour les administrateurs) {#silent-installation-for-administrators}

Pour la distribution de logiciels et les scripts, le programme d’installation fonctionne aussi sans fenêtre. Le résultat est indiqué par le code de retour.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language fr] [--log C:\Chemin\setup.log]
```

| Option | Effet |
|---|---|
| `--silent` | Installe ou met à jour sans fenêtre. Sans autre option : uniquement pour le compte qui exécute la commande. |
| `--all-users` | Pour tous les utilisateurs, dans `C:\Program Files\Isolarium`. Pour cela, la commande doit déjà s’exécuter avec des droits d’administrateur (par exemple en tant que SYSTEM dans la distribution de logiciels) ; sans fenêtre, il n’y a pas de demande du contrôle de compte d’utilisateur. |
| `--no-start-menu-shortcut` | Pas de raccourci dans le menu Démarrer. |
| `--no-desktop-shortcut` | Pas de raccourci sur le Bureau. |
| `--language <code>` | Langue du journal et des raccourcis, par exemple `de` ou `en`. Si le compte qui exécute la commande n’a pas encore de paramètres, Isolarium y démarre aussi dans cette langue. Sans cette option, c’est la langue de Windows qui s’applique. |
| `--log <fichier>` | Écrit le résultat et le message dans ce fichier. |

La désinstallation peut elle aussi se faire en silence, avec le programme de désinstallation du dossier du programme :

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Chemin\desinstallation.log]
```

Sans `--all-users`, la commande supprime l’installation « pour moi uniquement » du compte qui l’exécute. La désinstallation silencieuse ne supprime jamais les données des utilisateurs.

**Codes de retour :**

| Code | Signification |
|---|---|
| `0` | Réussite. |
| `10` | Isolarium est encore ouvert (dans le compte qui exécute la commande). Rien n’a été modifié. |
| `11` | Isolarium est encore ouvert dans un autre compte d’utilisateur connecté. Rien n’a été modifié. |
| `12` | Aucune installation trouvée (désinstallation). |
| `13` | Paquet d’installation absent ou endommagé – par exemple, le programme de désinstallation a été lancé au lieu du programme d’installation. |
| `14` | Pas d’accès en écriture au dossier d’installation. |
| `15` | Le dossier d’installation n’est pas utilisable (par exemple un dossier étranger qui n’est pas vide). |
| `16` | Le fichier d’installation a été modifié pendant la demande du contrôle de compte d’utilisateur ; pour des raisons de sécurité, rien n’a été installé (uniquement avec fenêtre). |
| `87` | Options inconnues ou non valides. |
| `740` | « Pour tous les utilisateurs » sans droits d’administrateur. |
| `1223` | La demande du contrôle de compte d’utilisateur a été refusée (uniquement avec fenêtre). |
| `1603` | Autre erreur ; détails dans le journal (`--log`). |
| `1618` | Un autre programme d’installation d’Isolarium est en cours d’exécution. |

> **Sécurité :** Ne lancez l’installation silencieuse pour tous les utilisateurs qu’à partir d’un dossier que seuls les administrateurs peuvent modifier – pas depuis le dossier Téléchargements d’un utilisateur. Sinon, une DLL étrangère déposée à cet endroit pourrait être chargée avec des droits d’administrateur. Les outils de distribution de logiciels qui s’exécutent en tant que SYSTEM remplissent généralement déjà cette condition.
