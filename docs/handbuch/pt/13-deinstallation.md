# Desinstalação e pasta de dados {#uninstalling-and-the-data-folder}

## Desinstalar o Isolarium {#uninstalling-isolarium}

Se instalou o Isolarium com a configuração, remova-o como qualquer outro programa:

1. Abra **Definições** › **Aplicações** › **Aplicações instaladas**.
2. Junto de **Isolarium**, clique nos três pontos e escolha **Desinstalar**.

![A desinstalação pergunta se os dados do Isolarium também devem ser eliminados.](../images/en/18-deinstallation.png){width=13cm}

Os seus dados na pasta de dados são mantidos, a não ser que selecione **Eliminar também os dados do Isolarium** e confirme uma segunda vez.

> **Nota:** Mesmo nesse caso, a desinstalação **nunca** elimina discos rígidos virtuais nem ficheiros de VMs (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) e não altera nada no Hyper-V. As suas VMs, pontos de verificação, comutadores e imagens do sistema ficam como estão. A pertença ao grupo «Administradores do Hyper-V» também se mantém.

Para remover a versão portátil (ZIP), elimine a respetiva pasta – e, se pretender, a pasta de dados.

## A pasta de dados {#the-data-folder}

O Isolarium guarda tudo o que definir na pasta

`%LOCALAPPDATA%\Isolarium`

Para a abrir, introduza esta linha na barra de endereço do Explorador de Ficheiros. Nela encontram-se:

| Ficheiro ou pasta | Conteúdo |
|---|---|
| `Sandbox\Profile` | os seus perfis de sandbox como ficheiros `.wsb` |
| `einstellungen.json` | o idioma escolhido |
| `systemabbilder.json` | a lista das imagens do sistema na descrição geral (as imagens propriamente ditas ficam onde as criou) |
| `systemabbild.json`, `uebernahme.json` | as definições utilizadas por último nas caixas de diálogo |
| `Logs` | registos para a resolução de problemas |

Os ficheiros temporários ficam em `%TEMP%\Isolarium`. Os ficheiros do programa instalado ficam separadamente em `%LOCALAPPDATA%\Programs\Isolarium`.

> **Dica:** Elimine a pasta de dados se pretender repor o Isolarium no estado inicial. Antes, faça uma cópia de segurança da pasta `Sandbox\Profile` se pretender manter os seus perfis.
