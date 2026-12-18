# Mașini virtuale {#virtual-machines}

O mașină virtuală (VM) este un computer complet, care rulează ca program pe computerul dvs. Are memorie proprie, procesoare proprii și un hard disk propriu – un *fișier VHDX* pe hard diskul dvs. real. Ce se întâmplă în mașina virtuală rămâne în mașina virtuală.

## Crearea unei mașini virtuale noi {#creating-a-new-vm}

Alegeți **Nou** › **Mașină virtuală** › **Creare nouă …**. Se deschide caseta de dialog **Mașină virtuală nouă**.

![Caseta de dialog „Mașină virtuală nouă” după clic pe „Valori implicite Windows 11”.](../images/en/04-neue-vm.png){width=13cm}

1. **Nume** (Name) – un nume pentru mașina virtuală, de exemplu „Windows 11 Test”. Acesta apare în prezentarea generală și în Managerul Hyper-V.
2. **Valori implicite Windows 11** (Windows 11 defaults) – setează cu un clic toate valorile de care Windows 11 are nevoie ca sistem de operare invitat: generația 2, 4 GB de memorie, 2 procesoare, hard disk de 64 GB, boot securizat și TPM virtual. Rețeaua rămâne intenționat dezactivată, astfel încât mașina virtuală să nu ajungă din greșeală în rețea.
3. **Creare VM** (Create VM) – creează mașina virtuală. Butonul devine activ abia când toate datele sunt corecte.

Celelalte secțiuni ale casetei de dialog:

| Secțiune | Semnificație |
|---|---|
| **Locație** | Unde stochează Hyper-V fișierele mașinii virtuale. **Implicit** preia folderul din setările Hyper-V. Isolarium verifică imediat dacă contul dvs. are voie să scrie acolo. |
| **Generație** | **Generația 2 (UEFI, recomandat)** pentru toate sistemele actuale; **Generația 1** doar pentru sisteme de operare foarte vechi. Generația nu mai poate fi modificată ulterior. |
| **Memorie și procesor** | Memoria la pornire în MB și numărul de procesoare. Cu **Utilizare memorie dinamică**, mașina virtuală returnează computerului memoria neutilizată. |
| **Hard disk** | crearea unui VHDX nou (crește abia odată cu conținutul), utilizarea unuia existent sau deocamdată niciunul |
| **Puncte de control** | **Puncte de control automate** creează un punct de restaurare la fiecare pornire (implicit: dezactivat). |
| **Rețea și instalare** | *comutatorul* virtual pentru rețea și **Mediu de instalare**, de obicei un fișier ISO de Windows sau Linux |
| **Securitate** | **Boot securizat** cu șablonul „Microsoft Windows” sau – pentru multe sisteme Linux – „Microsoft UEFI Certificate Authority”, plus **TPM virtual** (necesar pentru Windows 11) |

Isolarium marchează imediat datele introduse greșit și explică ce trebuie modificat.

> **Sfat:** Pentru rețea în mașina virtuală, alegeți la **Rețea** „Default Switch”. Astfel, mașina virtuală ajunge pe internet prin computerul dvs., fără a fi vizibilă în rețeaua firmei.

## Pornirea, conectarea și oprirea unei mașini virtuale {#starting-connecting-to-and-stopping-a-vm}

Selectați mașina virtuală în listă. Bara de acțiuni oferă atunci:

| Buton | Efect |
|---|---|
| **Pornire** | pornește mașina virtuală |
| **Închidere** | închide corect sistemul de operare din mașina virtuală (ca „Start” › „Închidere”) |
| **Oprire** | oprește imediat mașina virtuală – ca și cum ați scoate ștecherul din priză. Datele nesalvate din mașina virtuală se pierd; de aceea Isolarium cere confirmarea. |
| **Întrerupere** / **Reluare** | îngheață mașina virtuală, respectiv o lasă să ruleze în continuare |
| **Conectare** | deschide fereastra mașinii virtuale (ecran, tastatură, mouse) |
| **Ștergere** | elimină mașina virtuală (consultați mai jos) |

Un dublu clic pe o mașină virtuală îi deschide, de asemenea, fereastra.

## Puncte de control {#checkpoints}

Un *punct de control* reține starea unei mașini virtuale – ca un punct de restaurare. Creați unul înaintea unei actualizări sau a unui experiment; dacă ceva nu merge bine, reveniți la el.

Punctele de control ale mașinii virtuale selectate apar în dreapta, la **Puncte de control**, sub formă de arbore (consultați imaginea prezentării generale). Mențiunea „Starea curentă a mașinii virtuale se bazează pe acesta” arată de la ce punct de control rulează în continuare mașina virtuală.

- **Creare** – creează un punct de control nou; Isolarium vă cere un nume.
- **Aplicare** – readuce mașina virtuală la punctul de control selectat. Toate modificările de la ultimul punct de control se pierd. Creați înainte un punct de control nou dacă doriți să păstrați starea curentă.
- **Ștergere** – elimină punctul de control selectat. Starea curentă a mașinii virtuale se păstrează, dar nu mai puteți reveni la acest punct de control.

> **Notă:** Punctele de control nu înlocuiesc o copie de rezervă. Ele se află lângă hard diskul mașinii virtuale și se pierd odată cu acesta.

## Ștergerea unei mașini virtuale {#deleting-a-vm}

Selectați mașina virtuală și faceți clic pe **Ștergere** în bara de acțiuni.

![Înainte de ștergere, Isolarium cere confirmarea; fără bifă, hard diskurile se păstrează.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium elimină mașina virtuală și punctele sale de control din Hyper-V. **Hard diskurile virtuale se păstrează**, cu excepția cazului în care bifați explicit **Ștergeți definitiv și hard diskurile virtuale**. Caseta de dialog arată atunci exact ce fișiere se șterg – definitiv, nu în Coșul de reciclare. Dacă mașina virtuală încă rulează, este oprită înainte de ștergere.

## Importarea unui export Hyper-V {#importing-a-hyper-v-export}

O mașină virtuală salvată cu **Export** în Managerul Hyper-V (de exemplu pe alt computer) o readuceți cu **Nou** › **Mașină virtuală** › **Importare export Hyper-V …**. Alegeți mai întâi folderul exportului.

![Importul unui export Hyper-V cu copiere, nume nou și alegerea rețelei.](../images/en/11-hyperv-import.png){width=13cm}

- **Copiere cu ID nou (recomandat)** – fișierele sunt copiate în folderele implicite ale Hyper-V. Exportul rămâne neschimbat și poate fi importat din nou.
- **Înregistrare pe loc** – nu se copiază nimic; mașina virtuală rulează direct din folderul exportului. Este rapid și economisește spațiu, dar folderul nu are voie să fie mutat sau șters ulterior.

Dacă numele există deja, Isolarium propune unul liber. Dacă lipsește un comutator la care era conectată mașina virtuală în export, alegeți la **Adaptoare de rețea** unul existent sau „Fără rețea”. Înainte de import, Hyper-V verifică dacă mașina virtuală poate rula pe acest computer (**Verificare (Compare-VM)**). Cu **Importare** începe procesul; în funcție de dimensiune, durează câteva minute.
