# Espacio aislado de Windows {#windows-sandbox}

El Espacio aislado de Windows es un Windows nuevo y vacío dentro de una ventana. Todo lo que hagas en él desaparece al detenerlo: programas, archivos, configuración. Por eso sirve para abrir un archivo de origen desconocido o probar un programa sin modificar tu propio Windows.

Para ello, en Isolarium creas **perfiles de espacio aislado**. Un perfil determina qué carpetas de tu equipo puede ver el espacio aislado, si puede acceder a internet y cuánta memoria recibe. Los perfiles se guardan como archivo `.wsb` y también se pueden iniciar haciendo doble clic en ellos en el Explorador de archivos.

![Un perfil de espacio aislado seleccionado en la vista Información general, con sus detalles.](../images/en/06-sandbox-details.png)

1. **Iniciar** (Start): comprueba el perfil e inicia el espacio aislado.
2. **Editar** (Edit): abre el perfil para modificarlo (igual que hacer doble clic en el perfil).

Los detalles de la derecha muestran las carpetas compartidas, el acceso a internet, la memoria, los dispositivos activados, un posible comando de inicio de sesión y la ubicación del archivo de perfil.

## Crear y editar un perfil {#creating-and-editing-a-profile}

Elige **Nuevo** › **Espacio aislado** › **Nuevo perfil …**, o selecciona un perfil existente y haz clic en **Editar**.

![Un perfil de espacio aislado con dos carpetas compartidas.](../images/en/07-sandbox-profil.png){width=13cm}

**Nombre del perfil**: con este nombre aparece el perfil en la vista Información general.

**Carpetas compartidas**: carpetas de tu equipo que aparecen en el escritorio del espacio aislado:

1. **Agregar carpeta …** (Add folder …) comparte una carpeta.
2. **Agregar unidad …** (Add drive …) comparte una unidad completa, también una unidad USB o una unidad de red. Las unidades de red se conectan mediante su ruta de servidor.
3. **Acceso de escritura** (Write access): las carpetas compartidas nuevas son siempre de **solo lectura**: los programas del espacio aislado pueden abrir los archivos, pero no modificarlos ni eliminarlos. Marca la casilla solo donde el espacio aislado realmente tenga que escribir, por ejemplo en una carpeta para guardar resultados. Isolarium avisa de cada carpeta compartida con acceso de escritura.

Con el icono de la papelera quitas una carpeta compartida. Los archivos de tu equipo no cambian.

**Configuración**: **Acceso a internet** (el espacio aislado puede acceder a internet y a la red; para las carpetas compartidas no es necesario) y **Memoria (MB)**.

**Avanzado** (Advanced): despliega más opciones:

![La configuración avanzada de un perfil de espacio aislado.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Opción | Significado | Valor predeterminado |
|---|---|---|
| **Portapapeles** | copiar y pegar entre tu equipo y el espacio aislado | activado |
| **Impresora** | las impresoras de tu equipo en el espacio aislado | desactivado |
| **Micrófono**, **Cámara** | los programas del espacio aislado pueden usarlos | desactivado |
| **Tarjeta gráfica (vGPU)** | más rápido, pero menos aislado | desactivado |
| **Comando de inicio de sesión** | un programa que se ejecuta automáticamente después del inicio. El archivo tiene que estar en una carpeta compartida e indicarse con su ruta *dentro del espacio aislado*. Si se deja vacío, se abre la primera carpeta compartida en el Explorador de archivos. | vacío |

En la parte inferior del cuadro de diálogo aparece el **Resultado de la comprobación** (número 2 en la imagen: **Volver a comprobar** (Check again)). Con **Guardar** guardas el perfil; con **Guardar e iniciar** inicias el espacio aislado al momento.

## La comprobación antes del inicio {#the-check-before-starting}

Isolarium comprueba un perfil con cada cambio, al conectar o quitar una unidad y cada diez segundos, sin que la ventana se bloquee.

- Los avisos de tipo **Error** impiden el inicio, por ejemplo una carpeta compartida que ya no existe, una unidad de red desconectada, un servidor inaccesible, más memoria de la instalada o una opción bloqueada por una directiva de grupo. Cada mensaje indica cómo corregir el error.
- Los avisos de tipo **Advertencia** permiten el inicio después de una pregunta, por ejemplo con acceso de escritura a una carpeta compartida, a una unidad de red o a una unidad USB.

## Mientras el espacio aislado está en ejecución {#while-the-sandbox-is-running}

Solo puede ejecutarse **un** espacio aislado a la vez. La barra de estado de Isolarium muestra el espacio aislado en ejecución y ofrece **Detener** y **Abrir ventana**.

> **Nota:** Cerrar la ventana del espacio aislado no lo detiene: sigue en ejecución en segundo plano y consume memoria. Para detenerlo, elige **Detener** en la barra de estado o **Desactivar** en la barra de herramientas. Todos los programas y cambios del espacio aislado se pierden; las carpetas compartidas de tu equipo se conservan.

## Agregar un perfil existente {#adding-an-existing-profile}

Si ya tienes un archivo `.wsb` (por ejemplo, de un compañero), agrégalo con **Nuevo** › **Espacio aislado** › **Agregar perfil existente (.wsb) …**.

![Un archivo .wsb existente se comprueba antes de agregarlo.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium comprueba antes el archivo: formato, entradas desconocidas, carpetas compartidas y comando de inicio de sesión. Fíjate especialmente en las carpetas compartidas con acceso de escritura y en el comando de inicio de sesión: ambos deberían proceder de una fuente de confianza. Con **Agregar**, el archivo se copia sin cambios en la carpeta de perfiles de Isolarium; el original se queda como está.

> **Consejo:** Sin la versión nueva del Espacio aislado de Windows (comando `wsb.exe`), Isolarium inicia los perfiles mediante un archivo `.wsb`. En ese caso, el espacio aislado solo se puede detener desde su propia ventana. Un Windows 11 actual incluye la versión nueva.
