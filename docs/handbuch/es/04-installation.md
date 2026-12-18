# Instalación {#installation}

Isolarium está disponible en dos formas. Ambas se encuentran en la página de versiones del proyecto:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Archivo | Para qué |
|---|---|
| `Isolarium-<version>-Setup.exe` (también como `Isolarium-Setup.exe`) | **Programa de instalación (recomendado).** Un solo archivo; instala Isolarium para tu cuenta de usuario. |
| `Isolarium-<version>-win-x64.zip` | **Sin instalación (portátil).** Descomprimir e iniciar. |

En lugar de `<version>`, el nombre del archivo contiene el número de versión, por ejemplo `0.2.3`.

## Comprobar la descarga (recomendado) {#verifying-the-download-recommended}

Junto a cada archivo, la página de versiones incluye una *suma de comprobación* (SHA-256). Con ella compruebas que el archivo te ha llegado completo y sin modificaciones:

1. Abre la carpeta con el archivo descargado en el Explorador de archivos.
2. Haz clic con el botón derecho en un espacio libre de la carpeta y elige **Abrir en Terminal**.
3. Escribe el siguiente comando (con el nombre de tu archivo) y pulsa Entrar:

   ```
   Get-FileHash .\Isolarium-0.2.3-Setup.exe -Algorithm SHA256
   ```

4. Compara la larga cadena de caracteres que aparece (*hash*) con el valor de la página de versiones o del archivo `….sha256`. Si coinciden, todo está en orden.

## Programa de instalación (Setup) {#installer-setup}

El programa de instalación **no necesita derechos de administrador**: Isolarium solo se instala para tu cuenta de usuario. No cambia ninguna máquina virtual, disco duro, punto de control ni conmutador.

![El programa de instalación empieza con la bienvenida y la elección del idioma.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Te damos la bienvenida:** Abre `Isolarium-<version>-Setup.exe`. El programa de instalación usa el idioma de tu Windows. En **Idioma** puedes elegir otro; en una instalación nueva, se aplica también a Isolarium. Haz clic en **Siguiente**.
2. **Comprobación del sistema:** El programa de instalación muestra lo que está disponible en tu equipo: edición de Windows, Hyper-V, Espacio aislado de Windows y la pertenencia al grupo «Administradores de Hyper-V». La comprobación no cambia nada, y la instalación es posible en cualquier caso.

   ![La comprobación del sistema muestra si Hyper-V y el Espacio aislado de Windows están disponibles.](../images/en/16-setup-systempruefung.png){width=13cm}

   Si tu cuenta todavía no pertenece al grupo, el programa de instalación ofrece la casilla **Agregar mi cuenta al grupo «Administradores de Hyper-V»**. Si la marcas, el Control de cuentas de usuario te pedirá confirmación una vez después de la instalación. La pertenencia solo surte efecto cuando hayas cerrado la sesión de Windows y la hayas vuelto a iniciar.
3. **Carpeta de instalación:** La carpeta predeterminada es `%LOCALAPPDATA%\Programs\Isolarium` (una carpeta de tu perfil de usuario). Lo mejor es mantenerla.
4. **Opciones:** Elige si se crean accesos directos en el menú Inicio y en el escritorio. El resumen lo muestra todo una vez más. Haz clic en **Instalar**.
5. **Listo:** Al cabo de unos segundos, Isolarium está instalado y aparece en **Configuración** › **Aplicaciones** › **Aplicaciones instaladas**. Con **Finalizar** cierras el programa de instalación.

## Actualizar a una versión nueva {#updating-to-a-new-version}

Descarga el programa de instalación de la versión nueva y ábrelo. Detecta la instalación existente y sustituye los archivos del programa. **Tu configuración y tus perfiles de espacio aislado se conservan.** Cierra Isolarium antes; el programa de instalación te avisa si todavía está abierto.

## Versión portátil (ZIP) {#portable-version-zip}

1. Descarga `Isolarium-<version>-win-x64.zip` y comprueba la suma de comprobación como se describe arriba.
2. Haz clic con el botón derecho en el archivo ZIP y elige **Extraer todo...**. Elige una carpeta, por ejemplo `C:\Tools\Isolarium`.
3. Inicia `Isolarium.exe` en la carpeta descomprimida. No inicies el programa directamente desde el archivo ZIP.

El programa de instalación y el ZIP usan la misma carpeta de datos. Por tanto, puedes cambiar de una versión a otra en cualquier momento sin perder la configuración.

## Advertencia «Windows protegió tu PC» {#warning-windows-protected-your-pc}

Isolarium y su programa de instalación no están firmados digitalmente. Por eso, al iniciarlos por primera vez, es posible que Windows muestre el mensaje azul **Windows protegió tu PC** (SmartScreen). En ese caso, haz clic en **Más información** y después en **Ejecutar de todas formas**, pero solo si la suma de comprobación del archivo coincide con la de la página de versiones.
