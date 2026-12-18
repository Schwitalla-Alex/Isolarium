# Wymagania systemowe {#system-requirements}

| Wymaganie | Objaśnienie |
|---|---|
| Windows 11 **Pro**, **Enterprise** lub **Education**, 64-bitowy | Windows 11 **Home** nie zawiera ani funkcji Hyper-V, ani Piaskownicy systemu Windows. Isolarium można tam wprawdzie zainstalować, ale przyda się dopiero po uaktualnieniu. |
| **Hyper-V** włączona | dla maszyn wirtualnych, punktów kontrolnych, przenoszenia i importu |
| **Piaskownica systemu Windows** włączona | dla profili piaskownicy; najlepiej nowa wersja z poleceniem `wsb.exe`, którą zawiera aktualny system Windows 11 |
| Uprawnienia administratora **lub** członkostwo w grupie **„Administratorzy funkcji Hyper-V”** | Zalecana jest grupa: wtedy Isolarium uruchamia się bez monitu funkcji Kontrola konta użytkownika (zobacz rozdział [Pierwsze uruchomienie i uprawnienia](#first-start-and-permissions)). |
| Pamięć i miejsce na dysku | Każda maszyna wirtualna i każda piaskownica potrzebuje własnej pamięci (dla Windows 11 jako systemu gościa co najmniej 4 GB) oraz miejsca na swoje wirtualne dyski twarde. |

Instalacja platformy .NET **nie** jest potrzebna – wszystko, czego potrzebuje Isolarium, jest zawarte w pobranym pliku.

## Włączanie funkcji Hyper-V i Piaskownicy systemu Windows {#turning-on-hyper-v-and-windows-sandbox}

Czy funkcja Hyper-V i Piaskownica systemu Windows są już włączone, pokazuje instalator Isolarium podczas sprawdzania systemu (zobacz rozdział [Instalacja](#installation)). Jeśli czegoś brakuje, włącz to w ten sposób:

1. Otwórz menu Start i wpisz **Włącz lub wyłącz funkcje systemu Windows**.
2. Zaznacz pole **Hyper-V** (ze wszystkimi elementami podrzędnymi) i/lub **Piaskownica systemu Windows**.
3. Kliknij **OK** i uruchom ponownie komputer, jeśli system Windows o to poprosi.

> **Uwaga:** Hyper-V wymaga funkcji wirtualizacji procesora, która musi być włączona w systemie BIOS lub UEFI komputera (w przypadku procesorów Intel „VT-x”, w przypadku AMD „SVM” lub „AMD-V”). W większości nowszych komputerów jest już aktywna. Jeśli system Windows nie oferuje funkcji Hyper-V, pomoże instrukcja obsługi komputera lub twój dział IT.

Na komputerach firmowych zasady grupy mogą blokować funkcję Hyper-V lub piaskownicę. Isolarium wyświetla wtedy informację; zmienić to może tylko twój dział IT.
