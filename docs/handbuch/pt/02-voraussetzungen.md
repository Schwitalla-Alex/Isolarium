# Requisitos do sistema {#system-requirements}

| Requisito | Explicação |
|---|---|
| Windows 11 **Pro**, **Enterprise** ou **Education**, 64 bits | O Windows 11 **Home** não inclui o Hyper-V nem o Sandbox do Windows. É possível instalar o Isolarium nessa edição, mas só será útil depois de uma atualização da edição. |
| **Hyper-V** ativado | para máquinas virtuais, pontos de verificação, migração e importação |
| **Sandbox do Windows** ativado | para perfis de sandbox; de preferência a nova versão com o comando `wsb.exe`, incluída num Windows 11 atual |
| Direitos de administrador **ou** pertença ao grupo **«Administradores do Hyper-V»** | Recomenda-se o grupo: assim, o Isolarium inicia sem pedido do Controlo de Conta de Utilizador (consulte o capítulo [Primeiro arranque e permissões](#first-start-and-permissions)). |
| Memória e espaço em disco | Cada VM e cada sandbox precisa de memória própria (pelo menos 4 GB para o Windows 11 como sistema convidado) e de espaço para os seus discos rígidos virtuais. |

**Não** é necessário instalar o .NET – tudo o que o Isolarium precisa está incluído na transferência.

## Ativar o Hyper-V e o Sandbox do Windows {#turning-on-hyper-v-and-windows-sandbox}

A configuração do Isolarium mostra na verificação do sistema se o Hyper-V e o Sandbox do Windows já estão ativados (consulte o capítulo [Instalação](#installation)). Se faltar algo, ative-o da seguinte forma:

1. Abra o menu Iniciar e escreva **Ativar ou desativar funcionalidades do Windows**.
2. Selecione **Hyper-V** (com todos os subitens) e/ou **Sandbox do Windows**.
3. Clique em **OK** e reinicie o computador quando o Windows o solicitar.

> **Nota:** O Hyper-V precisa de uma função de virtualização do processador, que tem de estar ativada no BIOS ou UEFI do computador (na Intel «VT-x», na AMD «SVM» ou «AMD-V»). Na maioria dos computadores mais recentes já está ativa. Se o Windows não disponibilizar o Hyper-V, consulte o manual do computador ou o seu departamento de TI.

Em computadores de empresa, as políticas de grupo podem bloquear o Hyper-V ou o Sandbox do Windows. Nesse caso, o Isolarium mostra uma nota; só o seu departamento de TI pode alterar esta situação.
