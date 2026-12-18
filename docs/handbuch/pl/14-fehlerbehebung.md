# Rozwiązywanie problemów {#troubleshooting}

## Odczytywanie komunikatów o błędach {#reading-error-messages}

Gdy coś pójdzie nie tak, Isolarium wyświetla komunikat, który zrozumiałymi słowami wyjaśnia przyczynę i mówi, co możesz zrobić. Po kliknięciu **Pokaż szczegóły** widzisz dodatkowo tekst techniczny i pasujące wpisy z dziennika zdarzeń funkcji Hyper-V. **Kopiuj** umieszcza wszystko w schowku – przydatne, gdy szukasz pomocy lub zgłaszasz błąd.

Nieoczekiwane błędy Isolarium zapisuje ponadto w pliku dziennika w folderze `%LOCALAPPDATA%\Isolarium\Logs`.

## Częste problemy i rozwiązania {#common-problems-and-solutions}

| Problem | Przyczyna i rozwiązanie |
|---|---|
| Przy uruchomieniu pojawia się „Brak uprawnień do Hyper-V”. | Twoje konto nie jest ani administratorem, ani członkiem grupy „Administratorzy funkcji Hyper-V” – albo członkostwo jeszcze nie działa. Raz wyloguj się z systemu Windows i zaloguj ponownie. Zobacz rozdział [Pierwsze uruchomienie i uprawnienia](#first-start-and-permissions). |
| W przeglądzie nie pojawiają się żadne maszyny wirtualne. | Funkcja Hyper-V nie jest włączona albo Isolarium działa bez potrzebnych uprawnień („Kontynuuj mimo to”). Sprawdź pasek stanu w lewym dolnym rogu i rozdział [Wymagania systemowe](#system-requirements). |
| Maszyna wirtualna się nie uruchamia: „za mało pamięci”. | Zmniejsz pamięć maszyny wirtualnej, zatrzymaj inne maszyny wirtualne lub piaskownicę albo zamknij programy zużywające dużo pamięci. |
| Maszyna wirtualna się uruchamia, ale pokazuje tylko „No operating system was loaded” lub nie startuje. | Nie włożono nośnika instalacyjnego albo bezpieczny rozruch nie pasuje do systemu gościa. Dla systemu Linux wybierz szablon „Microsoft UEFI Certificate Authority” lub wyłącz bezpieczny rozruch. |
| Nie można zainstalować Windows 11 w maszynie wirtualnej („Ten komputer nie spełnia wymagań”). | Maszyna wirtualna potrzebuje generacji 2, bezpiecznego rozruchu, wirtualnego modułu TPM i co najmniej 4 GB pamięci. Najprościej utworzyć ją za pomocą przycisku **Ustawienia dla Windows 11**. |
| Maszyna wirtualna nie ma dostępu do internetu. | Nie przypisano jej przełącznika. W Menedżerze funkcji Hyper-V lub podczas tworzenia wybierz w polu **Sieć** przełącznik „Default Switch”. |
| Piaskownica się nie uruchamia, profil pokazuje błąd. | Przeczytaj wynik sprawdzenia w profilu: zwykle brakuje folderu udostępnionego, dysk sieciowy jest odłączony lub ustawiono za dużo pamięci. Usuń błąd i kliknij **Sprawdź ponownie**. |
| „Piaskownica już działa (…) – najpierw ją zatrzymaj.” | System Windows pozwala na uruchomienie tylko jednej piaskownicy naraz. Zatrzymaj działającą za pomocą przycisku **Zatrzymaj** na pasku stanu. |
| Okno piaskownicy jest zamknięte, ale komputer nadal działa wolno. | Piaskownica działa dalej w tle. Zatrzymaj ją przyciskiem **Zatrzymaj** na pasku stanu. |
| Obraz systemu: „Disk2vhd dostępny – Błąd”. | Disk2vhd nie jest zainstalowany. Kliknij **Zainstaluj Disk2vhd (winget)**, a następnie **Sprawdź ponownie**. |
| Przenoszenie: nie można przekonwertować pliku `.vdi` lub `.vmdk`. | Brakuje narzędzia qemu-img. Isolarium proponuje jego instalację; następnie **Sprawdź ponownie**. |
| Przy uruchomieniu system Windows wyświetla komunikat „System Windows ochronił ten komputer”. | Isolarium nie ma podpisu cyfrowego. Zobacz rozdział [Instalacja](#installation), sekcja dotycząca ostrzeżenia SmartScreen. |

## Zgłaszanie błędu {#reporting-a-problem}

Jeśli nic z tego nie pomaga, zgłoś błąd za pośrednictwem *Issues* projektu w serwisie GitHub (zobacz rozdział [Licencja, ochrona danych i kontakt](#license-privacy-and-contact)). Pomocne są:

- wersja z menu **Pomoc** › **Informacje o Isolarium**,
- co zrobiono i co się stało zamiast oczekiwanego wyniku,
- tekst komunikatu o błędzie (przycisk **Kopiuj**).

> **Uwaga:** Komunikaty o błędach i dzienniki mogą zawierać nazwy użytkowników, komputerów lub folderów. Przed opublikowaniem sprawdź tekst i zastąp dane osobowe. Do zrzutów ekranu możesz uruchomić Isolarium z parametrem `--screenshot`; wtedy samo zastąpi ono te dane symbolami zastępczymi.
