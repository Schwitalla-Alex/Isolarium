# Słowniczek {#glossary}

**Administratorzy funkcji Hyper-V**
: Grupa użytkowników systemu Windows. Jej członkowie mogą sterować funkcją Hyper-V, nie będąc administratorami.

**Bezpieczny rozruch (Secure Boot)**
: Zabezpieczenie, które przy uruchamianiu maszyny wirtualnej dopuszcza tylko podpisane programy rozruchowe.

**Default Switch**
: Przełącznik wirtualny, który system Windows tworzy automatycznie wraz z funkcją Hyper-V. Za jego pośrednictwem maszyny wirtualne łączą się z internetem przez połączenie twojego komputera.

**Disk2vhd**
: Bezpłatny program firmy Microsoft (Sysinternals), który kopiuje działający system Windows do pliku VHDX.

**Eksport (eksport Hyper-V)**
: Kopia zapasowa maszyny wirtualnej wraz z dyskami i punktami kontrolnymi w jednym folderze, utworzona poleceniem „Eksportuj” w Menedżerze funkcji Hyper-V.

**Folder udostępniony**
: Folder lub dysk twojego komputera, który piaskownica może widzieć. Domyślnie tylko do odczytu.

**Generacja**
: Typ maszyny wirtualnej Hyper-V. Generacja 2 (UEFI) dla wszystkich aktualnych systemów, generacja 1 (BIOS) tylko dla bardzo starych. Nie można jej zmienić po utworzeniu maszyny wirtualnej.

**Hyper-V**
: Technologia maszyn wirtualnych wbudowana w systemy Windows 11 Pro, Enterprise i Education.

**Obraz (obraz systemu)**
: Kopia działającego systemu Windows w postaci wirtualnego dysku twardego (VHDX), utworzona za pomocą Disk2vhd. Na jej podstawie można utworzyć maszynę wirtualną.

**Piaskownica (Piaskownica systemu Windows)**
: Świeży, odizolowany system Windows, który po zatrzymaniu znika bez śladu.

**Plik ISO**
: Obraz instalacyjnej płyty DVD, na przykład systemu Windows lub Linux. Służy jako nośnik instalacyjny maszyny wirtualnej.

**Plik .wsb**
: Plik konfiguracyjny Piaskownicy systemu Windows. Dwukrotne kliknięcie uruchamia piaskownicę z tymi ustawieniami.

**Profil (profil piaskownicy)**
: Zapisane ustawienia piaskownicy w postaci pliku `.wsb`.

**Przeniesienie (z VirtualBox lub VMware)**
: Przeniesienie maszyny wirtualnej z VirtualBox lub VMware do Hyper-V: Isolarium konwertuje jej dyski za pomocą qemu-img na pliki VHDX i tworzy nową maszynę wirtualną z odczytanymi wartościami. Źródło jest tylko odczytywane.

**Przełącznik (przełącznik wirtualny)**
: Wirtualny rozdzielacz sieciowy w Hyper-V, przez który maszyny wirtualne łączą się z siecią.

**Punkt kontrolny**
: Utrwalony stan maszyny wirtualnej, do którego możesz później wrócić – jak punkt przywracania. Nie zastępuje kopii zapasowej.

**qemu-img**
: Narzędzie z wolnego programu QEMU, które konwertuje dyski z VirtualBox i VMware.

**SmartScreen**
: Funkcja ochronna systemu Windows, która ostrzega przed nieznanymi, niepodpisanymi programami.

**System gościa**
: System operacyjny działający w maszynie wirtualnej – w odróżnieniu od twojego własnego systemu Windows, czyli *hosta*.

**TPM (wirtualny moduł TPM)**
: Moduł zabezpieczeń wymagany przez Windows 11. Hyper-V udostępnia go maszynie wirtualnej w postaci wirtualnej.

**UAC (Kontrola konta użytkownika)**
: Monit systemu Windows wyświetlany przed uruchomieniem programu z uprawnieniami administratora.

**VHDX**
: Format plików wirtualnych dysków twardych w Hyper-V. *Dynamicznie rosnący* plik VHDX zajmuje tylko tyle miejsca, ile jego zawartość.

**VM (maszyna wirtualna)**
: Pełny komputer działający jako program na twoim komputerze.

**winget**
: Menedżer pakietów systemu Windows, za pomocą którego Isolarium na życzenie instaluje Disk2vhd lub qemu-img.
