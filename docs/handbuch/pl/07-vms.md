# Maszyny wirtualne {#virtual-machines}

Maszyna wirtualna (VM) to pełny komputer, który działa jako program na twoim komputerze. Ma własną pamięć, własne procesory i własny dysk twardy – *plik VHDX* na twoim prawdziwym dysku. To, co dzieje się w maszynie wirtualnej, pozostaje w maszynie wirtualnej.

## Tworzenie nowej maszyny wirtualnej {#creating-a-new-vm}

Wybierz **Nowy** › **Maszyna wirtualna** › **Utwórz od podstaw …**. Otworzy się okno dialogowe **Nowa maszyna wirtualna**.

![Okno dialogowe „Nowa maszyna wirtualna” po kliknięciu „Ustawienia dla Windows 11”.](../images/en/04-neue-vm.png){width=13cm}

1. **Nazwa** (Name) – nazwa maszyny wirtualnej, na przykład „Windows 11 Test”. Pojawia się w przeglądzie i w Menedżerze funkcji Hyper-V.
2. **Ustawienia dla Windows 11** (Windows 11 defaults) – jednym kliknięciem ustawia wszystkie wartości, których Windows 11 potrzebuje jako system gościa: generacja 2, 4 GB pamięci, 2 procesory, dysk twardy 64 GB, bezpieczny rozruch i wirtualny moduł TPM. Sieć celowo pozostaje wyłączona, aby maszyna wirtualna nie trafiła przypadkiem do sieci.
3. **Utwórz VM** (Create VM) – tworzy maszynę wirtualną. Przycisk jest aktywny dopiero wtedy, gdy wszystkie dane są poprawne.

Pozostałe sekcje okna dialogowego:

| Sekcja | Znaczenie |
|---|---|
| **Lokalizacja** | Gdzie Hyper-V zapisuje pliki maszyny wirtualnej. Opcja **Domyślna** przejmuje folder z ustawień funkcji Hyper-V. Isolarium od razu sprawdza, czy twoje konto ma tam prawo zapisu. |
| **Generacja** | **Generacja 2 (UEFI, zalecana)** dla wszystkich aktualnych systemów; **Generacja 1** tylko dla bardzo starych systemów operacyjnych. Generacji nie można później zmienić. |
| **Pamięć i procesor** | Pamięć przy uruchomieniu w MB i liczba procesorów. Przy włączonej opcji **Użyj pamięci dynamicznej** maszyna wirtualna oddaje nieużywaną pamięć komputerowi. |
| **Dysk twardy** | utworzenie nowego pliku VHDX (rośnie dopiero wraz z zawartością), użycie istniejącego albo na razie brak dysku |
| **Punkty kontrolne** | **Automatyczne punkty kontrolne** tworzą punkt kontrolny przy każdym uruchomieniu (domyślnie: wyłączone). |
| **Sieć i instalacja** | wirtualny *przełącznik* dla sieci oraz **Nośnik instalacyjny**, zwykle plik ISO systemu Windows lub Linux |
| **Zabezpieczenia** | **Bezpieczny rozruch** z szablonem „Microsoft Windows” lub – dla wielu systemów Linux – „Microsoft UEFI Certificate Authority”, a także **Włącz wirtualny moduł TPM** (wymagany dla Windows 11) |

Błędne dane Isolarium od razu zaznacza i wyjaśnia, co należy zmienić.

> **Porada:** Aby maszyna wirtualna miała dostęp do sieci, wybierz w polu **Sieć** przełącznik „Default Switch”. Dzięki temu maszyna wirtualna łączy się z internetem przez twój komputer, nie będąc widoczna w sieci firmowej.

## Uruchamianie i zatrzymywanie maszyny wirtualnej oraz łączenie się z nią {#starting-connecting-to-and-stopping-a-vm}

Wybierz maszynę wirtualną na liście. Pasek narzędzi oferuje wtedy:

| Przycisk | Działanie |
|---|---|
| **Uruchom** | włącza maszynę wirtualną |
| **Zamknij** | prawidłowo zamyka system operacyjny w maszynie wirtualnej (jak „Start” › „Zamknij”) |
| **Wyłącz** | natychmiast wyłącza maszynę wirtualną – jak wyciągnięcie wtyczki. Niezapisane dane w maszynie wirtualnej zostają utracone; dlatego Isolarium prosi o potwierdzenie. |
| **Wstrzymaj** / **Wznów** | zamraża maszynę wirtualną lub pozwala jej działać dalej |
| **Połącz** | otwiera okno maszyny wirtualnej (ekran, klawiatura, mysz) |
| **Usuń** | usuwa maszynę wirtualną (zobacz poniżej) |

Dwukrotne kliknięcie maszyny wirtualnej również otwiera jej okno.

## Punkty kontrolne {#checkpoints}

*Punkt kontrolny* utrwala stan maszyny wirtualnej – jak punkt przywracania. Utwórz go przed aktualizacją lub eksperymentem; jeśli coś pójdzie nie tak, wrócisz do niego.

Punkty kontrolne wybranej maszyny wirtualnej pojawiają się po prawej stronie w sekcji **Punkty kontrolne** w postaci drzewa (zobacz ilustrację przeglądu). Wskazówka „Na nim opiera się bieżący stan maszyny wirtualnej” pokazuje, od którego punktu kontrolnego maszyna wirtualna aktualnie działa dalej.

- **Utwórz** – tworzy nowy punkt kontrolny; Isolarium pyta o nazwę.
- **Zastosuj** – przywraca maszynę wirtualną do wybranego punktu kontrolnego. Wszystkie zmiany od ostatniego punktu kontrolnego zostają przy tym utracone. Jeśli chcesz zachować bieżący stan, utwórz wcześniej nowy punkt kontrolny.
- **Usuń** – usuwa wybrany punkt kontrolny. Bieżący stan maszyny wirtualnej zostaje zachowany, ale nie można już wrócić do tego punktu kontrolnego.

> **Uwaga:** Punkty kontrolne nie zastępują kopii zapasowej. Są przechowywane obok dysku twardego maszyny wirtualnej i zostają utracone razem z nim.

## Usuwanie maszyny wirtualnej {#deleting-a-vm}

Wybierz maszynę wirtualną i kliknij **Usuń** na pasku narzędzi.

![Przed usunięciem Isolarium prosi o potwierdzenie; bez zaznaczenia pola dyski twarde zostają zachowane.](../images/en/05-vm-loeschen.png){width=11cm}

Isolarium usuwa maszynę wirtualną i jej punkty kontrolne z funkcji Hyper-V. **Wirtualne dyski twarde zostają zachowane**, chyba że wyraźnie zaznaczysz pole **Usuń też trwale wirtualne dyski twarde**. Okno dialogowe pokazuje wtedy dokładnie, które pliki zostaną usunięte – trwale, a nie do Kosza. Jeśli maszyna wirtualna nadal działa, przed usunięciem zostanie wyłączona.

## Importowanie eksportu Hyper-V {#importing-a-hyper-v-export}

Maszynę wirtualną, którą zapisano poleceniem **Eksportuj** w Menedżerze funkcji Hyper-V (na przykład na innym komputerze), przywrócisz za pomocą polecenia **Nowy** › **Maszyna wirtualna** › **Importuj eksport Hyper-V …**. Najpierw wybierz folder eksportu.

![Import eksportu Hyper-V z kopiowaniem, nową nazwą i wyborem sieci.](../images/en/11-hyperv-import.png){width=13cm}

- **Kopiuj z nowym identyfikatorem (zalecane)** – pliki zostaną skopiowane do folderów domyślnych funkcji Hyper-V. Eksport pozostaje niezmieniony i można go zaimportować ponownie.
- **Zarejestruj w miejscu** – nic nie jest kopiowane; maszyna wirtualna działa bezpośrednio z folderu eksportu. Jest to szybkie i oszczędza miejsce, ale folderu nie wolno potem przenosić ani usuwać.

Jeśli nazwa już istnieje, Isolarium proponuje wolną. Jeśli brakuje przełącznika, z którym maszyna wirtualna była połączona w eksporcie, wybierz w sekcji **Karty sieciowe** istniejący przełącznik lub „Brak sieci”. Przed importem Hyper-V sprawdza, czy maszyna wirtualna może działać na tym komputerze (**Sprawdzenie (Compare-VM)**). Przyciskiem **Importuj** rozpoczniesz import; w zależności od rozmiaru trwa to kilka minut.
