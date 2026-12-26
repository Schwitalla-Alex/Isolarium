# Instalação {#installation}

O Isolarium está disponível em duas formas. Ambas se encontram na página de versões do projeto:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Ficheiro | Para quê |
|---|---|
| `Isolarium-<version>-Setup.exe` (também como `Isolarium-Setup.exe`) | **Programa de instalação (recomendado).** Um único ficheiro; instala o Isolarium apenas para a sua conta de utilizador ou para todos os utilizadores do computador. |
| `Isolarium-<version>-win-x64.zip` | **Sem instalação (portátil).** Extrair e iniciar. |

Em vez de `<version>`, o nome do ficheiro contém o número da versão, por exemplo `0.3.0`.

## Verificar a transferência (recomendado) {#verifying-the-download-recommended}

Junto de cada ficheiro, a página de versões indica uma *soma de verificação* (SHA-256). Com ela, pode confirmar que o ficheiro chegou completo e inalterado:

1. Abra a pasta com o ficheiro transferido no Explorador de Ficheiros.
2. Clique com o botão direito do rato numa área vazia da pasta e escolha **Abrir no Terminal**.
3. Escreva o seguinte comando (com o nome do seu ficheiro) e prima Enter:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Compare a longa sequência de carateres apresentada (o *hash*) com o valor na página de versões ou no ficheiro `….sha256`. Se ambos coincidirem, está tudo em ordem.

## Programa de instalação (configuração) {#installer-setup}

A própria configuração é executada sem direitos de administrador. Não altera máquinas virtuais, discos rígidos, pontos de verificação nem comutadores.

![A configuração começa com as boas-vindas e a escolha do idioma.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Boas-vindas:** Execute `Isolarium-<version>-Setup.exe`. A configuração utiliza o idioma do seu Windows. Em **Idioma**, pode escolher outro; numa nova instalação, este aplica-se também ao Isolarium. Clique em **Seguinte**.
2. **Verificação do sistema:** A configuração mostra o que está disponível no seu computador: edição do Windows, Hyper-V, Sandbox do Windows e a pertença ao grupo «Administradores do Hyper-V». A verificação não altera nada, e a instalação é sempre possível.

   ![A verificação do sistema mostra se o Hyper-V e o Sandbox do Windows estão disponíveis.](../images/en/16-setup-systempruefung.png){width=13cm}

   Se a sua conta ainda não pertencer ao grupo, a configuração disponibiliza a opção **Adicionar a minha conta ao grupo «Administradores do Hyper-V»**. Se a selecionar, o Controlo de Conta de Utilizador pede confirmação uma vez após a instalação. A pertença só produz efeito depois de terminar sessão no Windows e voltar a iniciar sessão.
3. **Tipo de instalação e pasta:** Escolha para quem o Isolarium é instalado (ver abaixo).

   ![Nesta página escolhe «Apenas para mim» ou «Para todos os utilizadores».](../images/en/20-setup-installationsart.png){width=13cm}

4. **Opções:** Escolha se são criados atalhos no menu Iniciar e no ambiente de trabalho. O resumo mostra tudo mais uma vez. Clique em **Instalar**.
5. **Concluído:** Após alguns segundos, o Isolarium está instalado e aparece em **Definições** › **Aplicações** › **Aplicações instaladas**. Com **Concluir**, fecha a configuração.

### Apenas para mim ou para todos os utilizadores? {#just-for-me-or-for-all-users}

| Tipo de instalação | Pasta | O que significa |
|-----|------------|--------|
| **Apenas para mim** (pré-selecionado) | `%LOCALAPPDATA%\Programs\Isolarium` (no seu perfil de utilizador, pode ser alterada) | Não são necessários direitos de administrador. O Isolarium fica disponível apenas para a sua conta de utilizador. |
| **Para todos os utilizadores** | `C:\Program Files\Isolarium` (fixa) | O Isolarium fica disponível para todas as contas de utilizador do computador. Apenas os administradores podem alterar os ficheiros do programa. O Windows pede uma vez direitos de administrador durante a instalação. |

**Para todos os utilizadores** é a opção mais segura se o Isolarium tiver de ser executado ocasionalmente com direitos de administrador: uma pasta no seu perfil de utilizador poderia ser alterada também por outros programas sem direitos de administrador (consulte o capítulo [Primeiro arranque e permissões](#first-start-and-permissions)).

Com **Para todos os utilizadores** (e ao adicionar a conta ao grupo), o pedido do Controlo de Conta de Utilizador indica o programa **Windows PowerShell** da Microsoft. É intencional: o Windows PowerShell copia primeiro a configuração para uma pasta que apenas os administradores podem alterar e só a inicia com direitos de administrador a partir daí. Assim, nenhum ficheiro da sua pasta Transferências pode ser carregado com direitos de administrador. Antes disso, verifica se a cópia corresponde exatamente à configuração que iniciou; se o ficheiro tiver sido alterado entretanto, termina sem instalar nada. O resumo antes de **Instalar** chama a atenção para este pedido.

Se o Isolarium já estiver instalado **apenas para si** e escolher **Para todos os utilizadores**, a configuração propõe remover a instalação anterior. As suas definições e perfis de sandbox são mantidos. Se mantiver ambas, a sua própria instalação chama-se «Isolarium (apenas para mim)» no menu Iniciar.

## Atualizar para uma nova versão {#updating-to-a-new-version}

Transfira a configuração da nova versão e execute-a. Esta deteta a instalação existente, incluindo o tipo de instalação, e substitui os ficheiros do programa na mesma pasta. **As suas definições e perfis de sandbox são mantidos.**

A configuração extrai primeiro a nova versão por completo e só depois troca os ficheiros. Se algo correr mal, a versão anterior volta a estar disponível sem alterações.

Feche o Isolarium antes. Se o Isolarium ainda estiver em execução – mesmo noutra conta de utilizador com sessão iniciada –, a configuração não altera nada e indica o motivo.

## Versão portátil (ZIP) {#portable-version-zip}

1. Transfira `Isolarium-<version>-win-x64.zip` e verifique a soma de verificação como descrito acima.
2. Clique com o botão direito do rato no ficheiro ZIP e escolha **Extrair Tudo …**. Escolha uma pasta, por exemplo `C:\Tools\Isolarium`.
3. Na pasta extraída, inicie `Isolarium.exe`. Não inicie o programa diretamente a partir do ficheiro ZIP.

A configuração e o ZIP utilizam a mesma pasta de dados. Assim, pode mudar de uma versão para a outra a qualquer momento sem perder definições.

## Aviso «O Windows protegeu o seu PC» {#warning-windows-protected-your-pc}

O Isolarium e a configuração não têm assinatura digital. Por isso, no primeiro arranque, o Windows pode mostrar a mensagem azul **O Windows protegeu o seu PC** (SmartScreen). Nesse caso, clique em **Mais informações** e depois em **Executar mesmo assim** – mas apenas se a soma de verificação do ficheiro coincidir com a da página de versões.

## Instalação silenciosa (para administradores) {#silent-installation-for-administrators}

Para a distribuição de software e para scripts, a configuração também instala sem qualquer janela. O resultado é indicado no código de saída.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language pt] [--log C:\Caminho\setup.log]
```

| Opção | Efeito |
|---|---|
| `--silent` | Instala ou atualiza sem janela. Sem outras opções: apenas para a conta que executa o comando. |
| `--all-users` | Para todos os utilizadores, em `C:\Program Files\Isolarium`. Para isso, o comando já tem de ser executado com direitos de administrador (por exemplo, como SYSTEM na distribuição de software); sem janela, não há pedido do Controlo de Conta de Utilizador. |
| `--no-start-menu-shortcut` | Nenhum atalho no menu Iniciar. |
| `--no-desktop-shortcut` | Nenhum atalho no ambiente de trabalho. |
| `--language <código>` | Idioma do registo e dos atalhos, por exemplo `de` ou `en`. Se a conta que executa o comando ainda não tiver definições, o Isolarium também inicia aí neste idioma. Sem a opção, aplica-se o idioma do Windows. |
| `--log <ficheiro>` | Escreve o resultado e a mensagem neste ficheiro. |

A desinstalação também pode ser feita de forma silenciosa, com o programa de desinstalação na pasta do programa:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Caminho\desinstalacao.log]
```

Sem `--all-users`, o comando remove a instalação «apenas para mim» da conta que o executa. A desinstalação silenciosa nunca elimina os dados dos utilizadores.

**Códigos de saída:**

| Código | Significado |
|---|---|
| `0` | Concluído com êxito. |
| `10` | O Isolarium ainda está em execução (na conta que executa o comando). Nada foi alterado. |
| `11` | O Isolarium ainda está em execução noutra conta de utilizador com sessão iniciada. Nada foi alterado. |
| `12` | Nenhuma instalação encontrada (desinstalação). |
| `13` | Pacote de instalação em falta ou danificado – por exemplo, foi iniciado o programa de desinstalação em vez da configuração. |
| `14` | Sem acesso de escrita à pasta de instalação. |
| `15` | A pasta de instalação não pode ser utilizada (por exemplo, uma pasta alheia que não está vazia). |
| `16` | O ficheiro de instalação foi alterado durante o pedido do Controlo de Conta de Utilizador; por motivos de segurança, nada foi instalado (apenas com janela). |
| `87` | Opções desconhecidas ou inválidas. |
| `740` | «Para todos os utilizadores» sem direitos de administrador. |
| `1223` | O pedido do Controlo de Conta de Utilizador foi recusado (apenas com janela). |
| `1603` | Outro erro; detalhes no registo (`--log`). |
| `1618` | Já está em execução outra configuração do Isolarium. |

> **Segurança:** Inicie a instalação silenciosa para todos os utilizadores apenas a partir de uma pasta que só os administradores podem alterar – não a partir da pasta Transferências de um utilizador. Caso contrário, uma DLL alheia colocada aí poderia ser carregada com direitos de administrador. As ferramentas de distribuição de software executadas como SYSTEM normalmente já cumprem este requisito.
