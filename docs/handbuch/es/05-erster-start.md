# Primer inicio y permisos {#first-start-and-permissions}

Inicia Isolarium desde el menú Inicio o con el acceso directo del escritorio.

En Windows, Hyper-V solo lo pueden controlar dos grupos de usuarios:

- los **administradores**: en ese caso, Isolarium tiene que ejecutarse «como administrador» y el Control de cuentas de usuario pide confirmación en cada inicio, o
- los miembros del grupo **«Administradores de Hyper-V»**: en ese caso, Isolarium se inicia con normalidad, sin pedir confirmación.

El grupo es la opción recomendada. Lo más sencillo es agregar tu cuenta en el programa de instalación (casilla de la comprobación del sistema; consulta el capítulo [Instalación](#installation)) y después cerrar la sesión de Windows una vez y volver a iniciarla.

## Aviso «Sin permiso para Hyper-V» {#the-no-permission-for-hyper-v-message}

Si al iniciar faltan los permisos, Isolarium muestra este aviso:

![Sin permisos para Hyper-V, Isolarium explica al iniciarse lo que hay que hacer.](../images/en/17-rechte-fenster.png){width=12cm}

Tienes tres opciones:

- **Reiniciar como administrador**: Isolarium se vuelve a iniciar con derechos de administrador; Windows te pide tu consentimiento.
- **Continuar de todos modos**: Isolarium se abre sin acceso a Hyper-V. Puedes seguir usando los perfiles de espacio aislado y las imágenes del sistema; las VM no se muestran.
- **Salir**: Isolarium se cierra.

> **Recomendación:** Si Isolarium está instalado solo para tu cuenta de usuario (programa de instalación «Solo para mí» o ZIP en una carpeta propia), el aviso recomienda el grupo en lugar de los derechos de administrador. El motivo: otros programas podrían modificar la carpeta del programa sin derechos de administrador; si Isolarium se iniciara con derechos de administrador, esa modificación se ejecutaría con todos los derechos. En ese caso, vuelve a ejecutar el programa de instalación y marca allí la casilla del grupo. O instala Isolarium con el programa de instalación **Para todos los usuarios**: así, solo los administradores pueden modificar los archivos del programa (consulta el capítulo [Instalación](#installation)).

> **Consejo:** Si te acaban de agregar al grupo y el aviso sigue apareciendo, cierra la sesión de Windows una vez y vuelve a iniciarla. Solo entonces surte efecto la pertenencia.

En los equipos de empresa, normalmente es el departamento de TI quien decide quién pertenece al grupo.
