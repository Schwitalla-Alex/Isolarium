# Sistemske zahteve {#system-requirements}

| Zahteva | Pojasnilo |
|---|---|
| Windows 11 **Pro**, **Enterprise** ali **Education**, 64-bitni | Windows 11 **Home** ne vsebuje niti Hyper-V niti Peskovnika Windows. Isolarium je tam sicer mogoče namestiti, vendar je uporaben šele po nadgradnji. |
| **Hyper-V** omogočen | za navidezne računalnike, kontrolne točke, prenos in uvoz |
| **Peskovnik Windows** omogočen | za profile peskovnika; najbolje nova različica z ukazom `wsb.exe`, ki je vključena v posodobljeni Windows 11 |
| Skrbniške pravice **ali** članstvo v skupini **„Skrbniki za Hyper-V“** | Skupina je priporočena: Isolarium se potem zažene brez poziva nadzora uporabniškega računa (glejte poglavje [Prvi zagon in pravice](#first-start-and-permissions)). |
| Pomnilnik in prostor na disku | Vsak navidezni računalnik in vsak peskovnik potrebuje lasten pomnilnik (za Windows 11 kot gostujoči sistem najmanj 4 GB) in prostor za svoje navidezne trde diske. |

Namestitev ogrodja .NET **ni** potrebna – vse, kar Isolarium potrebuje, je vključeno v prenos.

## Vklop Hyper-V in Peskovnika Windows {#turning-on-hyper-v-and-windows-sandbox}

Ali sta Hyper-V in Peskovnik Windows že omogočena, vam pokaže namestitveni program za Isolarium pri preverjanju sistema (glejte poglavje [Namestitev](#installation)). Če kaj manjka, to vklopite takole:

1. Odprite meni Start in vnesite **Vklop ali izklop funkcij sistema Windows**.
2. Potrdite polje **Hyper-V** (z vsemi podrejenimi elementi) in/ali **Peskovnik Windows**.
3. Kliknite **V redu** in znova zaženite računalnik, če vas Windows k temu pozove.

> **Opomba:** Hyper-V potrebuje funkcijo virtualizacije procesorja, ki mora biti vklopljena v BIOS-u oziroma UEFI računalnika (pri Intelu „VT-x“, pri AMD „SVM“ ali „AMD-V“). Pri večini novejših računalnikov je že vklopljena. Če Windows ne ponuja funkcije Hyper-V, vam bosta pomagala priročnik računalnika ali vaš oddelek IT.

V službenih računalnikih lahko pravilniki skupine zaklenejo Hyper-V ali peskovnik. Isolarium potem prikaže opozorilo; to lahko spremeni samo vaš oddelek IT.
