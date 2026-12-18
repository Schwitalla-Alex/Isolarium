# Glossaire {#glossary}

**Administrateurs Hyper-V**
: Un groupe d’utilisateurs de Windows. Ses membres peuvent piloter Hyper-V sans être administrateurs.

**Bac à sable (Bac à sable Windows)**
: Un Windows neuf et isolé qui disparaît sans laisser de traces à l’arrêt.

**Commutateur (commutateur virtuel)**
: Un répartiteur réseau virtuel dans Hyper-V, par lequel les VM accèdent au réseau.

**Contrôle de compte d’utilisateur (UAC)**
: La demande de confirmation de Windows avant qu’un programme démarre avec des droits d’administrateur.

**Default Switch**
: Un commutateur virtuel que Windows crée automatiquement avec Hyper-V. Par son intermédiaire, les VM accèdent à Internet via la connexion de votre ordinateur.

**Démarrage sécurisé (Secure Boot)**
: Une protection qui n’autorise que des programmes de démarrage signés au démarrage de la VM.

**Disk2vhd**
: Programme gratuit de Microsoft (Sysinternals) qui copie un Windows en cours d’exécution dans un fichier VHDX.

**Dossier partagé**
: Un dossier ou un lecteur de votre ordinateur que le bac à sable peut voir. En lecture seule par défaut.

**Export (export Hyper-V)**
: Une sauvegarde d’une VM avec ses disques durs et ses points de contrôle dans un dossier, créée avec « Exporter » dans le Gestionnaire Hyper-V.

**Fichier .wsb**
: Fichier de configuration du Bac à sable Windows. Un double-clic démarre le bac à sable avec ces paramètres.

**Fichier ISO**
: Image d’un DVD d’installation, par exemple de Windows ou de Linux. Sert de support d’installation à une VM.

**Génération**
: Type de construction d’une VM Hyper-V. Génération 2 (UEFI) pour tous les systèmes actuels, génération 1 (BIOS) uniquement pour les très anciens. Ne peut plus être modifiée après la création.

**Hyper-V**
: La technique de machines virtuelles intégrée à Windows 11 Professionnel, Entreprise et Éducation.

**Image (image système)**
: Une copie du Windows en cours d’exécution sous forme de disque dur virtuel (VHDX), créée avec Disk2vhd. On peut en faire une VM.

**Migration (depuis VirtualBox ou VMware)**
: Transférer une VM de VirtualBox ou de VMware vers Hyper-V : Isolarium convertit ses disques durs en VHDX avec qemu-img et crée une nouvelle VM avec les valeurs lues. La source est uniquement lue.

**Point de contrôle**
: Un état enregistré d’une VM, auquel vous pouvez revenir plus tard – comme un point de restauration. Ne remplace pas une sauvegarde des données.

**Profil (profil de bac à sable)**
: Les paramètres enregistrés d’un bac à sable sous forme de fichier `.wsb`.

**qemu-img**
: Outil du programme libre QEMU qui convertit les disques durs de VirtualBox et de VMware.

**SmartScreen**
: Fonction de protection de Windows qui avertit avant l’exécution de programmes inconnus et non signés.

**Système invité**
: Le système d’exploitation qui s’exécute dans une VM – par opposition à votre propre Windows, l’*hôte*.

**TPM (TPM virtuel)**
: Un composant de sécurité que Windows 11 exige. Hyper-V le fournit à la VM sous forme virtuelle.

**VHDX**
: Format de fichier des disques durs virtuels dans Hyper-V. Un VHDX *à extension dynamique* n’occupe que la place de son contenu.

**VM (machine virtuelle)**
: Un ordinateur complet qui s’exécute comme un programme sur votre ordinateur.

**winget**
: Le gestionnaire de paquets de Windows, avec lequel Isolarium installe sur demande Disk2vhd ou qemu-img.
