# Désinstallation et dossier de données {#uninstalling-and-the-data-folder}

## Désinstaller Isolarium {#uninstalling-isolarium}

Si vous avez installé Isolarium avec le programme d’installation, supprimez-le comme n’importe quel autre programme :

1. Ouvrez **Paramètres** › **Applications** › **Applications installées**.
2. À côté d’**Isolarium**, cliquez sur les trois points et choisissez **Désinstaller**.

![La désinstallation demande si les données d’Isolarium doivent aussi être supprimées.](../images/en/18-deinstallation.png){width=13cm}

Vos données dans le dossier de données sont conservées, sauf si vous cochez la case **Supprimer aussi les données d’Isolarium** et confirmez une seconde fois.

> **Remarque :** Même dans ce cas, la désinstallation ne supprime **jamais** de disques durs virtuels ni de fichiers de VM (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) et ne modifie rien dans Hyper-V. Vos VM, points de contrôle, commutateurs et images système restent tels quels. L’appartenance au groupe « Administrateurs Hyper-V » est elle aussi conservée.

Pour supprimer la version portable (ZIP), supprimez son dossier – et, si vous le souhaitez, le dossier de données.

## Le dossier de données {#the-data-folder}

Isolarium enregistre tout ce que vous paramétrez dans le dossier

`%LOCALAPPDATA%\Isolarium`

Vous l’ouvrez en saisissant cette ligne dans la barre d’adresse de l’Explorateur de fichiers. Il contient :

| Fichier ou dossier | Contenu |
|---|---|
| `Sandbox\Profile` | vos profils de bac à sable sous forme de fichiers `.wsb` |
| `einstellungen.json` | la langue choisie |
| `systemabbilder.json` | la liste des images système de la vue d’ensemble (les images elles-mêmes se trouvent là où vous les avez créées) |
| `systemabbild.json`, `uebernahme.json` | les derniers paramètres utilisés dans les boîtes de dialogue |
| `Logs` | des journaux pour le diagnostic des erreurs |

Les fichiers temporaires se trouvent sous `%TEMP%\Isolarium`. Les fichiers du programme installé se trouvent séparément sous `%LOCALAPPDATA%\Programs\Isolarium`.

> **Conseil :** Supprimez le dossier de données si vous voulez rétablir l’état initial d’Isolarium. Sauvegardez d’abord le dossier `Sandbox\Profile` si vous voulez conserver vos profils.
