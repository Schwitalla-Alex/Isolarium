# Máquinas virtuais {#virtual-machines}

Uma máquina virtual (VM) é um computador completo que é executado como programa no seu computador. Tem memória própria, processadores próprios e um disco rígido próprio – um *ficheiro VHDX* no seu disco rígido real. O que acontece na VM fica na VM.

## Criar uma nova VM {#creating-a-new-vm}

Escolha **Novo** › **Máquina virtual** › **Criar nova …**. Abre-se a caixa de diálogo **Nova máquina virtual**.

![A caixa de diálogo «Nova máquina virtual» depois de clicar em «Predefinições do Windows 11».](../images/en/04-neue-vm.png){width=13cm}

1. **Nome** (Name) – um nome para a VM, por exemplo «Windows 11 Test». Aparece na descrição geral e no Gestor de Hyper-V.
2. **Predefinições do Windows 11** (Windows 11 defaults) – define com um clique todos os valores de que o Windows 11 precisa como sistema convidado: geração 2, 4 GB de memória, 2 processadores, disco rígido de 64 GB, arranque seguro e TPM virtual. A rede fica propositadamente desligada, para que a VM não entre na rede sem intenção.
3. **Criar VM** (Create VM) – cria a VM. O botão só fica ativo quando todos os dados estiverem corretos.

As restantes secções da caixa de diálogo:

| Secção | Significado |
|---|---|
| **Localização** | Onde o Hyper-V guarda os ficheiros da VM. **Predefinição** utiliza a pasta das definições do Hyper-V. O Isolarium verifica de imediato se a sua conta pode escrever nessa pasta. |
| **Geração** | **Geração 2 (UEFI, recomendada)** para todos os sistemas atuais; **Geração 1** apenas para sistemas operativos muito antigos. A geração não pode ser alterada mais tarde. |
| **Memória e processador** | Memória de arranque em MB e número de processadores. Com **Utilizar memória dinâmica**, a VM devolve ao computador a memória que não utiliza. |
| **Disco rígido** | criar um novo VHDX (só cresce com o conteúdo), utilizar um existente ou, por agora, nenhum |
| **Pontos de verificação** | **Pontos de verificação automáticos** cria um ponto de verificação em cada arranque (predefinição: desativado). |
| **Rede e instalação** | o *comutador* virtual para a rede e o **Suporte de instalação**, normalmente um ficheiro ISO do Windows ou do Linux |
| **Segurança** | **Arranque seguro** com o modelo «Microsoft Windows» ou – para muitos sistemas Linux – «Microsoft UEFI Certificate Authority», além do **TPM virtual** (necessário para o Windows 11) |

O Isolarium assinala de imediato as entradas incorretas e explica o que deve ser alterado.

> **Dica:** Para ter rede na VM, escolha em **Rede** o «Default Switch». Assim, a VM acede à Internet através do seu computador, sem ficar visível na rede da empresa.

## Iniciar, ligar e parar uma VM {#starting-connecting-to-and-stopping-a-vm}

Selecione a VM na lista. A barra de ações disponibiliza então:

| Botão | Efeito |
|---|---|
| **Iniciar** | liga a VM |
| **Encerrar** | encerra corretamente o sistema operativo na VM (como «Iniciar» › «Encerrar») |
| **Desligar** | desliga a VM de imediato – como tirar a ficha da tomada. Os dados não guardados na VM perdem-se; por isso, o Isolarium pede confirmação. |
| **Pausar** / **Retomar** | congela a VM ou deixa-a continuar |
| **Ligar** | abre a janela da VM (ecrã, teclado, rato) |
| **Eliminar** | remove a VM (ver abaixo) |

Um duplo clique numa VM também abre a sua janela.

## Pontos de verificação {#checkpoints}

Um *ponto de verificação* regista o estado de uma VM – como um ponto de restauro. Crie um antes de uma atualização ou de uma experiência; se algo correr mal, regresse a ele.

Os pontos de verificação da VM selecionada aparecem à direita, em **Pontos de verificação**, em forma de árvore (ver a imagem da descrição geral). A nota «O estado atual da VM baseia-se neste» mostra a partir de que ponto de verificação a VM está a continuar.

- **Criar** – cria um novo ponto de verificação; o Isolarium pede um nome.
- **Aplicar** – repõe a VM no ponto de verificação selecionado. Todas as alterações desde o último ponto de verificação perdem-se. Crie antes um novo ponto de verificação se pretender manter o estado atual.
- **Eliminar** – remove o ponto de verificação selecionado. O estado atual da VM mantém-se, mas deixa de ser possível regressar a este ponto de verificação.

> **Nota:** Os pontos de verificação não substituem uma cópia de segurança. Ficam guardados junto do disco rígido da VM e perdem-se juntamente com ele.

## Eliminar uma VM {#deleting-a-vm}

Selecione a VM e clique em **Eliminar** na barra de ações.

![Antes de eliminar, o Isolarium pede confirmação; sem a marca de verificação, os discos rígidos são mantidos.](../images/en/05-vm-loeschen.png){width=11cm}

O Isolarium remove a VM e os respetivos pontos de verificação do Hyper-V. Os **discos rígidos virtuais são mantidos**, a não ser que selecione expressamente **Eliminar também permanentemente os discos rígidos virtuais**. A caixa de diálogo mostra então exatamente que ficheiros serão eliminados – permanentemente, não para a Reciclagem. Se a VM ainda estiver em execução, é desligada antes de ser eliminada.

## Importar uma exportação do Hyper-V {#importing-a-hyper-v-export}

Uma VM que foi guardada com **Exportar** no Gestor de Hyper-V (por exemplo, noutro computador) pode ser recuperada com **Novo** › **Máquina virtual** › **Importar exportação do Hyper-V …**. Escolha primeiro a pasta da exportação.

![Importação de uma exportação do Hyper-V com cópia, novo nome e escolha da rede.](../images/en/11-hyperv-import.png){width=13cm}

- **Copiar com novo ID (recomendado)** – os ficheiros são copiados para as pastas predefinidas do Hyper-V. A exportação fica inalterada e pode ser importada novamente.
- **Registar no local** – nada é copiado; a VM é executada diretamente a partir da pasta da exportação. É rápido e poupa espaço, mas a pasta não pode ser movida nem eliminada depois.

Se o nome já existir, o Isolarium sugere um nome livre. Se faltar um comutador ao qual a VM estava ligada na exportação, escolha em **Placas de rede** um existente ou «Sem rede». Antes da importação, o Hyper-V verifica se a VM pode ser executada neste computador (**Verificação (Compare-VM)**). Com **Importar**, o processo começa; consoante o tamanho, demora alguns minutos.
