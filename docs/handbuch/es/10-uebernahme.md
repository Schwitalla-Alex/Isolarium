# Migrar VM desde VirtualBox o VMware {#migrating-vms-from-virtualbox-or-vmware}

Las máquinas virtuales de **VirtualBox** o **VMware** se pueden seguir usando en Hyper-V. Para ello, Isolarium lee la configuración de la VM, convierte sus discos duros en archivos VHDX y crea una VM de Hyper-V adecuada. **Los archivos de origen solo se leen, nunca se modifican.**

Se admiten los archivos `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` y `.ova` (formato de exportación de ambos programas), así como discos duros sueltos en formato `.vdi`, `.vmdk` y `.vhd`.

Elige **Nuevo** › **Máquina virtual** › **Migrar desde VirtualBox/VMware …** y, a continuación, el archivo de la VM.

![Migración de una VM de VMware: valores leídos, VM nueva y comprobaciones.](../images/en/12-uebernahme.png){width=13cm}

**Origen**: Isolarium muestra lo que ha leído del archivo: memoria, procesadores, firmware (BIOS o UEFI), sistema operativo invitado y discos duros.

**Nueva VM**: el nombre de la VM nueva (también determina los nombres de los archivos VHDX), la **Carpeta de destino para los archivos VHDX** y la **Generación**. Isolarium propone la generación según el firmware del origen.

**Comprobaciones antes de empezar**: Isolarium comprueba, entre otras cosas, si la VM de origen sigue en ejecución, si tiene instantáneas (solo se migra el estado actual), si hay suficiente espacio libre y si conviene quitar las herramientas para invitados del programa anterior.

Con **Convertir y crear VM …**, Isolarium convierte los discos duros en archivos VHDX de expansión dinámica. Después se abre el cuadro de diálogo «Nueva máquina virtual» con los valores migrados. La red se deja desactivada a propósito; si la necesitas, elige un conmutador.

> **Nota:** Para los discos duros `.vdi` y `.vmdk`, Isolarium necesita la herramienta **qemu-img** del programa libre QEMU. No forma parte de Isolarium; si falta, Isolarium ofrece instalarla con winget.

> **Consejo:** Desinstala antes en la VM antigua las «VirtualBox Guest Additions» o las «VMware Tools». En Hyper-V no son necesarias y pueden causar problemas en el primer inicio.
