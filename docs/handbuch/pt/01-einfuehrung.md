# O que é o Isolarium? {#what-is-isolarium}

O Isolarium é um programa gratuito para o Windows 11 que permite utilizar comodamente duas funcionalidades integradas do Windows:

- **Hyper-V** – executa *máquinas virtuais* completas (abreviadamente VMs) no seu computador, ou seja, um segundo (terceiro, quarto …) computador numa janela. Uma VM é adequada para experimentar outro sistema operativo, para testar programas ou para um ambiente de trabalho isolado que se pretende manter.
- **Sandbox do Windows** – um ambiente Windows novo e vazio que desaparece sem deixar rasto quando é fechado. Ideal para abrir com segurança um ficheiro ou programa desconhecido.

Ambas as funcionalidades fazem parte do Windows, mas sem ferramentas auxiliares só podem ser utilizadas através da gestão do Hyper-V, algo confusa, ou de comandos do PowerShell. O Isolarium reúne tudo **numa só janela** e explica em cada passo o que acontece. **Não são necessários conhecimentos de PowerShell**.

O que o Isolarium faz:

- criar, iniciar, encerrar, ligar e eliminar máquinas virtuais,
- criar, aplicar e eliminar *pontos de verificação* (pontos de restauro) de uma VM,
- criar perfis para o Sandbox do Windows – com pastas partilhadas, acesso à Internet e outras definições,
- migrar VMs do **VirtualBox** ou do **VMware** e importar **exportações do Hyper-V** existentes,
- criar uma **imagem do sistema** do Windows em execução, que mais tarde continua a funcionar como VM.

> **Nota:** O Isolarium não altera as suas VMs, discos rígidos ou definições sem a sua confirmação expressa. Antes de qualquer passo que elimine ou substitua algo, o programa pede confirmação.

## Acerca deste manual {#about-this-manual}

Este manual descreve o Isolarium na versão indicada na capa. As imagens mostram a interface em inglês no tema claro (ainda não existem imagens em português); os números vermelhos nas imagens ajudam a associar os elementos às descrições no texto. Os nomes que começam por **TEST-** são exemplos; as suas próprias entradas têm outros nomes. Os dados pessoais nas imagens foram substituídos por marcadores de posição: «User» para o nome de utilizador e «PC01» para o nome do computador.

Convenções deste manual:

- A **negrito** estão os botões, as entradas de menu e os campos, tal como se chamam no Isolarium, por exemplo **Novo** › **Sandbox**.
- O carácter › separa os passos de um menu.
- O `tipo de letra monoespaçado` assinala nomes de ficheiros e pastas, bem como o texto a introduzir.
- As caixas com **Nota** ou **Dica** contêm informações complementares importantes.

Termos como *VHDX*, *ponto de verificação* ou *comutador* são explicados no [Glossário](#glossary), no final.
