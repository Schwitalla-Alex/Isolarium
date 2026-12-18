# Piaskownica systemu Windows {#windows-sandbox}

Piaskownica systemu Windows to świeży, pusty system Windows w oknie. Wszystko, co w niej robisz, znika po jej zatrzymaniu – programy, pliki, ustawienia. Dlatego nadaje się do otwarcia pliku z nieznanego źródła lub wypróbowania programu bez zmieniania twojego własnego systemu Windows.

W Isolarium tworzysz w tym celu **profile piaskownicy**. Profil określa, które foldery twojego komputera piaskownica może widzieć, czy ma dostęp do internetu i ile pamięci otrzymuje. Profile są zapisywane jako pliki `.wsb` i można je uruchamiać także dwukrotnym kliknięciem w Eksploratorze plików.

![Wybrany profil piaskownicy w przeglądzie wraz z jego szczegółami.](../images/en/06-sandbox-details.png)

1. **Uruchom** (Start) – sprawdza profil i uruchamia piaskownicę.
2. **Edytuj** (Edit) – otwiera profil do zmiany (tak samo jak dwukrotne kliknięcie profilu).

Szczegóły po prawej stronie pokazują foldery udostępnione, dostęp do internetu, pamięć, włączone urządzenia, ewentualne polecenie logowania oraz lokalizację pliku profilu.

## Tworzenie i edytowanie nowego profilu {#creating-and-editing-a-profile}

Wybierz **Nowy** › **Piaskownica** › **Nowy profil …** albo wybierz istniejący profil i kliknij **Edytuj**.

![Profil piaskownicy z dwoma folderami udostępnionymi.](../images/en/07-sandbox-profil.png){width=13cm}

**Nazwa profilu** – pod tą nazwą profil pojawia się w przeglądzie.

**Foldery udostępnione** – foldery twojego komputera, które pojawiają się w piaskownicy na pulpicie:

1. **Dodaj folder …** (Add folder …) udostępnia folder.
2. **Dodaj dysk …** (Add drive …) udostępnia cały dysk, także dysk USB lub dysk sieciowy. Dyski sieciowe są mapowane przez ścieżkę serwera.
3. **Dostęp do zapisu** (Write access) – nowe foldery udostępnione są zawsze **tylko do odczytu**: programy w piaskownicy mogą otwierać pliki, ale nie mogą ich zmieniać ani usuwać. Zaznacz to pole tylko tam, gdzie piaskownica naprawdę musi zapisywać, na przykład w przypadku folderu na wyniki. Isolarium zwraca uwagę na każdy folder udostępniony z dostępem do zapisu.

Ikoną kosza usuniesz folder udostępniony. Pliki na twoim komputerze pozostają przy tym niezmienione.

**Ustawienia** – **Dostęp do internetu** (piaskownica ma dostęp do internetu i sieci; dla folderów udostępnionych nie jest to potrzebne) oraz **Pamięć (MB)**.

**Zaawansowane** (Advanced) – rozwija dalsze ustawienia:

![Zaawansowane ustawienia profilu piaskownicy.](../images/en/08-sandbox-erweitert.png){width=13cm}

| Ustawienie | Znaczenie | Domyślnie |
|---|---|---|
| **Schowek** | kopiowanie i wklejanie między twoim komputerem a piaskownicą | wł. |
| **Drukarka** | drukarki twojego komputera w piaskownicy | wył. |
| **Mikrofon**, **Kamera** | programy w piaskownicy mogą z nich korzystać | wył. |
| **Karta graficzna (vGPU)** | szybciej, ale słabsza izolacja | wył. |
| **Polecenie po zalogowaniu** | program, który uruchamia się automatycznie po starcie. Plik musi znajdować się w folderze udostępnionym i być podany ze ścieżką *w piaskownicy*. Jeśli pole pozostanie puste, pierwszy folder udostępniony otworzy się w Eksploratorze plików. | puste |

W dolnej części okna dialogowego znajduje się **Wynik sprawdzenia** (numer 2 na ilustracji: **Sprawdź ponownie** (Check again)). Przyciskiem **Zapisz** zapiszesz profil, a przyciskiem **Zapisz i uruchom** od razu uruchomisz piaskownicę.

## Sprawdzanie przed uruchomieniem {#the-check-before-starting}

Isolarium sprawdza profil przy każdej zmianie, przy podłączeniu lub odłączeniu dysku oraz co dziesięć sekund – bez zawieszania okna.

- Komunikaty typu **Błąd** blokują uruchomienie, na przykład folder udostępniony, który już nie istnieje, odłączony dysk sieciowy, nieosiągalny serwer, więcej pamięci, niż jest zainstalowane, lub ustawienie zablokowane przez zasady grupy. Każdy komunikat mówi, jak usunąć błąd.
- **Ostrzeżenia** pozwalają na uruchomienie po potwierdzeniu, na przykład w przypadku dostępu do zapisu do folderu udostępnionego, dysku sieciowego lub dysku USB.

## Gdy piaskownica działa {#while-the-sandbox-is-running}

Jednocześnie może działać zawsze tylko **jedna** piaskownica. Pasek stanu Isolarium pokazuje działającą piaskownicę i oferuje przyciski **Zatrzymaj** i **Otwórz okno**.

> **Uwaga:** Zamknięcie okna piaskownicy nie zatrzymuje piaskownicy – działa ona dalej w tle i zajmuje pamięć. Aby ją zatrzymać, wybierz **Zatrzymaj** na pasku stanu lub **Wyłącz** na pasku narzędzi. Wszystkie programy i zmiany w piaskownicy zostają przy tym utracone; foldery udostępnione na twoim komputerze pozostają zachowane.

## Dodawanie istniejącego profilu {#adding-an-existing-profile}

Jeśli masz już plik `.wsb` (na przykład od współpracownika), przejmiesz go za pomocą polecenia **Nowy** › **Piaskownica** › **Dodaj istniejący profil (.wsb) …**.

![Istniejący plik .wsb jest sprawdzany przed przejęciem.](../images/en/09-sandbox-hinzufuegen.png){width=12cm}

Isolarium najpierw sprawdza plik: format, nieznane wpisy, foldery udostępnione i polecenie logowania. Zwróć szczególną uwagę na foldery udostępnione z dostępem do zapisu i na polecenie logowania – jedno i drugie powinno pochodzić z zaufanego źródła. Przyciskiem **Dodaj** plik zostanie skopiowany bez zmian do folderu profili Isolarium; oryginał pozostaje taki, jaki jest.

> **Porada:** Bez nowej wersji Piaskownicy systemu Windows (polecenie `wsb.exe`) Isolarium uruchamia profile za pomocą pliku `.wsb`. Piaskownicę można wtedy zatrzymać tylko w jej własnym oknie. Aktualny system Windows 11 zawiera nową wersję.
