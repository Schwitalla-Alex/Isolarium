# Dezinstalacja i folder danych {#uninstalling-and-the-data-folder}

## Odinstalowywanie Isolarium {#uninstalling-isolarium}

Jeśli Isolarium zainstalowano za pomocą instalatora, usuniesz je jak każdy inny program:

1. Otwórz **Ustawienia** › **Aplikacje** › **Zainstalowane aplikacje**.
2. Przy pozycji **Isolarium** kliknij przycisk **Więcej** (trzy kropki) i wybierz **Odinstaluj**.

![Dezinstalacja pyta, czy usunąć również dane Isolarium.](../images/en/18-deinstallation.png){width=13cm}

Twoje dane w folderze danych zostają zachowane, chyba że zaznaczysz pole **Usuń również dane Isolarium** i potwierdzisz to po raz drugi.

Jeśli Isolarium jest zainstalowane **dla wszystkich użytkowników**, podczas dezinstalacji system Windows prosi o uprawnienia administratora. Isolarium znika wtedy dla wszystkich kont użytkowników. Zaznaczenie pola powoduje usunięcie tylko twoich własnych danych; dane innych użytkowników zostają zachowane. Jeśli Isolarium nadal działa – także na innym zalogowanym koncie użytkownika – dezinstalacja niczego nie zmienia i podaje przyczynę.

> **Uwaga:** Nawet wtedy dezinstalacja **nigdy** nie usuwa wirtualnych dysków twardych ani plików maszyn wirtualnych (`.vhdx`, `.vhd`, `.avhdx`, `.vmcx` …) i niczego nie zmienia w funkcji Hyper-V. Twoje maszyny wirtualne, punkty kontrolne, przełączniki i obrazy systemu pozostają bez zmian. Członkostwo w grupie „Administratorzy funkcji Hyper-V” również zostaje zachowane.

Wersję przenośną (ZIP) usuniesz, usuwając jej folder – oraz, jeśli chcesz, folder danych.

## Folder danych {#the-data-folder}

Isolarium zapisuje wszystko, co ustawisz, w folderze

`%LOCALAPPDATA%\Isolarium`

Otworzysz go, wpisując ten wiersz w pasku adresu Eksploratora plików. Znajdują się w nim:

| Plik lub folder | Zawartość |
|---|---|
| `Sandbox\Profile` | twoje profile piaskownicy jako pliki `.wsb` |
| `einstellungen.json` | wybrany język |
| `systemabbilder.json` | lista obrazów systemu w przeglądzie (same obrazy znajdują się tam, gdzie je utworzono) |
| `systemabbild.json`, `uebernahme.json` | ostatnio używane ustawienia okien dialogowych |
| `Logs` | dzienniki do diagnozowania błędów |

Pliki tymczasowe znajdują się w `%TEMP%\Isolarium`. Pliki programu z instalacji znajdują się oddzielnie w `%LOCALAPPDATA%\Programs\Isolarium` (tylko dla mnie) lub w `C:\Program Files\Isolarium` (dla wszystkich użytkowników). Każde konto użytkownika ma własny folder danych.

> **Porada:** Usuń folder danych, jeśli chcesz przywrócić Isolarium do stanu początkowego. Jeśli chcesz zachować swoje profile, najpierw utwórz kopię zapasową folderu `Sandbox\Profile`.
