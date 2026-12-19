# Imagine de sistem {#system-image}

O imagine de sistem este o copie a sistemului dvs. Windows în execuție, sub formă de hard disk virtual (VHDX). Din ea puteți crea ulterior o mașină virtuală – de exemplu, pentru a putea folosi în continuare un computer vechi cu toate programele sale, după ce a fost scos din uz.

Isolarium folosește pentru aceasta programul gratuit **Disk2vhd** de la Microsoft (Sysinternals). Acesta nu face parte din Isolarium; dacă lipsește, Isolarium oferă instalarea.

> **Important – citiți înainte de prima imagine:**
>
> - Imaginea conține **toate datele** acestui computer – documente, parole salvate, certificate – și anume **necriptate**. Protejați fișierul VHDX în mod corespunzător și nu îl transmiteți altora.
> - Pe un computer de serviciu, o astfel de copie trebuie, eventual, convenită în cadrul companiei (de exemplu, cu departamentul IT).
> - O mașină virtuală creată din imagine are același nume de computer și aceeași apartenență la domeniu ca și computerul dvs. De aceea, **nu are voie în aceeași rețea** – Isolarium o creează fără rețea.
> - Nu deschideți fișierul VHDX printr-un dublu clic pe computerul dvs. înainte de prima pornire a mașinii virtuale. Astfel, acesta este montat ca unitate și poate modifica configurația de pornire.

## Crearea unei imagini {#creating-an-image}

Alegeți **Nou** › **Imagine de sistem** › **Creare nouă …**.

![Caseta de dialog „Creare imagine de sistem” cu verificările înainte de pornire.](../images/en/10-systemabbild.png){width=13cm}

1. **Folder de destinație** (Target folder) – alegeți cu **Răsfoire …** (Browse …) un folder cu suficient spațiu liber, de preferință pe altă unitate sau pe un hard disk extern. **Nume fișier** (File name) este completat în prealabil cu numele computerului și data.
2. **Verificări înainte de pornire** (Checks before starting) – Isolarium verifică dacă Disk2vhd este prezent și semnat autentic, ce volume fac parte din imagine, dacă BitLocker este activ, dacă folderul de destinație este potrivit (sistem de fișiere, spațiu liber) și ce drepturi sunt necesare. Cu **Verificare din nou** (Check again) repetați verificarea, de exemplu după ce ați instalat Disk2vhd.

Dacă lipsește Disk2vhd, aveți trei variante: **Instalare Disk2vhd (winget)** instalează „Sysinternals Suite” de la Microsoft; **Deschidere pagină de descărcare** duce la pagina Microsoft; cu **Alegere cale Disk2vhd …** indicați un fișier deja existent.

La **De selectat în Disk2vhd**, Isolarium arată ce volume trebuie să bifați în Disk2vhd și pe care nu. Faceți clic apoi pe **Pornire** și confirmați avertismentul de securitate. După solicitarea Controlului cont utilizator, se deschide Disk2vhd:

1. Bifați **Use Vhdx** și **Use Volume Shadow Copy**.
2. Introduceți ca **VHD File name** calea pe care o afișează Isolarium (butonul **Copiere cale**).
3. Bifați doar volumele pe care le indică Isolarium și faceți clic pe **Create**.

Între timp, Isolarium afișează un progres estimat; starea exactă o arată Disk2vhd în propria fereastră. În funcție de cantitatea de date, durează de la câteva minute până la câteva ore. Imaginea este completă când Disk2vhd raportează la final „Completed”.

## Crearea unei mașini virtuale din imagine {#creating-a-vm-from-the-image}

Imaginile finalizate apar în prezentarea generală cu tipul **Imagine**. Selectați una și faceți clic pe **Creare VM din imagine** (sau, în caseta de dialog, pe **Creare VM din această imagine**). Se deschide caseta de dialog „Mașină virtuală nouă” cu valori potrivite: generația 2, fișierul VHDX ca hard disk, boot securizat, TPM și **fără rețea**.

O imagine pe care ați creat-o în alt loc o adăugați în listă cu **Nou** › **Imagine de sistem** › **Adăugare imagine existentă …**.

> **Notă:** Dacă mașina virtuală creată dintr-o imagine nu pornește, computerul dvs. este probabil încă instalat în vechiul mod BIOS. Creați atunci mașina virtuală cu **Generația 1**.
