# Przenoszenie maszyn wirtualnych z VirtualBox lub VMware {#migrating-vms-from-virtualbox-or-vmware}

Maszyny wirtualne z **VirtualBox** lub **VMware** można dalej używać w Hyper-V. Isolarium odczytuje w tym celu ustawienia maszyny wirtualnej, konwertuje jej dyski na pliki VHDX i tworzy odpowiednią maszynę wirtualną Hyper-V. **Pliki źródłowe są przy tym tylko odczytywane, nigdy zmieniane.**

Obsługiwane są pliki `.vbox` (VirtualBox), `.vmx` (VMware), `.ovf` i `.ova` (format eksportu obu programów) oraz pojedyncze dyski w formacie `.vdi`, `.vmdk` i `.vhd`.

Wybierz **Nowy** › **Maszyna wirtualna** › **Przenieś z VirtualBox/VMware …**, a następnie plik maszyny wirtualnej.

![Przenoszenie maszyny wirtualnej VMware: odczytane wartości, nowa maszyna wirtualna i sprawdzenia.](../images/en/12-uebernahme.png){width=13cm}

**Źródło** – Isolarium pokazuje, co odczytało z pliku: pamięć, procesory, oprogramowanie układowe (BIOS lub UEFI), system gościa i dyski.

**Nowa maszyna wirtualna** – nazwa nowej maszyny wirtualnej (określa ona również nazwy plików VHDX), **Folder docelowy dla plików VHDX** i **Generacja**. Isolarium proponuje generację odpowiednią do oprogramowania układowego źródła.

**Sprawdzenia przed rozpoczęciem** – Isolarium sprawdza między innymi, czy źródłowa maszyna wirtualna jeszcze działa, czy ma migawki (przenoszony jest tylko bieżący stan), czy jest wystarczająco dużo wolnego miejsca i czy należy usunąć dodatki dla systemu gościa ze starego programu.

Po kliknięciu **Konwertuj i utwórz VM …** Isolarium konwertuje dyski na dynamicznie rosnące pliki VHDX. Następnie otwiera się okno dialogowe „Nowa maszyna wirtualna” z przejętymi wartościami. Sieć jest przy tym celowo wyłączona; w razie potrzeby wybierz przełącznik.

> **Uwaga:** Dla dysków `.vdi` i `.vmdk` Isolarium potrzebuje narzędzia **qemu-img** z bezpłatnego programu QEMU. Nie jest ono częścią Isolarium; jeśli go brakuje, Isolarium proponuje instalację za pomocą winget.

> **Porada:** Wcześniej odinstaluj w starej maszynie wirtualnej „VirtualBox Guest Additions” lub „VMware Tools”. W Hyper-V są one zbędne i mogą przeszkadzać przy pierwszym uruchomieniu.
