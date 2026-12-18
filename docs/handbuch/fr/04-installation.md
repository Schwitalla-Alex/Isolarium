# Installation {#installation}

Isolarium existe sous deux formes. Vous les trouverez toutes les deux sur la page des versions du projet :

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Fichier | Usage |
|---|---|
| `Isolarium-<Version>-Setup.exe` (aussi sous le nom `Isolarium-Setup.exe`) | **Programme d’installation (recommandé).** Un seul fichier, installe Isolarium pour votre compte d’utilisateur. |
| `Isolarium-<Version>-win-x64.zip` | **Sans installation (portable).** Décompresser et lancer. |

À la place de `<Version>`, le nom du fichier contient le numéro de version, par exemple `0.2.4`.

## Vérifier le téléchargement (recommandé) {#verifying-the-download-recommended}

À côté de chaque fichier, la page des versions propose une *somme de contrôle* (SHA-256). Elle vous permet de vérifier que le fichier vous est parvenu complet et sans modification :

1. Ouvrez le dossier contenant le fichier téléchargé dans l’Explorateur de fichiers.
2. Cliquez avec le bouton droit sur un emplacement vide du dossier et choisissez **Ouvrir dans le Terminal**.
3. Tapez la commande suivante (avec le nom de votre fichier) et appuyez sur Entrée :

   ```
   Get-FileHash .\Isolarium-0.2.4-Setup.exe -Algorithm SHA256
   ```

4. Comparez la longue suite de caractères affichée (*hachage*) avec la valeur de la page des versions ou du fichier `….sha256`. Si les deux correspondent, tout est en ordre.

## Programme d’installation (Setup) {#installer-setup}

Le programme d’installation n’a **pas besoin de droits d’administrateur** : Isolarium est installé uniquement pour votre compte d’utilisateur. Il ne modifie aucune machine virtuelle, aucun disque dur, aucun point de contrôle ni aucun commutateur.

![Le programme d’installation commence par l’accueil et le choix de la langue.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Bienvenue :** Lancez `Isolarium-<Version>-Setup.exe`. Le programme d’installation s’affiche dans la langue de votre Windows. Sous **Langue**, vous pouvez en choisir une autre ; lors d’une nouvelle installation, elle s’applique aussi à Isolarium. Cliquez sur **Suivant**.
2. **Vérification du système :** Le programme d’installation montre ce qui est disponible sur votre ordinateur : édition de Windows, Hyper-V, Bac à sable Windows et appartenance au groupe « Administrateurs Hyper-V ». La vérification ne modifie rien, et l’installation est possible dans tous les cas.

   ![La vérification du système indique si Hyper-V et le Bac à sable Windows sont disponibles.](../images/en/16-setup-systempruefung.png){width=13cm}

   Si votre compte n’est pas encore membre du groupe, le programme d’installation propose la case **Ajouter mon compte au groupe « Administrateurs Hyper-V »**. Si vous la cochez, le contrôle de compte d’utilisateur demande une fois votre accord après l’installation. L’appartenance ne prend effet qu’une fois que vous vous êtes déconnecté de Windows puis reconnecté.
3. **Dossier d’installation :** Le dossier proposé est `%LOCALAPPDATA%\Programs\Isolarium` (un dossier de votre profil d’utilisateur). Le mieux est de le conserver.
4. **Options :** Choisissez si des raccourcis sont créés dans le menu Démarrer et sur le Bureau. Le récapitulatif affiche encore une fois l’ensemble. Cliquez sur **Installer**.
5. **Terminé :** Au bout de quelques secondes, Isolarium est installé et apparaît sous **Paramètres** › **Applications** › **Applications installées**. Cliquez sur **Terminer** pour fermer le programme d’installation.

## Mise à jour vers une nouvelle version {#updating-to-a-new-version}

Téléchargez le programme d’installation de la nouvelle version et lancez-le. Il détecte l’installation existante et remplace les fichiers du programme. **Vos paramètres et profils de bac à sable sont conservés.** Fermez Isolarium au préalable – le programme d’installation vous le signale s’il est encore ouvert.

## Version portable (ZIP) {#portable-version-zip}

1. Téléchargez `Isolarium-<Version>-win-x64.zip` et vérifiez la somme de contrôle comme indiqué ci-dessus.
2. Cliquez avec le bouton droit sur le fichier ZIP et choisissez **Extraire tout…**. Choisissez un dossier, par exemple `C:\Tools\Isolarium`.
3. Dans le dossier décompressé, lancez `Isolarium.exe`. Ne lancez pas le programme directement depuis le fichier ZIP.

Le programme d’installation et la version ZIP utilisent le même dossier de données. Vous pouvez donc passer à tout moment de l’une à l’autre sans perdre vos paramètres.

## Avertissement « Windows a protégé votre ordinateur » {#warning-windows-protected-your-pc}

Isolarium et son programme d’installation ne sont pas signés numériquement. C’est pourquoi, au premier démarrage, Windows peut afficher le message bleu **Windows a protégé votre ordinateur** (SmartScreen). Cliquez alors sur **Informations complémentaires**, puis sur **Exécuter quand même** – mais seulement si la somme de contrôle du fichier correspond à celle de la page des versions.
