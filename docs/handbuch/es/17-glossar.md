# Glosario {#glossary}

**Administradores de Hyper-V**
: Un grupo de usuarios de Windows. Sus miembros pueden controlar Hyper-V sin ser administradores.

**Archivo .wsb**
: Archivo de configuración del Espacio aislado de Windows. Al hacer doble clic en él, se inicia el espacio aislado con esa configuración.

**Archivo ISO**
: Imagen de un DVD de instalación, por ejemplo de Windows o Linux. Sirve como medio de instalación de una VM.

**Arranque seguro (Secure Boot)**
: Protección que, al iniciar la VM, solo permite programas de arranque firmados.

**Carpeta compartida**
: Una carpeta o unidad de tu equipo que el espacio aislado puede ver. De forma predeterminada, de solo lectura.

**Conmutador (conmutador virtual)**
: Un distribuidor de red virtual de Hyper-V a través del cual las VM acceden a la red.

**Default Switch**
: Un conmutador virtual que Windows crea automáticamente con Hyper-V. A través de él, las VM acceden a internet mediante la conexión de tu equipo.

**Disk2vhd**
: Programa gratuito de Microsoft (Sysinternals) que copia un Windows en ejecución en un archivo VHDX.

**Espacio aislado (Espacio aislado de Windows)**
: Un Windows nuevo y aislado que desaparece sin dejar rastro al detenerlo.

**Exportación (exportación de Hyper-V)**
: Una copia de seguridad de una VM, con sus discos duros y puntos de control, en una carpeta, creada con «Exportar» en el Administrador de Hyper-V.

**Generación**
: Tipo de construcción de una VM de Hyper-V. Generación 2 (UEFI) para todos los sistemas actuales, generación 1 (BIOS) solo para los muy antiguos. No se puede cambiar después de crear la VM.

**Hyper-V**
: La tecnología para máquinas virtuales integrada en Windows 11 Pro, Enterprise y Education.

**Imagen (imagen del sistema)**
: Una copia del Windows en ejecución como disco duro virtual (VHDX), creada con Disk2vhd. A partir de ella se puede crear una VM.

**Migración (desde VirtualBox o VMware)**
: Llevar una VM de VirtualBox o VMware a Hyper-V: Isolarium convierte sus discos duros a VHDX con qemu-img y crea una VM nueva con los valores leídos. El origen solo se lee.

**Perfil (perfil de espacio aislado)**
: La configuración guardada de un espacio aislado como archivo `.wsb`.

**Punto de control**
: Un estado guardado de una VM al que puedes volver más adelante, como un punto de restauración. No sustituye a una copia de seguridad.

**qemu-img**
: Herramienta del programa libre QEMU que convierte discos duros de VirtualBox y VMware.

**Sistema operativo invitado**
: El sistema operativo que se ejecuta en una VM, a diferencia de tu propio Windows, el *host*.

**SmartScreen**
: Función de protección de Windows que avisa de programas desconocidos y sin firmar.

**TPM (TPM virtual)**
: Un componente de seguridad que exige Windows 11. Hyper-V lo proporciona a la VM de forma virtual.

**UAC (Control de cuentas de usuario)**
: La solicitud de confirmación de Windows antes de que un programa se inicie con derechos de administrador.

**VHDX**
: Formato de archivo para discos duros virtuales en Hyper-V. Un VHDX *de expansión dinámica* solo ocupa tanto espacio como su contenido.

**VM (máquina virtual)**
: Un equipo completo que se ejecuta como programa en tu equipo.

**winget**
: El administrador de paquetes de Windows, con el que Isolarium instala Disk2vhd o qemu-img si lo deseas.
