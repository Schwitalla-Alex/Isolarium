# Imagen del sistema {#system-image}

Una imagen del sistema es una copia de tu Windows en ejecución como disco duro virtual (VHDX). A partir de ella puedes crear más adelante una VM, por ejemplo para seguir usando un equipo antiguo con todos sus programas después de retirarlo.

Para ello, Isolarium usa el programa gratuito **Disk2vhd** de Microsoft (Sysinternals). No forma parte de Isolarium; si falta, Isolarium ofrece instalarlo.

> **Importante: léelo antes de crear la primera imagen:**
>
> - La imagen contiene **todos los datos** de este equipo (documentos, contraseñas guardadas, certificados) y además **sin cifrar**. Protege el archivo VHDX en consecuencia y no lo compartas.
> - En un equipo de trabajo, es posible que tengas que acordar una copia así dentro de la empresa (por ejemplo, con el departamento de TI).
> - Una VM creada a partir de la imagen tiene el mismo nombre de equipo y la misma pertenencia a dominio que tu equipo. Por eso **no debe conectarse a la misma red**: Isolarium la crea sin red.
> - No abras el VHDX en tu equipo con un doble clic antes del primer inicio de la VM. Eso lo monta como unidad y puede modificar la configuración de arranque.

## Crear una imagen {#creating-an-image}

Elige **Nuevo** › **Imagen del sistema** › **Crear nueva …**.

![El cuadro de diálogo «Crear imagen del sistema» con las comprobaciones antes de empezar.](../images/en/10-systemabbild.png){width=13cm}

1. **Carpeta de destino** (Target folder): con **Examinar …** (Browse …) elige una carpeta con suficiente espacio libre, preferiblemente en otra unidad o en un disco duro externo. **Nombre de archivo** ya contiene el nombre del equipo y la fecha.
2. **Comprobaciones antes de empezar** (Checks before starting): Isolarium comprueba si Disk2vhd está disponible y tiene una firma auténtica, qué volúmenes deben incluirse en la imagen, si BitLocker está activo, si la carpeta de destino es adecuada (sistema de archivos, espacio libre) y qué derechos se necesitan. Con **Volver a comprobar** (Check again) repites la comprobación, por ejemplo después de instalar Disk2vhd.

Si falta Disk2vhd, tienes tres opciones: **Instalar Disk2vhd (winget)** instala la «Sysinternals Suite» de Microsoft; **Abrir página de descarga** lleva a la página de Microsoft; con **Elegir ruta de Disk2vhd …** indicas un archivo que ya tienes.

En **Seleccionar en Disk2vhd**, Isolarium muestra qué volúmenes debes marcar en Disk2vhd y cuáles no. A continuación, haz clic en **Iniciar** y confirma el aviso de seguridad. Tras la solicitud del Control de cuentas de usuario, se abre Disk2vhd:

1. Marca **Use Vhdx** y **Use Volume Shadow Copy**.
2. En **VHD File name**, escribe la ruta que muestra Isolarium (botón **Copiar ruta**).
3. Marca solo los volúmenes que indica Isolarium y haz clic en **Create**.

Mientras tanto, Isolarium muestra un progreso estimado; el estado exacto lo muestra Disk2vhd en su propia ventana. Según la cantidad de datos, el proceso dura desde unos minutos hasta horas. La imagen está completa cuando Disk2vhd indica por último «Completed».

## Crear una VM a partir de la imagen {#creating-a-vm-from-the-image}

Las imágenes terminadas aparecen en la vista Información general con el tipo **Imagen**. Selecciona una y haz clic en **Crear VM desde imagen** (o, en el cuadro de diálogo, en **Crear VM desde esta imagen**). Se abre el cuadro de diálogo «Nueva máquina virtual» con los valores adecuados: generación 2, el VHDX como disco duro, arranque seguro, TPM y **sin red**.

Una imagen que hayas creado en otro lugar se agrega a la lista con **Nuevo** › **Imagen del sistema** › **Agregar imagen existente …**.

> **Nota:** Si la VM creada a partir de una imagen no arranca, es posible que tu equipo todavía esté instalado en el antiguo modo BIOS. En ese caso, crea la VM con **Generación 1**.
