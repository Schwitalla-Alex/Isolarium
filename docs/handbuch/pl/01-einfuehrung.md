# Czym jest Isolarium? {#what-is-isolarium}

Isolarium to bezpłatny program dla systemu Windows 11, który pozwala wygodnie obsługiwać dwie wbudowane funkcje systemu Windows:

- **Hyper-V** – dzięki tej funkcji na twoim komputerze działają pełne *maszyny wirtualne* (w skrócie VM), czyli drugi (trzeci, czwarty …) komputer w oknie. Maszyna wirtualna nadaje się do wypróbowania innego systemu operacyjnego, testowania programów lub jako odizolowane środowisko pracy, które zostaje zachowane.
- **Piaskownica systemu Windows** – świeże, puste środowisko Windows, które po zamknięciu znika bez śladu. Idealne do bezpiecznego otwarcia nieznanego pliku lub programu.

Obie funkcje są częścią systemu Windows, ale bez dodatkowych narzędzi można je obsługiwać tylko za pomocą nieco nieprzejrzystych narzędzi do zarządzania funkcją Hyper-V lub poleceń w PowerShell. Isolarium łączy wszystko w **jednym oknie** i na każdym kroku wyjaśnia, co się dzieje. **Znajomość PowerShell nie jest potrzebna**.

Co potrafi Isolarium:

- tworzyć, uruchamiać, zamykać, łączyć się z maszynami wirtualnymi i je usuwać,
- tworzyć, przywracać i usuwać *punkty kontrolne* (punkty przywracania) maszyny wirtualnej,
- tworzyć profile dla Piaskownicy systemu Windows – z folderami udostępnionymi, dostępem do internetu i innymi ustawieniami,
- przenosić maszyny wirtualne z **VirtualBox** lub **VMware** oraz importować istniejące **eksporty Hyper-V**,
- tworzyć **obraz systemu** działającego systemu Windows, który później może dalej działać jako maszyna wirtualna.

> **Uwaga:** Isolarium niczego nie zmienia w twoich maszynach wirtualnych, dyskach ani ustawieniach bez twojego wyraźnego potwierdzenia. Przed każdym krokiem, który coś usuwa lub nadpisuje, program prosi o potwierdzenie.

## O tym podręczniku {#about-this-manual}

Podręcznik opisuje Isolarium w wersji podanej na stronie tytułowej. Ilustracje przedstawiają angielski interfejs w jasnym motywie (nie ma jeszcze ilustracji w języku polskim); czerwone numery na ilustracjach pomagają przyporządkować elementy do opisów w tekście. Nazwy zaczynające się od **TEST-** są przykładami; twoje własne wpisy mają inne nazwy. Dane osobowe na ilustracjach zastąpiono symbolami zastępczymi: „User” w miejsce nazwy użytkownika i „PC01” w miejsce nazwy komputera.

Konwencje zapisu w tym podręczniku:

- **Pogrubieniem** wyróżniono przyciski, polecenia menu i pola tak, jak nazywają się w Isolarium, na przykład **Nowy** › **Piaskownica**.
- Znak › oddziela kolejne kroki w menu.
- `Czcionka o stałej szerokości` oznacza nazwy plików i folderów oraz wprowadzany tekst.
- Ramki z napisem **Uwaga** lub **Porada** zawierają ważne uzupełnienia.

Pojęcia takie jak *VHDX*, *punkt kontrolny* czy *przełącznik* wyjaśnia [Słowniczek](#glossary) na końcu.
