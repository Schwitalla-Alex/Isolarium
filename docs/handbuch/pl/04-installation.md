# Instalacja {#installation}

Isolarium jest dostępne w dwóch postaciach. Obie znajdziesz na stronie wydań projektu:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Plik | Do czego |
|---|---|
| `Isolarium-<Version>-Setup.exe` (również jako `Isolarium-Setup.exe`) | **Program instalacyjny (zalecany).** Jeden plik, instaluje Isolarium tylko dla twojego konta użytkownika albo dla wszystkich użytkowników komputera. |
| `Isolarium-<Version>-win-x64.zip` | **Bez instalacji (wersja przenośna).** Wyodrębnij i uruchom. |

Zamiast `<Version>` nazwa pliku zawiera numer wersji, na przykład `0.3.0`.

## Sprawdzanie pobranego pliku (zalecane) {#verifying-the-download-recommended}

Obok każdego pliku na stronie wydań znajduje się *suma kontrolna* (SHA-256). Pozwala ona stwierdzić, że plik dotarł do ciebie kompletny i niezmieniony:

1. Otwórz folder z pobranym plikiem w Eksploratorze plików.
2. Kliknij prawym przyciskiem myszy puste miejsce w folderze i wybierz **Otwórz w terminalu**.
3. Wpisz następujące polecenie (z nazwą twojego pliku) i naciśnij klawisz Enter:

   ```
   Get-FileHash .\Isolarium-0.3.0-Setup.exe -Algorithm SHA256
   ```

4. Porównaj wyświetlony długi ciąg znaków (*skrót*, ang. hash) z wartością na stronie wydań lub w pliku `….sha256`. Jeśli są zgodne, wszystko jest w porządku.

## Program instalacyjny (instalator) {#installer-setup}

Sam instalator działa bez uprawnień administratora. Nie zmienia on żadnych maszyn wirtualnych, dysków, punktów kontrolnych ani przełączników.

![Instalator zaczyna się od powitania i wyboru języka.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Witamy:** Uruchom `Isolarium-<Version>-Setup.exe`. Instalator wyświetla się w języku twojego systemu Windows. W polu **Język** możesz wybrać inny; przy nowej instalacji obowiązuje on również dla Isolarium. Kliknij **Dalej**.
2. **Sprawdzanie systemu:** Instalator pokazuje, co jest dostępne na twoim komputerze: wersja systemu Windows, Hyper-V, Piaskownica systemu Windows i członkostwo w grupie „Administratorzy funkcji Hyper-V”. Sprawdzanie niczego nie zmienia, a instalacja jest możliwa w każdym przypadku.

   ![Sprawdzanie systemu pokazuje, czy funkcja Hyper-V i Piaskownica systemu Windows są dostępne.](../images/en/16-setup-systempruefung.png){width=13cm}

   Jeśli twoje konto nie jest jeszcze członkiem grupy, instalator oferuje pole wyboru **Dodaj moje konto do grupy „Administratorzy funkcji Hyper-V”**. Jeśli je zaznaczysz, po instalacji pojawi się jednorazowo monit funkcji Kontrola konta użytkownika. Członkostwo zaczyna działać dopiero po wylogowaniu się z systemu Windows i ponownym zalogowaniu.
3. **Typ instalacji i folder:** Wybierz, dla kogo ma zostać zainstalowane Isolarium (zobacz poniżej).

   ![Na tej stronie wybierasz „Tylko dla mnie” lub „Dla wszystkich użytkowników”.](../images/en/20-setup-installationsart.png){width=13cm}

4. **Opcje:** Wybierz, czy mają zostać utworzone skróty w menu Start i na pulpicie. Podsumowanie pokazuje jeszcze raz wszystkie ustawienia. Kliknij **Zainstaluj**.
5. **Gotowe:** Po kilku sekundach Isolarium jest zainstalowane i pojawia się w obszarze **Ustawienia** › **Aplikacje** › **Zainstalowane aplikacje**. Przyciskiem **Zakończ** zamkniesz instalator.

### Tylko dla mnie czy dla wszystkich użytkowników? {#just-for-me-or-for-all-users}

| Typ instalacji | Folder | Co to oznacza |
|-----|------------|--------|
| **Tylko dla mnie** (wybrane domyślnie) | `%LOCALAPPDATA%\Programs\Isolarium` (w twoim profilu użytkownika, można zmienić) | Uprawnienia administratora nie są potrzebne. Isolarium jest dostępne tylko dla twojego konta użytkownika. |
| **Dla wszystkich użytkowników** | `C:\Program Files\Isolarium` (stały) | Isolarium jest dostępne dla wszystkich kont użytkowników komputera. Tylko administratorzy mogą zmieniać pliki programu. Podczas instalacji system Windows jednorazowo prosi o uprawnienia administratora. |

**Dla wszystkich użytkowników** to bezpieczniejszy wybór, jeśli Isolarium ma czasem działać z uprawnieniami administratora: folder w twoim profilu użytkownika mogłyby zmienić również inne programy bez uprawnień administratora (zobacz rozdział [Pierwsze uruchomienie i uprawnienia](#first-start-and-permissions)).

Przy opcji **Dla wszystkich użytkowników** (oraz przy dodawaniu konta do grupy) monit funkcji Kontrola konta użytkownika wskazuje program **Windows PowerShell** firmy Microsoft. Jest to zamierzone: Windows PowerShell najpierw kopiuje instalator do folderu, który mogą zmieniać tylko administratorzy, i dopiero stamtąd uruchamia go z uprawnieniami administratora. Dzięki temu żaden plik z twojego folderu Pobrane nie może zostać załadowany z uprawnieniami administratora. Wcześniej sprawdza, czy kopia dokładnie odpowiada uruchomionemu przez ciebie instalatorowi; jeśli plik został w międzyczasie zmieniony, przerywa działanie, niczego nie instalując. Podsumowanie przed kliknięciem **Zainstaluj** informuje o tym monicie.

Jeśli Isolarium jest już zainstalowane **tylko dla ciebie** i wybierzesz **Dla wszystkich użytkowników**, instalator zaproponuje usunięcie dotychczasowej instalacji. Twoje ustawienia i profile piaskownicy zostaną zachowane. Jeśli zachowasz obie, twoja własna instalacja będzie się nazywać w menu Start „Isolarium (tylko dla mnie)”.

## Aktualizacja do nowej wersji {#updating-to-a-new-version}

Pobierz instalator nowej wersji i uruchom go. Rozpozna on istniejącą instalację wraz z jej typem i zastąpi pliki programu w tym samym folderze. **Twoje ustawienia i profile piaskownicy zostaną zachowane.**

Instalator najpierw w całości wyodrębnia nową wersję i dopiero potem wymienia pliki. Jeśli coś pójdzie nie tak, poprzednia wersja wraca w niezmienionej postaci.

Wcześniej zamknij Isolarium. Jeśli Isolarium nadal działa – także na innym zalogowanym koncie użytkownika – instalator niczego nie zmienia i podaje przyczynę.

## Wersja przenośna (ZIP) {#portable-version-zip}

1. Pobierz `Isolarium-<Version>-win-x64.zip` i sprawdź sumę kontrolną jak opisano powyżej.
2. Kliknij prawym przyciskiem myszy plik ZIP i wybierz **Wyodrębnij wszystko...**. Wybierz folder, na przykład `C:\Tools\Isolarium`.
3. Uruchom `Isolarium.exe` w wyodrębnionym folderze. Nie uruchamiaj programu bezpośrednio z pliku ZIP.

Instalator i wersja ZIP korzystają z tego samego folderu danych. Możesz więc w każdej chwili przejść z jednej wersji na drugą bez utraty ustawień.

## Ostrzeżenie „System Windows ochronił ten komputer” {#warning-windows-protected-your-pc}

Isolarium i instalator nie mają podpisu cyfrowego. Dlatego przy pierwszym uruchomieniu system Windows może wyświetlić niebieski komunikat **System Windows ochronił ten komputer** (SmartScreen). Kliknij wtedy **Więcej informacji**, a następnie **Uruchom mimo to** – ale tylko wtedy, gdy suma kontrolna pliku jest zgodna z sumą na stronie wydań.

## Instalacja cicha (dla administratorów) {#silent-installation-for-administrators}

Na potrzeby dystrybucji oprogramowania i skryptów instalator działa także bez okna. Wynik jest zwracany w kodzie zakończenia.

```
Isolarium-Setup.exe --silent [--all-users] [--no-start-menu-shortcut] [--no-desktop-shortcut] [--language pl] [--log C:\Path\setup.log]
```

| Parametr | Działanie |
|---|---|
| `--silent` | Instalacja lub aktualizacja bez okna. Bez innych parametrów: tylko dla konta, które wykonuje polecenie. |
| `--all-users` | Dla wszystkich użytkowników, w folderze `C:\Program Files\Isolarium`. Polecenie musi w tym celu działać już z uprawnieniami administratora (na przykład jako SYSTEM w systemie dystrybucji oprogramowania); bez okna nie pojawia się monit funkcji Kontrola konta użytkownika. |
| `--no-start-menu-shortcut` | Bez skrótu w menu Start. |
| `--no-desktop-shortcut` | Bez skrótu na pulpicie. |
| `--language <code>` | Język dziennika i skrótów, na przykład `pl` lub `en`. Jeśli konto wykonujące polecenie nie ma jeszcze ustawień, Isolarium uruchomi się na nim również w tym języku. Bez tego parametru obowiązuje język systemu Windows. |
| `--log <file>` | Zapisuje wynik i komunikat w tym pliku. |

Dezinstalacja również może przebiegać w trybie cichym, za pomocą deinstalatora w folderze programu:

```
"C:\Program Files\Isolarium\Isolarium.Setup.exe" --uninstall --silent --all-users [--log C:\Path\uninstall.log]
```

Bez `--all-users` polecenie usuwa instalację „tylko dla mnie” konta, które wykonuje polecenie. Cicha dezinstalacja nigdy nie usuwa danych użytkowników.

**Kody zakończenia:**

| Kod | Znaczenie |
|---|---|
| `0` | Powodzenie. |
| `10` | Isolarium nadal działa (na koncie wykonującym polecenie). Niczego nie zmieniono. |
| `11` | Isolarium nadal działa na innym zalogowanym koncie użytkownika. Niczego nie zmieniono. |
| `12` | Nie znaleziono instalacji (dezinstalacja). |
| `13` | Brak pakietu instalacyjnego lub pakiet jest uszkodzony – na przykład zamiast instalatora uruchomiono deinstalator. |
| `14` | Brak prawa zapisu w folderze instalacji. |
| `15` | Nie można użyć folderu instalacji (na przykład obcy folder, który nie jest pusty). |
| `16` | Plik instalatora został zmieniony podczas monitu funkcji Kontrola konta użytkownika; ze względów bezpieczeństwa nic nie zostało zainstalowane (tylko z oknem). |
| `87` | Nieznane lub niedozwolone parametry. |
| `740` | „Dla wszystkich użytkowników” bez uprawnień administratora. |
| `1223` | Monit funkcji Kontrola konta użytkownika został odrzucony (tylko z oknem). |
| `1603` | Inny błąd; szczegóły w dzienniku (`--log`). |
| `1618` | Działa już inny instalator Isolarium. |

> **Zabezpieczenia:** Uruchamiaj cichą instalację dla wszystkich użytkowników tylko z folderu, który mogą zmieniać wyłącznie administratorzy – nie z folderu Pobrane na koncie użytkownika. W przeciwnym razie umieszczona tam obca biblioteka DLL mogłaby zostać załadowana z uprawnieniami administratora. Systemy dystrybucji oprogramowania działające jako SYSTEM zwykle już spełniają ten warunek.
