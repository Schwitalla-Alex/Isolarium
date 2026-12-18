# Resolução de problemas {#troubleshooting}

## Ler mensagens de erro {#reading-error-messages}

Se algo correr mal, o Isolarium mostra uma mensagem que explica a causa em palavras simples e indica o que pode fazer. Com **Mostrar detalhes**, vê também o texto técnico e as entradas correspondentes do registo de eventos do Hyper-V. **Copiar** coloca tudo na área de transferência – útil quando procura ajuda ou comunica um erro.

Além disso, o Isolarium regista os erros inesperados num ficheiro de registo na pasta `%LOCALAPPDATA%\Isolarium\Logs`.

## Problemas frequentes e soluções {#common-problems-and-solutions}

| Problema | Causa e solução |
|---|---|
| No arranque, aparece «Sem permissão para o Hyper-V». | A sua conta não é administrador nem membro do grupo «Administradores do Hyper-V» – ou a pertença ainda não produz efeito. Termine sessão no Windows uma vez e volte a iniciar sessão. Consulte o capítulo [Primeiro arranque e permissões](#first-start-and-permissions). |
| Não aparecem VMs na descrição geral. | O Hyper-V não está ativado, ou o Isolarium está a ser executado sem os direitos necessários («Continuar mesmo assim»). Verifique a barra de estado no canto inferior esquerdo e o capítulo [Requisitos do sistema](#system-requirements). |
| Uma VM não inicia: «memória insuficiente». | Reduza a memória da VM, pare outras VMs ou a sandbox, ou feche programas que consomem muita memória. |
| Uma VM inicia, mas mostra apenas «No operating system was loaded» ou não arranca. | Não está inserido nenhum suporte de instalação, ou o arranque seguro não é adequado ao sistema convidado. Para Linux, escolha o modelo «Microsoft UEFI Certificate Authority» ou desative o arranque seguro. |
| Não é possível instalar o Windows 11 na VM («Este PC não cumpre atualmente os requisitos de sistema do Windows 11»). | A VM precisa da geração 2, do arranque seguro, de um TPM virtual e de pelo menos 4 GB de memória. A forma mais simples é criá-la com **Predefinições do Windows 11**. |
| A VM não tem Internet. | Não tem nenhum comutador atribuído. No Gestor de Hyper-V ou, ao criar a VM, em **Rede**, escolha o «Default Switch». |
| A sandbox não inicia e o perfil mostra um erro. | Leia o resultado da verificação no perfil: normalmente falta uma pasta partilhada, uma unidade de rede está desligada ou a memória definida é demasiado elevada. Resolva o erro e clique em **Verificar novamente**. |
| «Já está em execução uma sandbox … – pare-a primeiro.» | O Windows só permite uma sandbox de cada vez. Pare a sandbox em execução com **Parar** na barra de estado. |
| A janela da sandbox está fechada, mas o computador continua lento. | A sandbox continua a ser executada em segundo plano. Pare-a com **Parar** na barra de estado. |
| Imagem do sistema: «Disk2vhd disponível – Erro». | O Disk2vhd não está instalado. Clique em **Instalar Disk2vhd (winget)** e depois em **Verificar novamente**. |
| Migração: não é possível converter um ficheiro `.vdi` ou `.vmdk`. | Falta a ferramenta qemu-img. O Isolarium propõe a instalação; em seguida, clique em **Verificar novamente**. |
| No arranque, o Windows mostra «O Windows protegeu o seu PC». | O Isolarium não tem assinatura digital. Consulte o capítulo [Instalação](#installation), secção sobre o aviso do SmartScreen. |

## Comunicar um erro {#reporting-a-problem}

Se nada disto ajudar, comunique o erro através das *Issues* do projeto no GitHub (consulte o capítulo [Licença, privacidade e contacto](#license-privacy-and-contact)). São úteis:

- a versão indicada em **Ajuda** › **Acerca do Isolarium**,
- o que fez e o que aconteceu em vez disso,
- o texto da mensagem de erro (botão **Copiar**).

> **Nota:** As mensagens de erro e os registos podem conter nomes de utilizadores, computadores ou pastas. Verifique o texto antes de o publicar e substitua os dados pessoais. Para capturas de ecrã, pode iniciar o Isolarium com `--screenshot`; nesse caso, o próprio programa substitui esses dados por marcadores de posição.
