# Imagem do sistema {#system-image}

Uma imagem do sistema é uma cópia do seu Windows em execução sob a forma de disco rígido virtual (VHDX). A partir dela, pode criar mais tarde uma VM – por exemplo, para continuar a utilizar um computador antigo com todos os seus programas depois de este ter sido retirado de serviço.

Para isso, o Isolarium utiliza o programa gratuito **Disk2vhd** da Microsoft (Sysinternals). Este não faz parte do Isolarium; se faltar, o Isolarium propõe a instalação.

> **Importante – leia antes da primeira imagem:**
>
> - A imagem contém **todos os dados** deste computador – documentos, palavras-passe guardadas, certificados – e **sem encriptação**. Proteja o ficheiro VHDX em conformidade e não o partilhe.
> - Num computador de trabalho, uma cópia deste tipo poderá ter de ser acordada dentro da empresa (por exemplo, com o departamento de TI).
> - Uma VM criada a partir da imagem tem o mesmo nome de computador e a mesma pertença ao domínio que o seu computador. Por isso, **não pode estar na mesma rede** – o Isolarium cria-a sem rede.
> - Antes do primeiro arranque da VM, não abra o VHDX com um duplo clique no seu computador. Isso monta-o como unidade e pode alterar a configuração de arranque.

## Criar uma imagem {#creating-an-image}

Escolha **Novo** › **Imagem do sistema** › **Criar nova …**.

![A caixa de diálogo «Criar imagem do sistema» com as verificações antes do arranque.](../images/en/10-systemabbild.png){width=13cm}

1. **Pasta de destino** (Target folder) – com **Procurar …** (Browse …), escolha uma pasta com espaço livre suficiente, de preferência noutra unidade ou num disco rígido externo. **Nome do ficheiro** vem preenchido com o nome do computador e a data.
2. **Verificações antes de iniciar** (Checks before starting) – o Isolarium verifica se o Disk2vhd existe e tem uma assinatura autêntica, que volumes pertencem à imagem, se o BitLocker está ativo, se a pasta de destino é adequada (sistema de ficheiros, espaço livre) e que direitos são necessários. Com **Verificar novamente**, repete a verificação, por exemplo depois de instalar o Disk2vhd.

Se faltar o Disk2vhd, tem três possibilidades: **Instalar Disk2vhd (winget)** instala a «Sysinternals Suite» da Microsoft; **Abrir página de transferência** leva à página da Microsoft; com **Escolher caminho do Disk2vhd …**, indica um ficheiro já existente.

Em **Selecionar no Disk2vhd**, o Isolarium mostra que volumes deve marcar no Disk2vhd e quais não deve. Em seguida, clique em **Iniciar** e confirme o aviso de segurança. Após o pedido do Controlo de Conta de Utilizador, o Disk2vhd abre-se:

1. Marque **Use Vhdx** e **Use Volume Shadow Copy**.
2. Em **VHD File name**, introduza o caminho que o Isolarium mostra (botão **Copiar caminho**).
3. Marque apenas os volumes que o Isolarium indica e clique em **Create**.

Entretanto, o Isolarium mostra um progresso estimado; o estado exato é apresentado pelo Disk2vhd na sua própria janela. Consoante a quantidade de dados, demora de alguns minutos a várias horas. A imagem está completa quando o Disk2vhd indicar por fim «Completed».

## Criar uma VM a partir da imagem {#creating-a-vm-from-the-image}

As imagens concluídas aparecem na descrição geral com o tipo **Imagem**. Selecione uma e clique em **Criar VM da imagem** (ou, na caixa de diálogo, em **Criar VM a partir desta imagem**). Abre-se a caixa de diálogo «Nova máquina virtual» com predefinições adequadas: geração 2, o VHDX como disco rígido, arranque seguro, TPM e **sem rede**.

Uma imagem que tenha criado noutro local é adicionada à lista com **Novo** › **Imagem do sistema** › **Adicionar imagem existente …**.

> **Nota:** Se a VM criada a partir de uma imagem não arrancar, o seu computador pode ainda estar instalado no antigo modo BIOS. Nesse caso, crie a VM com **Geração 1**.
