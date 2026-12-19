# Często zadawane pytania {#frequently-asked-questions}

**Czy Isolarium jest płatne?**
Nie. Isolarium to wolne oprogramowanie na licencji Apache 2.0 i pozostanie bezpłatne – bez reklam i bez subskrypcji.

**Czy Isolarium działa w systemie Windows 11 Home?**
Nie. Windows 11 Home nie zawiera ani funkcji Hyper-V, ani Piaskownicy systemu Windows. Isolarium można wprawdzie zainstalować, ale nie może ono tam niczym zarządzać.

**Czy potrzebuję uprawnień administratora?**
Do instalacji „Tylko dla mnie” nie; instalacja „Dla wszystkich użytkowników” jednorazowo o nie prosi. Do pracy z maszynami wirtualnymi potrzebujesz albo uprawnień administratora, albo członkostwa w grupie „Administratorzy funkcji Hyper-V” (zalecane). Piaskownica działa bez jednego i drugiego.

**Czy Isolarium zmienia moje istniejące maszyny wirtualne?**
Tylko wtedy, gdy wyraźnie to polecisz, na przykład za pomocą poleceń **Uruchom**, **Zastosuj punkt kontrolny** lub **Usuń**. Przed każdym krokiem, który coś usuwa lub nadpisuje, Isolarium prosi o potwierdzenie.

**Czy mogę nadal korzystać z Menedżera funkcji Hyper-V?**
Tak. Isolarium pracuje z tymi samymi maszynami wirtualnymi co Menedżer funkcji Hyper-V. Zmiany wprowadzone w jednym z tych programów są widoczne w drugim po następnym odświeżeniu.

**Czym różni się maszyna wirtualna od piaskownicy?**
Maszyna wirtualna to trwały komputer: to, co w niej zainstalujesz, zostaje zachowane. Może mieć dowolny system operacyjny. Piaskownica to zawsze świeży system Windows, który po zatrzymaniu znika bez śladu – idealny do jednorazowych, ryzykownych zadań.

**Czy moje pliki z piaskownicy zostaną zachowane?**
Tylko wtedy, gdy zapiszesz je w folderze udostępnionym **z dostępem do zapisu**. Wszystko inne znika po zatrzymaniu piaskownicy.

**Czy mogę uruchomić dwie piaskownice jednocześnie?**
Nie, system Windows pozwala na uruchomienie tylko jednej piaskownicy naraz.

**Gdzie Isolarium zapisuje moje ustawienia?**
W folderze `%LOCALAPPDATA%\Isolarium`. Zobacz rozdział [Dezinstalacja i folder danych](#uninstalling-and-the-data-folder).

**Czy mogę nosić Isolarium na pendrivie?**
Wersja przenośna (ZIP) działa bez instalacji. Ustawienia są jednak zawsze przechowywane w profilu użytkownika na danym komputerze.

**Czy Isolarium wysyła dane do internetu?**
Nie. Isolarium nie zawiera telemetrii. Łączy się z internetem tylko wtedy, gdy samodzielnie coś zainicjujesz – na przykład polecenie **Zgłoś błąd tłumaczenia** (otwiera przeglądarkę) lub instalację Disk2vhd albo qemu-img za pomocą winget.

**Czy Isolarium jest dostępne również po polsku?**
Tak – Isolarium jest dostępne w 25 językach, w tym po polsku (tłumaczenie maszynowe) i po angielsku (sprawdzone ręcznie). Język możesz zmienić w prawym dolnym rogu paska stanu (zobacz rozdział [Języki](#languages)).
