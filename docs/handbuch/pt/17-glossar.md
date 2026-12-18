# Glossário {#glossary}

**Administradores do Hyper-V**
: Um grupo de utilizadores do Windows. Os seus membros podem controlar o Hyper-V sem serem administradores.

**Arranque seguro (Secure Boot)**
: Proteção que, no arranque da VM, só permite programas de arranque assinados.

**Comutador (comutador virtual)**
: Um distribuidor de rede virtual no Hyper-V, através do qual as VMs acedem à rede.

**Controlo de Conta de Utilizador (UAC)**
: O pedido de confirmação do Windows antes de um programa ser iniciado com direitos de administrador.

**Default Switch**
: Um comutador virtual que o Windows cria automaticamente com o Hyper-V. Através dele, as VMs acedem à Internet pela ligação do seu computador.

**Disk2vhd**
: Programa gratuito da Microsoft (Sysinternals) que copia um Windows em execução para um ficheiro VHDX.

**Exportação (exportação do Hyper-V)**
: Uma cópia de segurança de uma VM, incluindo discos rígidos e pontos de verificação, numa pasta, criada com «Exportar» no Gestor de Hyper-V.

**Ficheiro .wsb**
: Ficheiro de configuração do Sandbox do Windows. Um duplo clique inicia a sandbox com estas definições.

**Ficheiro ISO**
: Imagem de um DVD de instalação, por exemplo do Windows ou do Linux. Serve de suporte de instalação de uma VM.

**Geração**
: Tipo de construção de uma VM do Hyper-V. Geração 2 (UEFI) para todos os sistemas atuais, geração 1 (BIOS) apenas para sistemas muito antigos. Não pode ser alterada depois de a VM ser criada.

**Hyper-V**
: A tecnologia para máquinas virtuais integrada no Windows 11 Pro, Enterprise e Education.

**Imagem (imagem do sistema)**
: Uma cópia do Windows em execução sob a forma de disco rígido virtual (VHDX), criada com o Disk2vhd. A partir dela, pode ser criada uma VM.

**Migração (do VirtualBox ou do VMware)**
: Trazer uma VM do VirtualBox ou do VMware para o Hyper-V: o Isolarium converte os seus discos em VHDX com o qemu-img e cria uma nova VM com os valores lidos. A origem é apenas lida.

**Pasta partilhada**
: Uma pasta ou unidade do seu computador que a sandbox pode ver. Por predefinição, só de leitura.

**Perfil (perfil de sandbox)**
: As definições guardadas de uma sandbox como ficheiro `.wsb`.

**Ponto de verificação**
: Um estado registado de uma VM, ao qual pode regressar mais tarde – como um ponto de restauro. Não substitui uma cópia de segurança.

**qemu-img**
: Ferramenta do programa livre QEMU que converte discos do VirtualBox e do VMware.

**Sandbox (Sandbox do Windows)**
: Um Windows novo e isolado que desaparece sem deixar rasto quando é parado.

**Sistema convidado**
: O sistema operativo executado numa VM – por oposição ao seu próprio Windows, o *anfitrião*.

**SmartScreen**
: Função de proteção do Windows que avisa sobre programas desconhecidos e sem assinatura.

**TPM (TPM virtual)**
: Um componente de segurança exigido pelo Windows 11. O Hyper-V disponibiliza-o à VM de forma virtual.

**VHDX**
: Formato de ficheiro para discos rígidos virtuais no Hyper-V. Um VHDX de *expansão dinâmica* ocupa apenas o espaço correspondente ao seu conteúdo.

**VM (máquina virtual)**
: Um computador completo que é executado como programa no seu computador.

**winget**
: O gestor de pacotes do Windows, com o qual o Isolarium instala, a pedido, o Disk2vhd ou o qemu-img.
