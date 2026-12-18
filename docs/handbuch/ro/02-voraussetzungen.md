# Cerințe de sistem {#system-requirements}

| Cerință | Explicație |
|---|---|
| Windows 11 **Pro**, **Enterprise** sau **Education**, 64 de biți | Windows 11 **Home** nu conține nici Hyper-V, nici Windows Sandbox. Isolarium poate fi instalat acolo, dar este util abia după un upgrade. |
| **Hyper-V** activat | pentru mașini virtuale, puncte de control, preluare și import |
| **Windows Sandbox** activat | pentru profiluri de sandbox; de preferință versiunea nouă cu comanda `wsb.exe`, inclusă într-un Windows 11 actual |
| Drepturi de administrator **sau** apartenența la grupul **„Administratori Hyper-V”** | Grupul este recomandat: atunci Isolarium pornește fără solicitarea Controlului cont utilizator (consultați capitolul [Prima pornire și drepturi](#first-start-and-permissions)). |
| Memorie și spațiu pe disc | Fiecare mașină virtuală și fiecare sandbox are nevoie de memorie proprie (cel puțin 4 GB pentru Windows 11 ca sistem de operare invitat) și de spațiu pentru hard diskurile sale virtuale. |

**Nu** este necesară instalarea .NET – tot ce are nevoie Isolarium este inclus în descărcare.

## Activarea Hyper-V și Windows Sandbox {#turning-on-hyper-v-and-windows-sandbox}

Programul de instalare Isolarium vă arată la verificarea sistemului dacă Hyper-V și Windows Sandbox sunt deja activate (consultați capitolul [Instalare](#installation)). Dacă lipsește ceva, activați-l astfel:

1. Deschideți meniul Start și tastați **Activare sau dezactivare caracteristici Windows**.
2. Bifați **Hyper-V** (cu toate subelementele) și/sau **Windows Sandbox**.
3. Faceți clic pe **OK** și reporniți computerul dacă Windows vă solicită acest lucru.

> **Notă:** Hyper-V are nevoie de o funcție de virtualizare a procesorului, care trebuie activată în BIOS-ul sau UEFI-ul computerului (la Intel „VT-x”, la AMD „SVM” sau „AMD-V”). La majoritatea computerelor mai noi, aceasta este deja activă. Dacă Windows nu oferă Hyper-V, consultați manualul computerului sau departamentul IT.

Pe computerele de firmă, politicile de grup pot bloca Hyper-V sau sandboxul. Isolarium afișează atunci o notă; aceasta poate fi modificată doar de departamentul IT.
