# Solución de problemas {#troubleshooting}

## Leer los mensajes de error {#reading-error-messages}

Si algo sale mal, Isolarium muestra un mensaje que explica la causa con palabras comprensibles e indica lo que puedes hacer. Con **Mostrar detalles** ves además el texto técnico y las entradas correspondientes del registro de eventos de Hyper-V. **Copiar** lo pasa todo al portapapeles: es práctico si buscas ayuda o informas de un error.

Además, Isolarium escribe los errores inesperados en un archivo de registro de la carpeta `%LOCALAPPDATA%\Isolarium\Logs`.

## Problemas frecuentes y soluciones {#common-problems-and-solutions}

| Problema | Causa y solución |
|---|---|
| Al iniciar aparece «Sin permiso para Hyper-V». | Tu cuenta no es administrador ni miembro del grupo «Administradores de Hyper-V», o la pertenencia todavía no surte efecto. Cierra la sesión de Windows una vez y vuelve a iniciarla. Consulta el capítulo [Primer inicio y permisos](#first-start-and-permissions). |
| En la vista Información general no aparece ninguna VM. | Hyper-V no está activado, o Isolarium se ejecuta sin los permisos necesarios («Continuar de todos modos»). Revisa la barra de estado abajo a la izquierda y el capítulo [Requisitos del sistema](#system-requirements). |
| Una VM no se inicia: «memoria insuficiente». | Reduce la memoria de la VM, detén otras VM o el espacio aislado, o cierra programas que consuman mucha memoria. |
| Una VM se inicia, pero solo muestra «No operating system was loaded» o no arranca. | No hay ningún medio de instalación insertado, o el arranque seguro no es adecuado para el sistema operativo invitado. Para Linux, elige la plantilla «Microsoft UEFI Certificate Authority» o desactiva el arranque seguro. |
| Windows 11 no se puede instalar en la VM («Este PC no cumple los requisitos»). | La VM necesita generación 2, arranque seguro, un TPM virtual y al menos 4 GB de memoria. Lo más sencillo es crearla con **Valores de Windows 11**. |
| La VM no tiene internet. | No tiene ningún conmutador asignado. En el Administrador de Hyper-V o al crearla, elige el «Default Switch» en **Red**. |
| El espacio aislado no se inicia; el perfil muestra un error. | Lee el resultado de la comprobación en el perfil: normalmente falta una carpeta compartida, una unidad de red está desconectada o la memoria es demasiado alta. Corrige el error y haz clic en **Volver a comprobar**. |
| «Ya hay un espacio aislado en ejecución …: detenlo primero.» | Windows solo permite un espacio aislado a la vez. Detén el que está en ejecución con **Detener** en la barra de estado. |
| La ventana del espacio aislado está cerrada, pero el equipo sigue lento. | El espacio aislado sigue en ejecución en segundo plano. Detenlo con **Detener** en la barra de estado. |
| Imagen del sistema: «Disk2vhd disponible: Error». | Disk2vhd no está instalado. Haz clic en **Instalar Disk2vhd (winget)** y después en **Volver a comprobar**. |
| Migración: un `.vdi` o `.vmdk` no se puede convertir. | Falta la herramienta qemu-img. Isolarium ofrece instalarla; después, **Volver a comprobar**. |
| Al iniciar, Windows muestra «Windows protegió tu PC». | Isolarium no está firmado digitalmente. Consulta el capítulo [Instalación](#installation), sección sobre la advertencia de SmartScreen. |

## Informar de un error {#reporting-a-problem}

Si nada de esto te ayuda, informa del error a través de los *Issues* del proyecto en GitHub (consulta el capítulo [Licencia, privacidad y contacto](#license-privacy-and-contact)). Resulta útil indicar:

- la versión de **Ayuda** › **Acerca de Isolarium**,
- lo que hiciste y lo que ocurrió en su lugar,
- el texto del mensaje de error (botón **Copiar**).

> **Nota:** Los mensajes de error y los registros pueden contener nombres de usuario, de equipo o de carpeta. Revisa el texto antes de publicarlo y sustituye los datos personales. Para hacer capturas de pantalla, puedes iniciar Isolarium con `--screenshot`; así sustituye él mismo esos datos por marcadores.
