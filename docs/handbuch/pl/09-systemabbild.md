# Obraz systemu {#system-image}

Obraz systemu to kopia działającego systemu Windows w postaci wirtualnego dysku twardego (VHDX). Na jego podstawie możesz później utworzyć maszynę wirtualną – na przykład po to, aby nadal korzystać ze starego komputera ze wszystkimi jego programami, gdy zostanie wycofany z użytku.

Isolarium używa do tego bezpłatnego programu **Disk2vhd** firmy Microsoft (Sysinternals). Nie jest on częścią Isolarium; jeśli go brakuje, Isolarium proponuje jego instalację.

> **Ważne – przeczytaj przed utworzeniem pierwszego obrazu:**
>
> - Obraz zawiera **wszystkie dane** tego komputera – dokumenty, zapisane hasła, certyfikaty – i to **w postaci niezaszyfrowanej**. Odpowiednio chroń plik VHDX i nie przekazuj go innym.
> - Na komputerze służbowym wykonanie takiej kopii może wymagać uzgodnienia w firmie (na przykład z działem IT).
> - Maszyna wirtualna utworzona z obrazu ma tę samą nazwę komputera i to samo członkostwo w domenie co twój komputer. Dlatego **nie może trafić do tej samej sieci** – Isolarium tworzy ją bez sieci.
> - Przed pierwszym uruchomieniem maszyny wirtualnej nie otwieraj pliku VHDX dwukrotnym kliknięciem na swoim komputerze. Spowoduje to zamontowanie go jako dysku i może zmienić konfigurację rozruchu.

## Tworzenie obrazu {#creating-an-image}

Wybierz **Nowy** › **Obraz systemu** › **Utwórz od podstaw …**.

![Okno dialogowe „Utwórz obraz systemu” ze sprawdzeniami przed rozpoczęciem.](../images/en/10-systemabbild.png){width=13cm}

1. **Folder docelowy** (Target folder) – za pomocą przycisku **Przeglądaj …** (Browse …) wybierz folder z wystarczającą ilością wolnego miejsca, najlepiej na innym dysku lub na dysku zewnętrznym. Pole **Nazwa pliku** (File name) jest wstępnie wypełnione nazwą komputera i datą.
2. **Sprawdzenia przed rozpoczęciem** (Checks before starting) – Isolarium sprawdza, czy Disk2vhd jest dostępny i ma autentyczny podpis, które woluminy należą do obrazu, czy funkcja BitLocker jest aktywna, czy folder docelowy się nadaje (system plików, wolne miejsce) i jakie uprawnienia są potrzebne. Przyciskiem **Sprawdź ponownie** (Check again) powtórzysz sprawdzenie, na przykład po zainstalowaniu Disk2vhd.

Jeśli brakuje Disk2vhd, masz trzy możliwości: **Zainstaluj Disk2vhd (winget)** instaluje pakiet „Sysinternals Suite” firmy Microsoft; **Otwórz stronę pobierania** prowadzi do strony firmy Microsoft; za pomocą przycisku **Wybierz ścieżkę Disk2vhd …** wskażesz już istniejący plik.

W sekcji **Zaznacz w Disk2vhd** Isolarium pokazuje, które woluminy należy zaznaczyć w Disk2vhd, a których nie. Następnie kliknij **Uruchom** i potwierdź ostrzeżenie dotyczące bezpieczeństwa. Po monicie funkcji Kontrola konta użytkownika otworzy się Disk2vhd:

1. Zaznacz **Use Vhdx** i **Use Volume Shadow Copy**.
2. W polu **VHD File name** wpisz ścieżkę wyświetlaną przez Isolarium (przycisk **Kopiuj ścieżkę**).
3. Zaznacz tylko woluminy wskazane przez Isolarium i kliknij **Create**.

W tym czasie Isolarium pokazuje szacowany postęp; dokładny stan pokazuje Disk2vhd we własnym oknie. W zależności od ilości danych trwa to od kilku minut do kilku godzin. Obraz jest kompletny, gdy Disk2vhd na końcu zgłosi „Completed”.

## Tworzenie maszyny wirtualnej z obrazu {#creating-a-vm-from-the-image}

Gotowe obrazy pojawiają się w przeglądzie z typem **Obraz**. Wybierz jeden z nich i kliknij **Utwórz VM z obrazu** (lub w oknie dialogowym **Utwórz VM z tego obrazu**). Otworzy się okno dialogowe „Nowa maszyna wirtualna” z odpowiednimi ustawieniami: generacja 2, plik VHDX jako dysk twardy, bezpieczny rozruch, moduł TPM i **brak sieci**.

Obraz utworzony w innym miejscu dodasz do listy za pomocą polecenia **Nowy** › **Obraz systemu** › **Dodaj istniejący obraz …**.

> **Uwaga:** Jeśli maszyna wirtualna utworzona z obrazu się nie uruchamia, twój komputer jest być może nadal zainstalowany w starym trybie BIOS. Utwórz wtedy maszynę wirtualną z ustawieniem **Generacja 1**.
