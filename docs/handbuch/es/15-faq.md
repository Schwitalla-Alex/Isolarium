# Preguntas frecuentes {#frequently-asked-questions}

**¿Cuesta algo Isolarium?**
No. Isolarium es software libre bajo la licencia Apache 2.0 y sigue siendo gratuito, sin publicidad y sin suscripción.

**¿Funciona Isolarium en Windows 11 Home?**
No. Windows 11 Home no incluye Hyper-V ni el Espacio aislado de Windows. Isolarium se puede instalar, pero allí no puede administrar nada.

**¿Necesito derechos de administrador?**
Para la instalación «Solo para mí», no; la instalación «Para todos los usuarios» los pide una vez. Para trabajar con VM necesitas derechos de administrador o pertenecer al grupo «Administradores de Hyper-V» (recomendado). El espacio aislado funciona sin ninguna de las dos cosas.

**¿Modifica Isolarium mis VM existentes?**
Solo si se lo indicas expresamente, por ejemplo con **Iniciar**, **Aplicar punto de control** o **Eliminar**. Antes de cada paso que elimine o sobrescriba algo, Isolarium te lo pregunta.

**¿Puedo seguir usando el Administrador de Hyper-V?**
Sí. Isolarium trabaja con las mismas VM que el Administrador de Hyper-V. Los cambios hechos en uno de los dos programas se ven en el otro tras la siguiente actualización.

**¿Qué diferencia hay entre una VM y el espacio aislado?**
Una VM es un equipo permanente: lo que instalas en ella se conserva. Puede tener cualquier sistema operativo. El espacio aislado es siempre un Windows nuevo que desaparece sin dejar rastro al detenerlo: ideal para cosas puntuales y arriesgadas.

**¿Se conservan mis archivos del espacio aislado?**
Solo si los guardas en una carpeta compartida **con acceso de escritura**. Todo lo demás desaparece al detener el espacio aislado.

**¿Puedo iniciar dos espacios aislados a la vez?**
No, Windows solo permite un espacio aislado al mismo tiempo.

**¿Dónde guarda Isolarium mi configuración?**
En la carpeta `%LOCALAPPDATA%\Isolarium`. Consulta el capítulo [Desinstalación y carpeta de datos](#uninstalling-and-the-data-folder).

**¿Puedo llevar Isolarium en una memoria USB?**
La versión portátil (ZIP) funciona sin instalación. Pero la configuración siempre se guarda en el perfil de usuario del equipo correspondiente.

**¿Envía Isolarium datos a internet?**
No. Isolarium no contiene telemetría. Solo se conecta a internet cuando tú inicias algo, por ejemplo **Informar de un error de traducción** (abre el navegador) o la instalación de Disk2vhd o qemu-img con winget.

**¿Está Isolarium disponible en español?**
Sí: Isolarium está disponible en 25 idiomas, entre ellos el español (traducción automática) y el inglés (revisado a mano). Puedes cambiar el idioma abajo a la derecha, en la barra de estado (consulta el capítulo [Idiomas](#languages)).
