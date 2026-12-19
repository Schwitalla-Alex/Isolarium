# Perguntas frequentes {#frequently-asked-questions}

**O Isolarium custa alguma coisa?**
Não. O Isolarium é software livre ao abrigo da Apache License 2.0 e continuará a ser gratuito – sem publicidade e sem subscrição.

**O Isolarium funciona no Windows 11 Home?**
Não. O Windows 11 Home não inclui o Hyper-V nem o Sandbox do Windows. É possível instalar o Isolarium, mas nessa edição não tem nada para gerir.

**Preciso de direitos de administrador?**
Para a instalação «Apenas para mim», não; a instalação «Para todos os utilizadores» pede-os uma vez. Para trabalhar com VMs, precisa de direitos de administrador ou de pertencer ao grupo «Administradores do Hyper-V» (recomendado). A sandbox funciona sem nenhum dos dois.

**O Isolarium altera as minhas VMs existentes?**
Só se o indicar expressamente, por exemplo com **Iniciar**, **Aplicar o ponto de verificação** ou **Eliminar**. Antes de qualquer passo que elimine ou substitua algo, o Isolarium pede confirmação.

**Posso continuar a utilizar o Gestor de Hyper-V?**
Sim. O Isolarium trabalha com as mesmas VMs que o Gestor de Hyper-V. As alterações feitas num dos dois programas ficam visíveis no outro após a atualização seguinte.

**Qual é a diferença entre uma VM e a sandbox?**
Uma VM é um computador permanente: o que instalar nela é mantido. Pode ter qualquer sistema operativo. A sandbox é sempre um Windows novo que desaparece sem deixar rasto quando é parada – ideal para tarefas pontuais e arriscadas.

**Os meus ficheiros da sandbox são mantidos?**
Só se os guardar numa pasta partilhada **com acesso de escrita**. Tudo o resto desaparece quando a sandbox é parada.

**Posso iniciar duas sandboxes ao mesmo tempo?**
Não, o Windows só permite uma sandbox de cada vez.

**Onde guarda o Isolarium as minhas definições?**
Na pasta `%LOCALAPPDATA%\Isolarium`. Consulte o capítulo [Desinstalação e pasta de dados](#uninstalling-and-the-data-folder).

**Posso levar o Isolarium comigo numa pen USB?**
A versão portátil (ZIP) funciona sem instalação. No entanto, as definições ficam sempre no perfil de utilizador do respetivo computador.

**O Isolarium envia dados para a Internet?**
Não. O Isolarium não contém telemetria. Só acede à Internet quando inicia uma ação – por exemplo **Comunicar um erro de tradução** (abre o browser) ou a instalação do Disk2vhd ou do qemu-img com o winget.

**O Isolarium também está disponível em português?**
Sim. O Isolarium está disponível em 25 idiomas, incluindo o português (tradução automática) e o inglês (verificado manualmente). Pode mudar o idioma no canto inferior direito da barra de estado (consulte o capítulo [Idiomas](#languages)).
