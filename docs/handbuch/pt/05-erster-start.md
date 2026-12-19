# Primeiro arranque e permissões {#first-start-and-permissions}

Inicie o Isolarium a partir do menu Iniciar ou do atalho no ambiente de trabalho.

No Windows, o Hyper-V só pode ser controlado por dois grupos de utilizadores:

- pelos **administradores** – nesse caso, o Isolarium tem de ser executado «como administrador», e o Controlo de Conta de Utilizador pede confirmação em cada arranque, ou
- pelos membros do grupo **«Administradores do Hyper-V»** – nesse caso, o Isolarium inicia normalmente, sem pedido de confirmação.

O grupo é o caminho recomendado. A forma mais simples é adicionar a sua conta durante a configuração (opção na verificação do sistema, consulte o capítulo [Instalação](#installation)) e, em seguida, terminar sessão no Windows uma vez e voltar a iniciar sessão.

## A mensagem «Sem permissão para o Hyper-V» {#the-no-permission-for-hyper-v-message}

Se faltarem as permissões no arranque, o Isolarium mostra esta mensagem:

![Sem permissões para o Hyper-V, o Isolarium explica no arranque o que fazer.](../images/en/17-rechte-fenster.png){width=12cm}

Tem três opções:

- **Reiniciar como administrador** – o Isolarium reinicia com direitos de administrador; o Windows pede a sua autorização.
- **Continuar mesmo assim** – o Isolarium abre sem acesso ao Hyper-V. Pode utilizar na mesma os perfis de sandbox e as imagens do sistema; as VMs não são apresentadas.
- **Sair** – o Isolarium é fechado.

> **Recomendação:** Se o Isolarium estiver instalado apenas para a sua conta de utilizador (configuração «Apenas para mim» ou ZIP numa pasta própria), a mensagem recomenda o grupo em vez de direitos de administrador. O motivo: outros programas poderiam alterar a pasta do programa sem direitos de administrador – se o Isolarium fosse iniciado com direitos de administrador, essa alteração seria executada com todos os direitos. Neste caso, execute novamente a configuração e selecione aí a opção do grupo. Ou instale o Isolarium com a configuração **Para todos os utilizadores**: assim, apenas os administradores podem alterar os ficheiros do programa (consulte o capítulo [Instalação](#installation)).

> **Dica:** Se a sua conta acabou de ser adicionada ao grupo e a mensagem continua a aparecer, termine sessão no Windows uma vez e volte a iniciar sessão. Só então a pertença produz efeito.

Em computadores de empresa, normalmente é o departamento de TI que decide quem passa a ser membro do grupo.
