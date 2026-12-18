# ¿Qué es Isolarium? {#what-is-isolarium}

Isolarium es un programa gratuito para Windows 11 con el que puedes manejar cómodamente dos funciones integradas de Windows:

- **Hyper-V**: permite ejecutar *máquinas virtuales* completas (VM, por sus siglas en inglés) en tu equipo, es decir, un segundo (tercer, cuarto …) equipo dentro de una ventana. Una VM sirve para probar otro sistema operativo, para probar programas o como entorno de trabajo aislado que se conserva.
- **Espacio aislado de Windows**: un entorno de Windows nuevo y vacío que desaparece sin dejar rastro al cerrarlo. Ideal para abrir sin riesgo un archivo o un programa desconocido.

Ambas funciones forman parte de Windows, pero sin herramientas adicionales solo se pueden manejar desde el algo confuso Administrador de Hyper-V o con comandos de PowerShell. Isolarium lo reúne todo en **una sola ventana** y explica en cada paso lo que ocurre. **No necesitas conocimientos de PowerShell**.

Lo que puede hacer Isolarium:

- crear, iniciar, apagar, conectar y eliminar máquinas virtuales,
- crear, aplicar y eliminar *puntos de control* (puntos de restauración) de una VM,
- crear perfiles para el Espacio aislado de Windows, con carpetas compartidas, acceso a internet y otras opciones,
- migrar VM desde **VirtualBox** o **VMware** e importar **exportaciones de Hyper-V** existentes,
- crear una **imagen del sistema** del Windows en ejecución, que más adelante sigue funcionando como VM.

> **Nota:** Isolarium no cambia nada en tus VM, discos duros ni configuración sin que lo confirmes expresamente. Antes de cada paso que elimine o sobrescriba algo, el programa te lo pregunta.

## Acerca de este manual {#about-this-manual}

Este manual describe Isolarium en la versión que aparece en la portada. Las imágenes muestran la interfaz en inglés con el tema claro (todavía no hay imágenes en español); los números rojos de las imágenes te ayudan a relacionar los elementos con las descripciones del texto. Los nombres que empiezan por **TEST-** son ejemplos; tus propias entradas tendrán otros nombres. En las imágenes, los datos personales se han sustituido por marcadores: «User» para el nombre de usuario y «PC01» para el nombre del equipo.

Convenciones de este manual:

- En **negrita** aparecen los botones, elementos de menú y campos tal como se llaman en Isolarium, por ejemplo **Nuevo** › **Espacio aislado**.
- El signo › separa los pasos de un menú.
- El `texto monoespaciado` indica nombres de archivos y carpetas, así como lo que hay que escribir.
- Los recuadros con **Nota** o **Consejo** contienen información adicional importante.

Términos como *VHDX*, *punto de control* o *conmutador* se explican en el [glosario](#glossary) del final.
