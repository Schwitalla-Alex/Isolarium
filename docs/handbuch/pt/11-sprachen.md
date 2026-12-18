# Idiomas {#languages}

O Isolarium está disponível em 25 idiomas. O **alemão** é o idioma original e o **inglês** foi verificado manualmente. Todos os outros idiomas foram **traduzidos automaticamente** (com um glossário por idioma e uma verificação visual das caixas de diálogo), mas não foram revistos por falantes nativos.

| Código | Idioma | Nome próprio | Direção da escrita | Tradução |
|---|---|---|---|---|
| de | Alemão | Deutsch | esquerda → direita | original |
| en | Inglês | English | esquerda → direita | verificada manualmente |
| fr | Francês | Français | esquerda → direita | automática |
| es | Espanhol | Español | esquerda → direita | automática |
| it | Italiano | Italiano | esquerda → direita | automática |
| pt | Português (Portugal) | Português | esquerda → direita | automática |
| nl | Neerlandês | Nederlands | esquerda → direita | automática |
| pl | Polaco | Polski | esquerda → direita | automática |
| sv | Sueco | Svenska | esquerda → direita | automática |
| da | Dinamarquês | Dansk | esquerda → direita | automática |
| nb | Norueguês (Bokmål) | Norsk bokmål | esquerda → direita | automática |
| fi | Finlandês | Suomi | esquerda → direita | automática |
| cs | Checo | Čeština | esquerda → direita | automática |
| sk | Eslovaco | Slovenčina | esquerda → direita | automática |
| hu | Húngaro | Magyar | esquerda → direita | automática |
| ro | Romeno | Română | esquerda → direita | automática |
| el | Grego | Ελληνικά | esquerda → direita | automática |
| bg | Búlgaro | Български | esquerda → direita | automática |
| hr | Croata | Hrvatski | esquerda → direita | automática |
| sl | Esloveno | Slovenščina | esquerda → direita | automática |
| uk | Ucraniano | Українська | esquerda → direita | automática |
| ru | Russo | Русский | esquerda → direita | automática |
| ar | Árabe | العربية | direita → esquerda | automática |
| zh | Chinês (simplificado) | [中文（简体）]{lang=zh} | esquerda → direita | automática |
| ja | Japonês | [日本語]{lang=ja} | esquerda → direita | automática |

## Idioma no primeiro arranque {#language-at-the-first-start}

No primeiro arranque, o Isolarium segue o idioma de apresentação do Windows. Para uma variante regional, aplica-se o próprio idioma – um Windows austríaco ou suíço mostra, portanto, alemão. Se o Isolarium não suportar o idioma do Windows, a interface aparece em inglês. O mesmo se aplica ao chinês tradicional (Taiwan, Hong Kong).

## Mudar o idioma {#changing-the-language}

No canto inferior direito da barra de estado encontra-se o botão com o globo e o idioma atual. Um clique abre a lista de todos os idiomas, cada um com o seu nome próprio.

![A seleção do idioma no canto inferior direito da barra de estado.](../images/en/13-sprachmenue.png)

A interface muda **imediatamente**, sem reiniciar. A primeira entrada, **Como o sistema**, volta a seguir o idioma do Windows. O Isolarium guarda a sua escolha no ficheiro `einstellungen.json` na pasta de dados `%LOCALAPPDATA%\Isolarium`.

## Árabe: escrita da direita para a esquerda {#arabic-right-to-left-writing}

Em árabe, toda a janela é espelhada: os menus, os botões e a lista começam à direita. Os caminhos, comandos, nomes de ficheiros, tamanhos e números mantêm, no entanto, a sua ordem da esquerda para a direita e os algarismos latinos.

![A descrição geral em árabe – a janela está espelhada.](../images/alle/19-uebersicht-arabisch.png)

## Idioma da configuração {#language-of-the-setup}

A configuração inicia no idioma do Windows; na primeira página, pode escolher outro. Numa **nova instalação**, o Isolarium adota esse idioma, caso o tenha alterado. Numa atualização, o idioma definido no Isolarium mantém-se. A desinstalação aparece no idioma definido no Isolarium.

## Comunicar erros de tradução {#reporting-translation-errors}

Comunique erros e formulações pouco naturais numa tradução através de **Ajuda** › **Comunicar um erro de tradução** ou através da nota na parte inferior do menu de idiomas. O Isolarium abre então no browser um formulário preparado no GitHub, com o idioma e a versão já preenchidos. Para o enviar, precisa de uma conta gratuita do GitHub. As correções são muito bem-vindas!
