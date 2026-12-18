# Migrar VMs do VirtualBox ou do VMware {#migrating-vms-from-virtualbox-or-vmware}

As máquinas virtuais do **VirtualBox** ou do **VMware** podem continuar a ser utilizadas no Hyper-V. Para isso, o Isolarium lê as definições da VM, converte os seus discos em ficheiros VHDX e cria uma VM do Hyper-V correspondente. **Os ficheiros de origem são apenas lidos, nunca alterados.**

São suportados os ficheiros `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` e `.ova` (formato de exportação de ambos os programas), bem como discos individuais nos formatos `.vdi`, `.vmdk` e `.vhd`.

Escolha **Novo** › **Máquina virtual** › **Migrar do VirtualBox/VMware …** e, em seguida, o ficheiro da VM.

![Migração de uma VM do VMware: valores lidos, nova VM e verificações.](../images/en/12-uebernahme.png){width=13cm}

**Origem** – o Isolarium mostra o que leu do ficheiro: memória, processadores, firmware (BIOS ou UEFI), sistema convidado e discos.

**Nova VM** – nome da nova VM (determina também os nomes dos ficheiros VHDX), a **Pasta de destino dos ficheiros VHDX** e a **Geração**. O Isolarium sugere a geração adequada ao firmware da origem.

**Verificações antes de iniciar** – o Isolarium verifica, entre outras coisas, se a VM de origem ainda está em execução, se tem instantâneos (só é migrado o estado atual), se há espaço livre suficiente e se as extensões de convidado do programa antigo devem ser removidas.

Com **Converter e criar VM …**, o Isolarium converte os discos em ficheiros VHDX de expansão dinâmica. Em seguida, abre-se a caixa de diálogo «Nova máquina virtual» com os valores migrados. A rede fica propositadamente desligada; se necessário, escolha um comutador.

> **Nota:** Para discos `.vdi` e `.vmdk`, o Isolarium precisa da ferramenta **qemu-img** do programa livre QEMU. Esta não faz parte do Isolarium; se faltar, o Isolarium propõe a instalação com o winget.

> **Dica:** Antes da migração, desinstale na VM antiga as «VirtualBox Guest Additions» ou as «VMware Tools». No Hyper-V são desnecessárias e podem causar problemas no primeiro arranque.
