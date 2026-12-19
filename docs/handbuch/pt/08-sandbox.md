# Sandbox do Windows {#windows-sandbox}

O Sandbox do Windows é um Windows novo e vazio numa janela. Tudo o que fizer nele desaparece quando é parado – programas, ficheiros, definições. Por isso, é adequado para abrir um ficheiro de uma origem desconhecida ou experimentar um programa sem alterar o seu próprio Windows.

No Isolarium, cria para isso **perfis de sandbox**. Um perfil define que pastas do seu computador a sandbox pode ver, se pode aceder à Internet e quanta memória recebe. Os perfis são guardados como ficheiro `.wsb` e também podem ser iniciados com um duplo clique no Explorador de Ficheiros.

![Um perfil de sandbox selecionado na descrição geral com os respetivos detalhes.](../images/en/06-sandbox-details.png)

1. **Iniciar** – verifica o perfil e inicia a sandbox.
2. **Editar** (Edit) – abre o perfil para o alterar (o mesmo acontece com um duplo clique no perfil).

Os detalhes à direita mostram as pastas partilhadas, o acesso à Internet, a memória, os dispositivos ativados, um eventual comando de início de sessão e a localização do ficheiro do perfil.

## Criar e editar um perfil {#creating-and-editing-a-profile}

Escolha **Novo** › **Sandbox** › **Novo perfil …** ou selecione um perfil existente e clique em **Editar**.

![Um perfil de sandbox com duas pastas partilhadas.](../images/en/07-sandbox-profil.png){width=13cm}

**Nome do perfil** – com este nome, o perfil aparece na descrição geral.

**Pastas partilhadas** – pastas do seu computador que aparecem no ambiente de trabalho da sandbox:

1. **Adicionar pasta …** (Add folder …) partilha uma pasta.
2. **Adicionar unidade …** (Add drive …) partilha uma unidade inteira, incluindo uma unidade USB ou uma unidade de rede. As unidades de rede são ligadas através do respetivo caminho no servidor.
3. **Acesso de escrita** (Write access) – as novas pastas partilhadas são sempre **só de leitura**: os programas na sandbox podem abrir os ficheiros, mas não os podem alterar nem eliminar. Selecione esta opção apenas onde a sandbox tiver realmente de escrever, por exemplo numa pasta para guardar resultados. O Isolarium assinala cada pasta partilhada com acesso de escrita.

Com o ícone da reciclagem, remove uma pasta partilhada. Os ficheiros no seu computador não são alterados.

**Definições** – **Acesso à Internet** (a sandbox pode aceder à Internet e à rede; não é necessário para as pastas partilhadas) e **Memória (MB)**.

**Avançadas** – expande mais definições:

![As definições avançadas de um perfil de sandbox.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Definição | Significado | Predefinição |
|---|---|---|
| **Área de transferência** | copiar e colar entre o seu computador e a sandbox | ativado |
| **Impressora** | as impressoras do seu computador na sandbox | desativado |
| **Microfone**, **Câmara** | os programas na sandbox podem utilizá-los | desativado |
| **Placa gráfica (vGPU)** | mais rápido, mas menos isolado | desativado |
| **Comando após o início de sessão** | um programa que é executado automaticamente após o arranque. O ficheiro tem de estar numa pasta partilhada e ser indicado com o respetivo caminho *na sandbox*. Se ficar vazio, a primeira pasta partilhada abre-se no Explorador de Ficheiros. | vazio |

Na parte inferior da caixa de diálogo encontra-se o **Resultado da verificação** (número 2 na imagem: **Verificar novamente** (Check again)). Com **Guardar**, guarda o perfil; com **Guardar e iniciar**, inicia logo a sandbox.

## A verificação antes do arranque {#the-check-before-starting}

O Isolarium verifica um perfil a cada alteração, quando uma unidade é ligada ou removida e a cada dez segundos – sem que a janela fique bloqueada.

- As verificações marcadas com **Erro** impedem o arranque, por exemplo uma pasta partilhada que já não existe, uma unidade de rede desligada, um servidor inacessível, mais memória do que a instalada ou uma definição bloqueada por uma política de grupo. Cada mensagem indica como resolver o erro.
- As verificações marcadas com **Aviso** permitem o arranque após uma confirmação, por exemplo no caso de acesso de escrita a uma pasta partilhada, a uma unidade de rede ou a uma unidade USB.

## Enquanto a sandbox está em execução {#while-the-sandbox-is-running}

Só pode estar em execução **uma** sandbox de cada vez. A barra de estado do Isolarium mostra a sandbox em execução e disponibiliza **Parar** e **Abrir janela**.

> **Nota:** Fechar a janela da sandbox não para a sandbox – esta continua a ser executada em segundo plano e ocupa memória. Para a parar, escolha **Parar** na barra de estado ou **Desligar** na barra de ações. Todos os programas e alterações na sandbox perdem-se; as pastas partilhadas no seu computador são mantidas.

## Adicionar um perfil existente {#adding-an-existing-profile}

Se já tiver um ficheiro `.wsb` (por exemplo, da sua equipa), adicione-o com **Novo** › **Sandbox** › **Adicionar perfil existente (.wsb) …**.

![Um ficheiro .wsb existente é verificado antes de ser adicionado.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

O Isolarium verifica primeiro o ficheiro: formato, entradas desconhecidas, pastas partilhadas e comando de início de sessão. Preste especial atenção às pastas partilhadas com acesso de escrita e a um comando de início de sessão – ambos devem provir de uma origem fidedigna. Com **Adicionar**, o ficheiro é copiado sem alterações para a pasta de perfis do Isolarium; o original fica como está.

> **Dica:** Sem a nova versão do Sandbox do Windows (comando `wsb.exe`), o Isolarium inicia os perfis através de um ficheiro `.wsb`. Nesse caso, a sandbox só pode ser parada através da sua própria janela. Um Windows 11 atual inclui a nova versão.
