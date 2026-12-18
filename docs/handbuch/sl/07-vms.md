# Navidezni računalniki {#virtual-machines}

Navidezni računalnik (VM) je popoln računalnik, ki se kot program izvaja v vašem računalniku. Ima lasten pomnilnik, lastne procesorje in lasten trdi disk – *datoteko VHDX* na vašem pravem trdem disku. Kar se zgodi v navideznem računalniku, ostane v njem.

## Ustvarjanje novega navideznega računalnika {#creating-a-new-vm}

Izberite **Novo** › **Navidezni računalnik** › **Ustvari na novo …**. Odpre se pogovorno okno **Nov navidezni računalnik**.

![Pogovorno okno „Nov navidezni računalnik“ po kliku na „Privzete vrednosti za Windows 11“.](../images/en/04-neue-vm.png){width=13cm}

1. **Ime** (Name) – ime navideznega računalnika, na primer „Windows 11 Test“. Prikaže se v pregledu in v upravitelju Hyper-V.
2. **Privzete vrednosti za Windows 11** (Windows 11 defaults) – z enim klikom nastavi vse vrednosti, ki jih Windows 11 potrebuje kot gostujoči sistem: generacija 2, 4 GB pomnilnika, 2 procesorja, trdi disk 64 GB, varni zagon in navidezni TPM. Omrežje namerno ostane izklopljeno, da navidezni računalnik ne pride nenamerno v omrežje.
3. **Ustvari VM** (Create VM) – ustvari navidezni računalnik. Gumb je aktiven šele, ko so vsi podatki pravilni.

Drugi razdelki pogovornega okna:

| Razdelek | Pomen |
|---|---|
| **Mesto** | Kam Hyper-V shrani datoteke navideznega računalnika. **Privzeto** prevzame mapo iz nastavitev Hyper-V. Isolarium takoj preveri, ali lahko vaš račun tam piše. |
| **Generacija** | **Generacija 2 (UEFI, priporočeno)** za vse sodobne sisteme; **Generacija 1** samo za zelo stare operacijske sisteme. Generacije pozneje ni več mogoče spremeniti. |
| **Pomnilnik in procesor** | Zagonski pomnilnik v MB in število procesorjev. Z možnostjo **Uporabi dinamični pomnilnik** navidezni računalnik vrne neuporabljeni pomnilnik računalniku. |
| **Trdi disk** | ustvarjanje novega VHDX (raste šele z vsebino), uporaba obstoječega ali zaenkrat brez diska |
| **Kontrolne točke** | Možnost **Samodejne kontrolne točke** ob vsakem zagonu ustvari točko za obnovitev (privzeto: izklopljeno). |
| **Omrežje in namestitev** | navidezno *stikalo* za omrežje in **Namestitveni medij**, običajno datoteka ISO sistema Windows ali Linux |
| **Varnost** | **Varni zagon** s predlogo „Microsoft Windows“ ali – za številne sisteme Linux – „Microsoft UEFI Certificate Authority“, poleg tega **Navidezni TPM** (potreben za Windows 11) |

Isolarium napačne vnose takoj označi in pojasni, kaj je treba spremeniti.

> **Namig:** Za omrežje v navideznem računalniku v polju **Omrežje** izberite „Default Switch“. Tako navidezni računalnik prek vašega računalnika dostopa do interneta, ne da bi bil viden v omrežju podjetja.

## Zagon, povezovanje in zaustavitev navideznega računalnika {#starting-connecting-to-and-stopping-a-vm}

Izberite navidezni računalnik na seznamu. Vrstica z dejanji nato ponuja:

| Gumb | Učinek |
|---|---|
| **Zaženi** | vklopi navidezni računalnik |
| **Zaustavi** | pravilno zaustavi operacijski sistem v navideznem računalniku (kot „Start“ › „Zaustavitev sistema“) |
| **Izklopi** | takoj izklopi navidezni računalnik – kot izvlek vtiča. Neshranjeni podatki v navideznem računalniku se izgubijo; zato Isolarium vpraša za potrditev. |
| **Začasno zaustavi** / **Nadaljuj** | zamrzne navidezni računalnik oziroma ga pusti delovati naprej |
| **Poveži** | odpre okno navideznega računalnika (zaslon, tipkovnica, miška) |
| **Izbriši** | odstrani navidezni računalnik (glejte spodaj) |

Dvoklik na navidezni računalnik prav tako odpre njegovo okno.

## Kontrolne točke {#checkpoints}

*Kontrolna točka* zabeleži stanje navideznega računalnika – kot točka za obnovitev. Ustvarite jo pred posodobitvijo ali poskusom; če gre kaj narobe, se vrnete nanjo.

Kontrolne točke izbranega navideznega računalnika so prikazane desno v razdelku **Kontrolne točke** kot drevo (glejte sliko pregleda). Oznaka „Trenutno stanje navideznega računalnika temelji na tej točki“ pokaže, od katere kontrolne točke navidezni računalnik trenutno deluje naprej.

- **Ustvari** – ustvari novo kontrolno točko; Isolarium vpraša za ime.
- **Uveljavi** – povrne navidezni računalnik na izbrano kontrolno točko. Pri tem se izgubijo vse spremembe od zadnje kontrolne točke. Če želite ohraniti trenutno stanje, prej ustvarite novo kontrolno točko.
- **Izbriši** – odstrani izbrano kontrolno točko. Trenutno stanje navideznega računalnika se ohrani, vendar se na to kontrolno točko ne morete več vrniti.

> **Opomba:** Kontrolne točke ne nadomeščajo varnostne kopije. Shranjene so ob trdem disku navideznega računalnika in se izgubijo skupaj z njim.

## Brisanje navideznega računalnika {#deleting-a-vm}

Izberite navidezni računalnik in v vrstici z dejanji kliknite **Izbriši**.

![Pred brisanjem Isolarium vpraša za potrditev; brez kljukice se trdi diski ohranijo.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium odstrani navidezni računalnik in njegove kontrolne točke iz Hyper-V. **Navidezni trdi diski se ohranijo**, razen če izrecno potrdite polje **Trajno izbriši tudi navidezne trde diske**. Pogovorno okno nato natančno pokaže, katere datoteke bodo izbrisane – trajno, ne v koš. Če se navidezni računalnik še izvaja, se pred brisanjem izklopi.

## Uvoz izvoza Hyper-V {#importing-a-hyper-v-export}

Navidezni računalnik, ki je bil shranjen z ukazom **Izvozi** v upravitelju Hyper-V (na primer v drugem računalniku), vrnete prek menija **Novo** › **Navidezni računalnik** › **Uvozi izvoz Hyper-V …**. Najprej izberite mapo izvoza.

![Uvoz izvoza Hyper-V s kopijo, novim imenom in izbiro omrežja.](../images/en/11-hyperv-import.png){width=13cm}

- **Kopiraj z novim ID-jem (priporočeno)** – datoteke se kopirajo v privzete mape Hyper-V. Izvoz ostane nespremenjen in ga je mogoče znova uvoziti.
- **Registriraj na mestu** – nič se ne kopira; navidezni računalnik se izvaja neposredno iz mape izvoza. To je hitro in prihrani prostor, vendar mape pozneje ni dovoljeno premakniti ali izbrisati.

Če ime že obstaja, Isolarium predlaga prosto ime. Če manjka stikalo, s katerim je bil navidezni računalnik v izvozu povezan, v razdelku **Omrežne kartice** izberite obstoječe stikalo ali „Brez omrežja“. Hyper-V pred uvozom preveri, ali se navidezni računalnik lahko izvaja v tem računalniku (**Preverjanje (Compare-VM)**). Z gumbom **Uvozi** se uvoz začne; glede na velikost traja nekaj minut.
