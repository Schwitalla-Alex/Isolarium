# Fehlerbehebung

## Fehlermeldungen lesen

Geht etwas schief, zeigt Isolarium eine Meldung, die die Ursache in verständlichen Worten erklärt und sagt, was Sie tun können. Mit **Details anzeigen** sehen Sie zusätzlich den technischen Text und passende Einträge aus dem Ereignisprotokoll von Hyper-V. **Kopieren** legt alles in die Zwischenablage – praktisch, wenn Sie Hilfe suchen oder einen Fehler melden.

Unerwartete Fehler schreibt Isolarium außerdem in eine Protokolldatei im Ordner `%LOCALAPPDATA%\Isolarium\Logs`.

## Häufige Probleme und Lösungen

| Problem | Ursache und Lösung |
|---|---|
| Beim Start erscheint „Keine Berechtigung für Hyper-V“. | Ihr Konto ist weder Administrator noch Mitglied der Gruppe „Hyper-V-Administratoren“ – oder die Mitgliedschaft wirkt noch nicht. Melden Sie sich einmal bei Windows ab und wieder an. Siehe Kapitel [Erster Start und Rechte](#erster-start-und-rechte). |
| In der Übersicht erscheinen keine VMs. | Hyper-V ist nicht aktiviert, oder Isolarium läuft ohne die nötigen Rechte („Trotzdem fortfahren“). Prüfen Sie die Statusleiste links unten und das Kapitel [Systemvoraussetzungen](#systemvoraussetzungen). |
| Eine VM startet nicht: „nicht genügend Arbeitsspeicher“. | Verringern Sie den Arbeitsspeicher der VM, beenden Sie andere VMs oder die Sandbox, oder schließen Sie speicherhungrige Programme. |
| Eine VM startet, zeigt aber nur „No operating system was loaded“ bzw. bootet nicht. | Es ist kein Installationsmedium eingelegt, oder Secure Boot passt nicht zum Gastsystem. Für Linux wählen Sie die Vorlage „Microsoft UEFI-Zertifizierungsstelle“ oder schalten Secure Boot aus. |
| Windows 11 lässt sich in der VM nicht installieren („Dieser PC erfüllt nicht die Anforderungen“). | Die VM braucht Generation 2, Secure Boot, ein virtuelles TPM und mindestens 4 GB Arbeitsspeicher. Am einfachsten legen Sie sie mit **Vorgaben für Windows 11** an. |
| Die VM hat kein Internet. | Ihr ist kein Switch zugeordnet. Wählen Sie im Hyper-V-Manager oder beim Anlegen unter **Netzwerk** den „Default Switch“. |
| Die Sandbox startet nicht, das Profil zeigt einen Fehler. | Lesen Sie das Prüfergebnis im Profil: Meist fehlt ein freigegebener Ordner, ein Netzlaufwerk ist getrennt oder der Arbeitsspeicher ist zu hoch eingestellt. Beheben Sie den Fehler und klicken Sie auf **Erneut prüfen**. |
| „Es läuft schon eine Sandbox … – erst beenden.“ | Windows erlaubt nur eine Sandbox gleichzeitig. Beenden Sie die laufende über **Beenden** in der Statusleiste. |
| Das Sandbox-Fenster ist geschlossen, aber der Rechner bleibt langsam. | Die Sandbox läuft im Hintergrund weiter. Beenden Sie sie mit **Beenden** in der Statusleiste. |
| Systemabbild: „Disk2vhd vorhanden – Fehler“. | Disk2vhd ist nicht installiert. Klicken Sie auf **Disk2vhd installieren (winget)** und danach auf **Erneut prüfen**. |
| Übernahme: `.vdi` oder `.vmdk` lässt sich nicht umwandeln. | Das Werkzeug qemu-img fehlt. Isolarium bietet die Installation an; danach **Erneut prüfen**. |
| Windows meldet beim Start „Der Computer wurde durch Windows geschützt“. | Isolarium ist nicht digital signiert. Siehe Kapitel [Installation](#installation), Abschnitt zur SmartScreen-Warnung. |

## Einen Fehler melden

Hilft nichts davon weiter, melden Sie den Fehler bitte über die *Issues* des Projekts auf GitHub (siehe Kapitel [Lizenz, Datenschutz und Kontakt](#lizenz-datenschutz-und-kontakt)). Hilfreich sind:

- die Version aus **Hilfe** › **Über Isolarium**,
- was Sie getan haben und was stattdessen passiert ist,
- der Text der Fehlermeldung (Knopf **Kopieren**).

> **Hinweis:** Fehlermeldungen und Protokolle können Benutzer-, Rechner- oder Ordnernamen enthalten. Prüfen Sie den Text vor dem Veröffentlichen und ersetzen Sie persönliche Angaben. Für Bildschirmfotos können Sie Isolarium mit `--screenshot` starten; dann ersetzt es diese Angaben selbst durch Platzhalter.
