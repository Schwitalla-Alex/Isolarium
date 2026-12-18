# Langues {#languages}

Isolarium existe en 25 langues. L’**allemand** est la langue d’origine, l’**anglais** a été vérifié manuellement. Toutes les autres langues sont **traduites automatiquement** (avec un glossaire par langue et un contrôle visuel des boîtes de dialogue), mais n’ont pas été vérifiées par des locuteurs natifs.

| Code | Langue | Nom natif | Sens d’écriture | Traduction |
|---|---|---|---|---|
| de | allemand | Deutsch | gauche → droite | original |
| en | anglais | English | gauche → droite | vérifiée manuellement |
| fr | français | Français | gauche → droite | automatique |
| es | espagnol | Español | gauche → droite | automatique |
| it | italien | Italiano | gauche → droite | automatique |
| pt | portugais (Portugal) | Português | gauche → droite | automatique |
| nl | néerlandais | Nederlands | gauche → droite | automatique |
| pl | polonais | Polski | gauche → droite | automatique |
| sv | suédois | Svenska | gauche → droite | automatique |
| da | danois | Dansk | gauche → droite | automatique |
| nb | norvégien (bokmål) | Norsk bokmål | gauche → droite | automatique |
| fi | finnois | Suomi | gauche → droite | automatique |
| cs | tchèque | Čeština | gauche → droite | automatique |
| sk | slovaque | Slovenčina | gauche → droite | automatique |
| hu | hongrois | Magyar | gauche → droite | automatique |
| ro | roumain | Română | gauche → droite | automatique |
| el | grec | Ελληνικά | gauche → droite | automatique |
| bg | bulgare | Български | gauche → droite | automatique |
| hr | croate | Hrvatski | gauche → droite | automatique |
| sl | slovène | Slovenščina | gauche → droite | automatique |
| uk | ukrainien | Українська | gauche → droite | automatique |
| ru | russe | Русский | gauche → droite | automatique |
| ar | arabe | العربية | droite → gauche | automatique |
| zh | chinois (simplifié) | [中文（简体）]{lang=zh} | gauche → droite | automatique |
| ja | japonais | [日本語]{lang=ja} | gauche → droite | automatique |

## Langue au premier démarrage {#language-at-the-first-start}

Au premier démarrage, Isolarium suit la langue d’affichage de Windows. Pour une variante régionale, c’est la langue elle-même qui s’applique – un Windows autrichien ou suisse en allemand affiche donc l’allemand. Si Isolarium ne prend pas en charge la langue de Windows, l’interface s’affiche en anglais. Cela vaut aussi pour le chinois traditionnel (Taïwan, Hong Kong).

## Changer de langue {#changing-the-language}

En bas à droite de la barre d’état se trouve le bouton avec le globe terrestre et la langue actuelle. Un clic ouvre la liste de toutes les langues, chacune sous son nom natif.

![Le choix de la langue en bas à droite de la barre d’état.](../images/en/13-sprachmenue.png)

L’interface change **immédiatement**, sans redémarrage. La première entrée, **Comme le système**, suit de nouveau la langue de Windows. Isolarium enregistre votre choix dans le fichier `einstellungen.json` du dossier de données `%LOCALAPPDATA%\Isolarium`.

## Arabe : écriture de droite à gauche {#arabic-right-to-left-writing}

En arabe, toute la fenêtre est inversée : les menus, les boutons et la liste commencent à droite. Les chemins, commandes, noms de fichiers, tailles et nombres conservent en revanche leur ordre de gauche à droite et les chiffres latins.

![La vue d’ensemble en arabe – la fenêtre est inversée.](../images/alle/19-uebersicht-arabisch.png)

## Langue du programme d’installation {#language-of-the-setup}

Le programme d’installation démarre dans la langue de Windows ; sur la première page, vous pouvez en choisir une autre. Lors d’une **nouvelle installation**, Isolarium reprend cette langue si vous l’avez modifiée. Lors d’une mise à jour, la langue définie dans Isolarium reste inchangée. La désinstallation s’affiche dans la langue définie dans Isolarium.

## Signaler une erreur de traduction {#reporting-translation-errors}

Signalez les erreurs et les formulations maladroites d’une traduction via **Aide** › **Signaler une erreur de traduction** ou via la remarque tout en bas du menu des langues. Isolarium ouvre alors dans le navigateur un formulaire préparé sur GitHub, dans lequel la langue et la version sont déjà saisies. Pour l’envoyer, vous avez besoin d’un compte GitHub gratuit. Les corrections sont les bienvenues !
