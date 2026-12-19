# Pierwsze uruchomienie i uprawnienia {#first-start-and-permissions}

Uruchom Isolarium z menu Start lub za pomocą skrótu na pulpicie.

W systemie Windows funkcją Hyper-V mogą sterować tylko dwie grupy użytkowników:

- **administratorzy** – wtedy Isolarium musi działać „jako administrator”, a funkcja Kontrola konta użytkownika wyświetla monit przy każdym uruchomieniu, lub
- członkowie grupy **„Administratorzy funkcji Hyper-V”** – wtedy Isolarium uruchamia się zupełnie normalnie, bez monitu.

Zalecanym sposobem jest grupa. Najprościej dodać swoje konto w instalatorze (pole wyboru podczas sprawdzania systemu, zobacz rozdział [Instalacja](#installation)), a następnie raz wylogować się z systemu Windows i zalogować ponownie.

## Komunikat „Brak uprawnień do Hyper-V” {#the-no-permission-for-hyper-v-message}

Jeśli przy uruchomieniu brakuje uprawnień, Isolarium wyświetla ten komunikat:

![Bez uprawnień do Hyper-V Isolarium przy uruchomieniu wyjaśnia, co należy zrobić.](../images/en/17-rechte-fenster.png){width=12cm}

Masz trzy możliwości:

- **Uruchom ponownie jako administrator** – Isolarium uruchamia się ponownie z uprawnieniami administratora; system Windows prosi o twoją zgodę.
- **Kontynuuj mimo to** – Isolarium otwiera się bez dostępu do funkcji Hyper-V. Z profili piaskownicy i obrazów systemu możesz mimo to korzystać; maszyny wirtualne nie są wyświetlane.
- **Zakończ** – Isolarium zostaje zamknięte.

> **Zalecenie:** Jeśli Isolarium jest zainstalowane tylko dla twojego konta użytkownika (instalator z opcją „Tylko dla mnie” lub wersja ZIP we własnym folderze), komunikat zaleca grupę zamiast uprawnień administratora. Powód: folder programu mogłyby zmienić również inne programy bez uprawnień administratora – po uruchomieniu z uprawnieniami administratora taka zmiana działałaby z pełnymi uprawnieniami. W takim przypadku uruchom ponownie instalator i zaznacz w nim pole wyboru dla grupy. Możesz też zainstalować Isolarium za pomocą instalatora z opcją **Dla wszystkich użytkowników**: wtedy tylko administratorzy mogą zmieniać pliki programu (zobacz rozdział [Instalacja](#installation)).

> **Porada:** Jeśli właśnie dodano cię do grupy, a komunikat mimo to się pojawia, raz wyloguj się z systemu Windows i zaloguj ponownie. Dopiero wtedy członkostwo zaczyna obowiązywać.

Na komputerach firmowych o tym, kto zostaje członkiem grupy, decyduje zwykle dział IT.
