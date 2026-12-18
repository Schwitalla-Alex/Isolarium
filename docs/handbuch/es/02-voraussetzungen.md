# Requisitos del sistema {#system-requirements}

| Requisito | Explicación |
|---|---|
| Windows 11 **Pro**, **Enterprise** o **Education**, 64 bits | Windows 11 **Home** no incluye Hyper-V ni el Espacio aislado de Windows. Isolarium se puede instalar allí, pero solo sirve después de una actualización de edición. |
| **Hyper-V** activado | para máquinas virtuales, puntos de control, migración e importación |
| **Espacio aislado de Windows** activado | para perfiles de espacio aislado; preferiblemente la versión nueva con el comando `wsb.exe`, que incluye un Windows 11 actual |
| Derechos de administrador **o** pertenencia al grupo **«Administradores de Hyper-V»** | Se recomienda el grupo: así Isolarium se inicia sin solicitud del Control de cuentas de usuario (consulta el capítulo [Primer inicio y permisos](#first-start-and-permissions)). |
| Memoria y espacio en disco | Cada VM y cada espacio aislado necesita su propia memoria (para Windows 11 como invitado, al menos 4 GB) y espacio para sus discos duros virtuales. |

**No** hace falta instalar .NET: todo lo que Isolarium necesita viene incluido en la descarga.

## Activar Hyper-V y el Espacio aislado de Windows {#turning-on-hyper-v-and-windows-sandbox}

El programa de instalación de Isolarium te muestra en la comprobación del sistema si Hyper-V y el Espacio aislado de Windows ya están activados (consulta el capítulo [Instalación](#installation)). Si falta algo, actívalo así:

1. Abre el menú Inicio y escribe **Activar o desactivar las características de Windows**.
2. Marca la casilla **Hyper-V** (con todos sus subelementos) y/o **Espacio aislado de Windows**.
3. Haz clic en **Aceptar** y reinicia el equipo cuando Windows te lo pida.

> **Nota:** Hyper-V necesita una función de virtualización del procesador que debe estar activada en el BIOS o UEFI del equipo (en Intel «VT-x», en AMD «SVM» o «AMD-V»). En la mayoría de los equipos recientes ya está activada. Si Windows no ofrece Hyper-V, consulta el manual de tu equipo o a tu departamento de TI.

En los equipos de empresa, las directivas de grupo pueden bloquear Hyper-V o el espacio aislado. Isolarium muestra entonces un aviso; solo tu departamento de TI puede cambiarlo.
