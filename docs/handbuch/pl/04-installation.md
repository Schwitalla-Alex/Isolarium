# Instalacja {#installation}

Isolarium jest dostępne w dwóch postaciach. Obie znajdziesz na stronie wydań projektu:

**<https://github.com/Schwitalla-Alex/Isolarium/releases/latest>**

| Plik | Do czego |
|---|---|
| `Isolarium-<Version>-Setup.exe` (również jako `Isolarium-Setup.exe`) | **Program instalacyjny (zalecany).** Jeden plik, instaluje Isolarium dla twojego konta użytkownika. |
| `Isolarium-<Version>-win-x64.zip` | **Bez instalacji (wersja przenośna).** Wyodrębnij i uruchom. |

Zamiast `<Version>` nazwa pliku zawiera numer wersji, na przykład `0.2.3`.

## Sprawdzanie pobranego pliku (zalecane) {#verifying-the-download-recommended}

Obok każdego pliku na stronie wydań znajduje się *suma kontrolna* (SHA-256). Pozwala ona stwierdzić, że plik dotarł do ciebie kompletny i niezmieniony:

1. Otwórz folder z pobranym plikiem w Eksploratorze plików.
2. Kliknij prawym przyciskiem myszy puste miejsce w folderze i wybierz **Otwórz w terminalu**.
3. Wpisz następujące polecenie (z nazwą twojego pliku) i naciśnij klawisz Enter:

   ```
   Get-FileHash .\Isolarium-0.2.3-Setup.exe -Algorithm SHA256
   ```

4. Porównaj wyświetlony długi ciąg znaków (*skrót*, ang. hash) z wartością na stronie wydań lub w pliku `….sha256`. Jeśli są zgodne, wszystko jest w porządku.

## Program instalacyjny (instalator) {#installer-setup}

Instalator **nie wymaga uprawnień administratora**: Isolarium jest instalowane tylko dla twojego konta użytkownika. Nie zmienia on żadnych maszyn wirtualnych, dysków, punktów kontrolnych ani przełączników.

![Instalator zaczyna się od powitania i wyboru języka.](../images/en/15-setup-willkommen.png){width=13cm}

1. **Witamy:** Uruchom `Isolarium-<Version>-Setup.exe`. Instalator wyświetla się w języku twojego systemu Windows. W polu **Język** możesz wybrać inny; przy nowej instalacji obowiązuje on również dla Isolarium. Kliknij **Dalej**.
2. **Sprawdzanie systemu:** Instalator pokazuje, co jest dostępne na twoim komputerze: wersja systemu Windows, Hyper-V, Piaskownica systemu Windows i członkostwo w grupie „Administratorzy funkcji Hyper-V”. Sprawdzanie niczego nie zmienia, a instalacja jest możliwa w każdym przypadku.

   ![Sprawdzanie systemu pokazuje, czy funkcja Hyper-V i Piaskownica systemu Windows są dostępne.](../images/en/16-setup-systempruefung.png){width=13cm}

   Jeśli twoje konto nie jest jeszcze członkiem grupy, instalator oferuje pole wyboru **Dodaj moje konto do grupy „Administratorzy funkcji Hyper-V”**. Jeśli je zaznaczysz, po instalacji pojawi się jednorazowo monit funkcji Kontrola konta użytkownika. Członkostwo zaczyna działać dopiero po wylogowaniu się z systemu Windows i ponownym zalogowaniu.
3. **Folder instalacji:** Domyślnie jest to `%LOCALAPPDATA%\Programs\Isolarium` (folder w twoim profilu użytkownika). Najlepiej go zachowaj.
4. **Opcje:** Wybierz, czy mają zostać utworzone skróty w menu Start i na pulpicie. Podsumowanie pokazuje jeszcze raz wszystkie ustawienia. Kliknij **Zainstaluj**.
5. **Gotowe:** Po kilku sekundach Isolarium jest zainstalowane i pojawia się w obszarze **Ustawienia** › **Aplikacje** › **Zainstalowane aplikacje**. Przyciskiem **Zakończ** zamkniesz instalator.

## Aktualizacja do nowej wersji {#updating-to-a-new-version}

Pobierz instalator nowej wersji i uruchom go. Rozpozna on istniejącą instalację i zastąpi pliki programu. **Twoje ustawienia i profile piaskownicy zostaną zachowane.** Wcześniej zamknij Isolarium – instalator przypomni o tym, jeśli program nadal działa.

## Wersja przenośna (ZIP) {#portable-version-zip}

1. Pobierz `Isolarium-<Version>-win-x64.zip` i sprawdź sumę kontrolną jak opisano powyżej.
2. Kliknij prawym przyciskiem myszy plik ZIP i wybierz **Wyodrębnij wszystko...**. Wybierz folder, na przykład `C:\Tools\Isolarium`.
3. Uruchom `Isolarium.exe` w wyodrębnionym folderze. Nie uruchamiaj programu bezpośrednio z pliku ZIP.

Instalator i wersja ZIP korzystają z tego samego folderu danych. Możesz więc w każdej chwili przejść z jednej wersji na drugą bez utraty ustawień.

## Ostrzeżenie „System Windows ochronił ten komputer” {#warning-windows-protected-your-pc}

Isolarium i instalator nie mają podpisu cyfrowego. Dlatego przy pierwszym uruchomieniu system Windows może wyświetlić niebieski komunikat **System Windows ochronił ten komputer** (SmartScreen). Kliknij wtedy **Więcej informacji**, a następnie **Uruchom mimo to** – ale tylko wtedy, gdy suma kontrolna pliku jest zgodna z sumą na stronie wydań.
