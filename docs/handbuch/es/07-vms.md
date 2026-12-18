# Máquinas virtuales {#virtual-machines}

Una máquina virtual (VM) es un equipo completo que se ejecuta como programa en tu equipo. Tiene su propia memoria, sus propios procesadores y su propio disco duro: un *archivo VHDX* en tu disco duro real. Lo que ocurre en la VM se queda en la VM.

## Crear una VM nueva {#creating-a-new-vm}

Elige **Nuevo** › **Máquina virtual** › **Crear nueva …**. Se abre el cuadro de diálogo **Nueva máquina virtual**.

![El cuadro de diálogo «Nueva máquina virtual» después de hacer clic en «Valores de Windows 11».](../images/en/04-neue-vm.png){width=13cm}

1. **Nombre** (Name): un nombre para la VM, por ejemplo «Windows 11 Test». Aparece en la vista Información general y en el Administrador de Hyper-V.
2. **Valores de Windows 11** (Windows 11 defaults): establece con un clic todos los valores que Windows 11 necesita como invitado: generación 2, 4 GB de memoria, 2 procesadores, disco duro de 64 GB, arranque seguro y TPM virtual. La red se deja desactivada a propósito para que la VM no se conecte a la red sin querer.
3. **Crear VM** (Create VM): crea la VM. El botón solo se activa cuando todos los datos son correctos.

Las demás secciones del cuadro de diálogo:

| Sección | Significado |
|---|---|
| **Ubicación** | Dónde guarda Hyper-V los archivos de la VM. **Predeterminada** usa la carpeta de la configuración de Hyper-V. Isolarium comprueba al instante si tu cuenta puede escribir allí. |
| **Generación** | **Generación 2 (UEFI, recomendada)** para todos los sistemas actuales; **Generación 1** solo para sistemas operativos muy antiguos. La generación no se puede cambiar más adelante. |
| **Memoria y procesador** | Memoria de inicio en MB y número de procesadores. Con **Usar memoria dinámica**, la VM devuelve al equipo la memoria que no usa. |
| **Disco duro** | crear un VHDX nuevo (solo crece con el contenido), usar uno existente o ninguno por ahora |
| **Puntos de control** | **Puntos de control automáticos** crea un punto de control en cada inicio (valor predeterminado: desactivado). |
| **Red e instalación** | el *conmutador* virtual para la red y el **Medio de instalación**, normalmente un archivo ISO de Windows o Linux |
| **Seguridad** | **Arranque seguro** con la plantilla «Microsoft Windows» o, para muchos sistemas Linux, «Microsoft UEFI Certificate Authority», además del **TPM virtual** (necesario para Windows 11) |

Isolarium marca al instante los datos incorrectos y explica qué hay que cambiar.

> **Consejo:** Para tener red en la VM, elige en **Red** el «Default Switch». Así la VM accede a internet a través de tu equipo sin ser visible en la red de la empresa.

## Iniciar, conectar y detener una VM {#starting-connecting-to-and-stopping-a-vm}

Selecciona la VM en la lista. La barra de herramientas ofrece entonces:

| Botón | Efecto |
|---|---|
| **Iniciar** | enciende la VM |
| **Apagar** | apaga correctamente el sistema operativo de la VM (como «Inicio» › «Apagar») |
| **Desactivar** | desconecta la VM al instante, como desenchufarla. Los datos no guardados en la VM se pierden; por eso Isolarium pregunta antes. |
| **Pausar** / **Reanudar** | congela la VM o la deja seguir funcionando |
| **Conectar** | abre la ventana de la VM (pantalla, teclado, ratón) |
| **Eliminar** | quita la VM (consulta más abajo) |

Al hacer doble clic en una VM también se abre su ventana.

## Puntos de control {#checkpoints}

Un *punto de control* guarda el estado de una VM, como un punto de restauración. Crea uno antes de una actualización o de un experimento; si algo sale mal, vuelves a él.

Los puntos de control de la VM seleccionada aparecen a la derecha, en **Puntos de control**, en forma de árbol (consulta la imagen de la vista Información general). La indicación «El estado actual de la VM se basa en este» muestra desde qué punto de control sigue funcionando la VM en este momento.

- **Crear**: crea un punto de control nuevo; Isolarium te pide un nombre.
- **Aplicar**: devuelve la VM al punto de control seleccionado. Se pierden todos los cambios desde el último punto de control. Crea antes un punto de control nuevo si quieres conservar el estado actual.
- **Eliminar**: quita el punto de control seleccionado. El estado actual de la VM se conserva, pero ya no podrás volver a ese punto de control.

> **Nota:** Los puntos de control no sustituyen a una copia de seguridad. Se guardan junto al disco duro de la VM y se pierden con él.

## Eliminar una VM {#deleting-a-vm}

Selecciona la VM y haz clic en **Eliminar** en la barra de herramientas.

![Antes de eliminar, Isolarium pregunta; sin la casilla marcada, los discos duros se conservan.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium quita la VM y sus puntos de control de Hyper-V. Los **discos duros virtuales se conservan**, a menos que marques expresamente la casilla **Eliminar también de forma permanente los discos duros virtuales**. En ese caso, el cuadro de diálogo muestra exactamente qué archivos se eliminarán: de forma permanente, no a la Papelera de reciclaje. Si la VM sigue en ejecución, se desactiva antes de eliminarla.

## Importar una exportación de Hyper-V {#importing-a-hyper-v-export}

Una VM guardada con **Exportar** en el Administrador de Hyper-V (por ejemplo, en otro equipo) se recupera con **Nuevo** › **Máquina virtual** › **Importar exportación de Hyper-V …**. Elige primero la carpeta de la exportación.

![Importación de una exportación de Hyper-V con copia, nombre nuevo y elección de red.](../images/en/11-hyperv-import.png){width=13cm}

- **Copiar con nuevo id. (recomendado)**: los archivos se copian en las carpetas predeterminadas de Hyper-V. La exportación no cambia y se puede volver a importar.
- **Registrar en el lugar**: no se copia nada; la VM se ejecuta directamente desde la carpeta de la exportación. Es rápido y ahorra espacio, pero después la carpeta no se puede mover ni eliminar.

Si el nombre ya existe, Isolarium propone uno libre. Si falta un conmutador al que estaba conectada la VM en la exportación, elige en **Adaptadores de red** uno existente o «Sin red». Antes de la importación, Hyper-V comprueba si la VM puede ejecutarse en este equipo (**Comprobación (Compare-VM)**). Con **Importar** empieza el proceso; según el tamaño, tarda unos minutos.
