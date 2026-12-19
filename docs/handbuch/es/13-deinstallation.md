# Desinstalación y carpeta de datos {#uninstalling-and-the-data-folder}

## Desinstalar Isolarium {#uninstalling-isolarium}

Si instalaste Isolarium con el programa de instalación, lo quitas como cualquier otro programa:

1. Abre **Configuración** › **Aplicaciones** › **Aplicaciones instaladas**.
2. Junto a **Isolarium**, haz clic en los tres puntos y elige **Desinstalar**.

![La desinstalación pregunta si también se deben eliminar los datos de Isolarium.](../images/en/18-deinstallation.png){width=13cm}

Tus datos de la carpeta de datos se conservan, a menos que marques la casilla **Eliminar también los datos de Isolarium** y lo confirmes una segunda vez.

Si Isolarium está instalado **para todos los usuarios**, Windows pide derechos de administrador al desinstalarlo. Isolarium desaparece entonces para todas las cuentas de usuario. Con la casilla marcada, solo se eliminan tus propios datos; los datos de los demás usuarios se conservan. Si Isolarium sigue abierto (también en otra cuenta de usuario con la sesión iniciada), la desinstalación no cambia nada y te indica el motivo.

> **Nota:** Incluso en ese caso, la desinstalación **nunca** elimina discos duros virtuales ni archivos de VM (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) ni cambia nada en Hyper-V. Tus VM, puntos de control, conmutadores e imágenes del sistema se quedan como están. También se mantiene la pertenencia al grupo «Administradores de Hyper-V».

La versión portátil (ZIP) se quita eliminando su carpeta y, si quieres, la carpeta de datos.

## La carpeta de datos {#the-data-folder}

Isolarium guarda todo lo que configuras en la carpeta

`%LOCALAPPDATA%\Isolarium`

Para abrirla, escribe esta línea en la barra de direcciones del Explorador de archivos. Contiene:

| Archivo o carpeta | Contenido |
|---|---|
| `Sandbox\Profile` | tus perfiles de espacio aislado como archivos `.wsb` |
| `einstellungen.json` | el idioma elegido |
| `systemabbilder.json` | la lista de imágenes del sistema de la vista Información general (las imágenes en sí están donde las creaste) |
| `systemabbild.json`, `uebernahme.json` | la última configuración usada en los cuadros de diálogo |
| `Logs` | registros para la solución de problemas |

Los archivos temporales están en `%TEMP%\Isolarium`. Los archivos de programa de la instalación están aparte, en `%LOCALAPPDATA%\Programs\Isolarium` (solo para mí) o en `C:\Program Files\Isolarium` (para todos los usuarios). Cada cuenta de usuario tiene su propia carpeta de datos.

> **Consejo:** Elimina la carpeta de datos si quieres devolver Isolarium a su estado inicial. Antes, haz una copia de la carpeta `Sandbox\Profile` si quieres conservar tus perfiles.
