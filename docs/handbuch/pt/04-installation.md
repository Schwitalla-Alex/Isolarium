# Instalação {#installation}

O Isolarium está disponível em duas formas. Ambas se encontram na página de versões do projeto:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Ficheiro | Para quê |
|---|---|
| `Isolarium-<version>-Setup.exe` (também como `Isolarium-Setup.exe`) | **Programa de instalação (recomendado).** Um único ficheiro; instala o Isolarium para a sua conta de utilizador. |
| `Isolarium-<version>-win-x64.zip` | **Sem instalação (portátil).** Extrair e iniciar. |

Em vez de `<version>`, o nome do ficheiro contém o número da versão, por exemplo `0.2.4`.

## Verificar a transferência (recomendado) {#verifying-the-download-recommended}

Junto de cada ficheiro, a página de versões indica uma *soma de verificação* (SHA-256). Com ela, pode confirmar que o ficheiro chegou completo e inalterado:

1. Abra a pasta com o ficheiro transferido no Explorador de Ficheiros.
2. Clique com o botão direito do rato numa área vazia da pasta e escolha **Abrir no Terminal**.
3. Escreva o seguinte comando (com o nome do seu ficheiro) e prima Enter:

   ```
   Get-FileHash .\Isolarium-0.2.4-Setup.exe -Algorithm SHA256
   ```

4. Compare a longa sequência de carateres apresentada (o *hash*) com o valor na página de versões ou no ficheiro `….sha256`. Se ambos coincidirem, está tudo em ordem.

## Programa de instalação (configuração) {#installer-setup}

A configuração **não precisa de direitos de administrador**: o Isolarium é instalado apenas para a sua conta de utilizador. Não altera máquinas virtuais, discos rígidos, pontos de verificação nem comutadores.

![A configuração começa com as boas-vindas e a escolha do idioma.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Boas-vindas:** Execute `Isolarium-<version>-Setup.exe`. A configuração utiliza o idioma do seu Windows. Em **Idioma**, pode escolher outro; numa nova instalação, este aplica-se também ao Isolarium. Clique em **Seguinte**.
2. **Verificação do sistema:** A configuração mostra o que está disponível no seu computador: edição do Windows, Hyper-V, Sandbox do Windows e a pertença ao grupo «Administradores do Hyper-V». A verificação não altera nada, e a instalação é sempre possível.

   ![A verificação do sistema mostra se o Hyper-V e o Sandbox do Windows estão disponíveis.](../images/en/16-setup-systempruefung.png){width=13cm}

   Se a sua conta ainda não pertencer ao grupo, a configuração disponibiliza a opção **Adicionar a minha conta ao grupo «Administradores do Hyper-V»**. Se a selecionar, o Controlo de Conta de Utilizador pede confirmação uma vez após a instalação. A pertença só produz efeito depois de terminar sessão no Windows e voltar a iniciar sessão.
3. **Pasta de instalação:** A predefinição é `%LOCALAPPDATA%\Programs\Isolarium` (uma pasta no seu perfil de utilizador). O melhor é mantê-la.
4. **Opções:** Escolha se são criados atalhos no menu Iniciar e no ambiente de trabalho. O resumo mostra tudo mais uma vez. Clique em **Instalar**.
5. **Concluído:** Após alguns segundos, o Isolarium está instalado e aparece em **Definições** › **Aplicações** › **Aplicações instaladas**. Com **Concluir**, fecha a configuração.

## Atualizar para uma nova versão {#updating-to-a-new-version}

Transfira a configuração da nova versão e execute-a. Esta deteta a instalação existente e substitui os ficheiros do programa. **As suas definições e perfis de sandbox são mantidos.** Feche o Isolarium antes – a configuração avisa se ainda estiver em execução.

## Versão portátil (ZIP) {#portable-version-zip}

1. Transfira `Isolarium-<version>-win-x64.zip` e verifique a soma de verificação como descrito acima.
2. Clique com o botão direito do rato no ficheiro ZIP e escolha **Extrair Tudo …**. Escolha uma pasta, por exemplo `C:\Tools\Isolarium`.
3. Na pasta extraída, inicie `Isolarium.exe`. Não inicie o programa diretamente a partir do ficheiro ZIP.

A configuração e o ZIP utilizam a mesma pasta de dados. Assim, pode mudar de uma versão para a outra a qualquer momento sem perder definições.

## Aviso «O Windows protegeu o seu PC» {#warning-windows-protected-your-pc}

O Isolarium e a configuração não têm assinatura digital. Por isso, no primeiro arranque, o Windows pode mostrar a mensagem azul **O Windows protegeu o seu PC** (SmartScreen). Nesse caso, clique em **Mais informações** e depois em **Executar mesmo assim** – mas apenas se a soma de verificação do ficheiro coincidir com a da página de versões.
