# Licence, confidentialité et contact {#license-privacy-and-contact}

## Licence {#license}

Isolarium est un logiciel libre sous **Apache License 2.0**. Vous pouvez utiliser, diffuser et modifier le programme gratuitement ; les détails figurent dans le fichier `LICENSE`, joint à chaque téléchargement. Isolarium est fourni sans garantie.

Le fichier `THIRD-PARTY-NOTICES.md` cite les bibliothèques qu’Isolarium utilise et leurs licences. **Disk2vhd** (Microsoft Sysinternals) et **qemu-img** (QEMU) sont des programmes indépendants avec leurs propres licences. Ils ne font pas partie d’Isolarium et ne sont installés qu’à votre demande.

Hyper-V, Windows et Windows Sandbox sont des marques de Microsoft. VirtualBox est une marque d’Oracle, VMware une marque de Broadcom. Isolarium est un projet indépendant et n’est lié à aucune de ces entreprises.

## Confidentialité {#privacy}

- Isolarium ne collecte **aucune** donnée d’utilisation et n’envoie rien au développeur ni à des tiers.
- Tous les paramètres restent sur votre ordinateur, dans le dossier de données `%LOCALAPPDATA%\Isolarium`.
- Isolarium n’accède à Internet que si vous le déclenchez vous-même : par exemple en ouvrant une page dans le navigateur ou lors d’une installation avec winget.
- Une **image système** contient toutes les données de votre ordinateur sans chiffrement. Conservez-la en lieu sûr et ne la transmettez pas (voir le chapitre [Image système](#system-image)).

## Contact et code source {#contact-and-source-code}

Vous trouverez le code source, les téléchargements et toutes les versions sur GitHub :

**<https://github.com/Schwitalla-Alex/Isolarium>**

Les signalements d’erreurs, questions et idées sont les bienvenus – de préférence sous forme d’*Issue* :

**<https://github.com/Schwitalla-Alex/Isolarium/issues>**

Ne signalez pas publiquement les failles de sécurité, mais comme décrit dans le fichier `SECURITY.md` du projet.
