# Instalación {#installation}

Isolarium está disponible en dos formas. Ambas se encuentran en la página de versiones del proyecto:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Archivo | Para qué |
|---|---|
| `Isolarium-<version>-Setup.exe` (también como `Isolarium-Setup.exe`) | **Programa de instalación (recomendado).** Un solo archivo; instala Isolarium solo para tu cuenta de usuario o para todos los usuarios del equipo. |
| `Isolarium-<version>-win-x64.zip` | **Sin instalación (portátil).** Descomprimir e iniciar. |

En lugar de `<version>`, el nombre del archivo contiene el número de versión, por ejemplo `0.3.0`.

## Comprobar la descarga (recomendado) {#verifying-the-download-recommended}

Junto a cada archivo, la página de versiones incluye una *suma de comprobación* (SHA-256). Con ella compruebas que el archivo te ha llegado completo y sin modificaciones:

1. Abre la carpeta con el archivo descargado en el Explorador de archivos.
2. Haz clic con el botón derecho en un espacio libre de la carpeta y elige **Abrir en Terminal**.
3. Escribe el siguiente comando (con el nombre de tu archivo) y pulsa Entrar:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Compara la larga cadena de caracteres que aparece (*hash*) con el valor de la página de versiones o del archivo `….sha256`. Si coinciden, todo está en orden.

## Programa de instalación (Setup) {#installer-setup}

El propio programa de instalación se ejecuta sin derechos de administrador. No cambia ninguna máquina virtual, disco duro, punto de control ni conmutador.

![El programa de instalación empieza con la bienvenida y la elección del idioma.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Te damos la bienvenida:** Abre `Isolarium-<version>-Setup.exe`. El programa de instalación usa el idioma de tu Windows. En **Idioma** puedes elegir otro; en una instalación nueva, se aplica también a Isolarium. Haz clic en **Siguiente**.
2. **Comprobación del sistema:** El programa de instalación muestra lo que está disponible en tu equipo: edición de Windows, Hyper-V, Espacio aislado de Windows y la pertenencia al grupo «Administradores de Hyper-V». La comprobación no cambia nada, y la instalación es posible en cualquier caso.

   ![La comprobación del sistema muestra si Hyper-V y el Espacio aislado de Windows están disponibles.](../images/en/16-setup-systempruefung.png){width=13cm}

   Si tu cuenta todavía no pertenece al grupo, el programa de instalación ofrece la casilla **Agregar mi cuenta al grupo «Administradores de Hyper-V»**. Si la marcas, el Control de cuentas de usuario te pedirá confirmación una vez después de la instalación. La pertenencia solo surte efecto cuando hayas cerrado la sesión de Windows y la hayas vuelto a iniciar.
3. **Tipo de instalación y carpeta:** Elige para quién se instala Isolarium (consulta más abajo).

   ![En esta página eliges «Solo para mí» o «Para todos los usuarios».](../images/en/20-setup-installationsart.png){width=13cm}

4. **Opciones:** Elige si se crean accesos directos en el menú Inicio y en el escritorio. El resumen lo muestra todo una vez más. Haz clic en **Instalar**.
5. **Listo:** Al cabo de unos segundos, Isolarium está instalado y aparece en **Configuración** › **Aplicaciones** › **Aplicaciones instaladas**. Con **Finalizar** cierras el programa de instalación.

### ¿Solo para mí o para todos los usuarios? {#just-for-me-or-for-all-users}

| Tipo de instalación | Carpeta | Qué significa |
|-----|------------|--------|
| **Solo para mí** (preseleccionado) | `%LOCALAPPDATA%\Programs\Isolarium` (en tu perfil de usuario, se puede cambiar) | No se necesitan derechos de administrador. Isolarium solo está disponible para tu cuenta de usuario. |
| **Para todos los usuarios** | `C:\Program Files\Isolarium` (fija) | Isolarium está disponible para todas las cuentas de usuario del equipo. Solo los administradores pueden modificar los archivos del programa. Windows pide una vez derechos de administrador durante la instalación. |

**Para todos los usuarios** es la opción más segura si Isolarium va a ejecutarse de vez en cuando con derechos de administrador: una carpeta de tu perfil de usuario también podrían modificarla otros programas sin derechos de administrador (consulta el capítulo [Primer inicio y permisos](#first-start-and-permissions)).

Con **Para todos los usuarios** (y al agregar tu cuenta al grupo), la solicitud del Control de cuentas de usuario indica el programa **Windows PowerShell** de Microsoft. Es intencionado: Windows PowerShell copia primero el programa de instalación en una carpeta que solo los administradores pueden modificar, y solo allí lo inicia con derechos de administrador. Así, ningún archivo de tu carpeta Descargas puede cargarse con derechos de administrador. Antes comprueba que la copia corresponde exactamente al programa de instalación que iniciaste; si el archivo se modificó entretanto, se detiene sin instalar nada. El resumen anterior a **Instalar** advierte de esta solicitud.

Si Isolarium ya está instalado **solo para ti** y eliges **Para todos los usuarios**, el programa de instalación ofrece quitar la instalación anterior. Tu configuración y tus perfiles de espacio aislado se conservan. Si mantienes ambas, tu propia instalación se llama «Isolarium (solo para mí)» en el menú Inicio.

## Actualizar a una versión nueva {#updating-to-a-new-version}

Descarga el programa de instalación de la versión nueva y ábrelo. Detecta la instalación existente, incluido su tipo de instalación, y sustituye los archivos del programa en la misma carpeta. **Tu configuración y tus perfiles de espacio aislado se conservan.**

El programa de instalación descomprime primero la versión nueva por completo y solo después reemplaza los archivos. Si algo sale mal, la versión anterior vuelve a estar ahí sin cambios.

Cierra Isolarium antes. Si Isolarium sigue abierto (también en otra cuenta de usuario con la sesión iniciada), el programa de instalación no cambia nada y te indica el motivo.

## Versión portátil (ZIP) {#portable-version-zip}

1. Descarga `Isolarium-<version>-win-x64.zip` y comprueba la suma de comprobación como se describe arriba.
2. Haz clic con el botón derecho en el archivo ZIP y elige **Extraer todo...**. Elige una carpeta, por ejemplo `C:\Tools\Isolarium`.
3. Inicia `Isolarium.exe` en la carpeta descomprimida. No inicies el programa directamente desde el archivo ZIP.

El programa de instalación y el ZIP usan la misma carpeta de datos. Por tanto, puedes cambiar de una versión a otra en cualquier momento sin perder la configuración.

## Advertencia «Windows protegió tu PC» {#warning-windows-protected-your-pc}

Isolarium y su programa de instalación no están firmados digitalmente. Por eso, al iniciarlos por primera vez, es posible que Windows muestre el mensaje azul **Windows protegió tu PC** (SmartScreen). En ese caso, haz clic en **Más información** y después en **Ejecutar de todas formas**, pero solo si la suma de comprobación del archivo coincide con la de la página de versiones.

## Instalación silenciosa (para administradores) {#silent-installation-for-administrators}

Para la distribución de software y los scripts, el programa de instalación también instala sin ninguna ventana. El resultado se indica en el código de retorno.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language es] [--log C:\Ruta\setup.log]
```

| Opción | Efecto |
|---|---|
| `--silent` | Instala o actualiza sin ventana. Sin más opciones: solo para la cuenta que ejecuta el comando. |
| `--all-users` | Para todos los usuarios, en `C:\Program Files\Isolarium`. Para ello, el comando ya debe ejecutarse con derechos de administrador (por ejemplo, como SYSTEM en la distribución de software); sin ventana no hay ninguna solicitud del Control de cuentas de usuario. |
| `--no-start-menu-shortcut` | Sin acceso directo en el menú Inicio. |
| `--no-desktop-shortcut` | Sin acceso directo en el escritorio. |
| `--language <código>` | Idioma del registro y de los accesos directos, por ejemplo `de` o `en`. Si la cuenta que ejecuta el comando todavía no tiene configuración, Isolarium también se inicia allí en este idioma. Sin la opción, se aplica el idioma de Windows. |
| `--log <archivo>` | Escribe el resultado y el mensaje en este archivo. |

La desinstalación también puede hacerse de forma silenciosa, con el programa de desinstalación de la carpeta del programa:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Ruta\desinstalacion.log]
```

Sin `--all-users`, el comando quita la instalación «solo para mí» de la cuenta que lo ejecuta. La desinstalación silenciosa nunca elimina los datos de los usuarios.

**Códigos de retorno:**

| Código | Significado |
|---|---|
| `0` | Correcto. |
| `10` | Isolarium sigue en ejecución (en la cuenta que ejecuta el comando). No se ha modificado nada. |
| `11` | Isolarium sigue en ejecución en otra cuenta de usuario con la sesión iniciada. No se ha modificado nada. |
| `12` | No se ha encontrado ninguna instalación (desinstalación). |
| `13` | Falta el paquete de instalación o está dañado; por ejemplo, se inició el programa de desinstalación en lugar del programa de instalación. |
| `14` | No hay acceso de escritura a la carpeta de instalación. |
| `15` | La carpeta de instalación no se puede usar (por ejemplo, una carpeta ajena que no está vacía). |
| `16` | El archivo de instalación se modificó durante la solicitud del Control de cuentas de usuario; por motivos de seguridad, no se ha instalado nada (solo con ventana). |
| `87` | Opciones desconocidas o no válidas. |
| `740` | «Para todos los usuarios» sin derechos de administrador. |
| `1223` | Se rechazó la solicitud del Control de cuentas de usuario (solo con ventana). |
| `1603` | Otro error; los detalles están en el registro (`--log`). |
| `1618` | Ya hay otro programa de instalación de Isolarium en ejecución. |

> **Seguridad:** Inicia la instalación silenciosa para todos los usuarios solo desde una carpeta que únicamente puedan modificar los administradores, no desde la carpeta Descargas de un usuario. De lo contrario, una DLL ajena colocada allí podría cargarse con derechos de administrador. Las herramientas de distribución de software que se ejecutan como SYSTEM normalmente ya cumplen esta condición.
