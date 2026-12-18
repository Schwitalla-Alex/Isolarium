# Preduvjeti sustava {#system-requirements}

| Preduvjet | Objašnjenje |
|---|---|
| Windows 11 **Pro**, **Enterprise** ili **Education**, 64-bitni | Windows 11 **Home** ne sadrži ni Hyper-V ni Windows Sandbox. Isolarium se ondje doduše može instalirati, ali je koristan tek nakon nadogradnje. |
| **Hyper-V** je omogućen | za virtualne strojeve, kontrolne točke, preuzimanje i uvoz |
| **Windows Sandbox** je omogućen | za profile sandboxa; najbolje nova verzija s naredbom `wsb.exe` koju donosi aktualni Windows 11 |
| Administratorska prava **ili** članstvo u grupi **„Hyper-V administratori“** | Preporučuje se grupa: tada se Isolarium pokreće bez upita kontrole korisničkog računa (pogledajte poglavlje [Prvo pokretanje i prava](#first-start-and-permissions)). |
| Memorija i prostor na disku | Svaki virtualni stroj i svaki sandbox treba vlastitu memoriju (za Windows 11 kao gost najmanje 4 GB) i prostor za svoje virtualne tvrde diskove. |

Instalacija .NET-a **nije** potrebna – sve što Isolarium treba sadržano je u preuzimanju.

## Uključivanje sustava Hyper-V i značajke Windows Sandbox {#turning-on-hyper-v-and-windows-sandbox}

Jesu li Hyper-V i Windows Sandbox već omogućeni, prikazuje instalacijski program za Isolarium u provjeri sustava (pogledajte poglavlje [Instalacija](#installation)). Ako nešto nedostaje, uključite to ovako:

1. Otvorite izbornik Start i upišite **Uključivanje ili isključivanje značajki sustava Windows**.
2. Potvrdite okvir **Hyper-V** (sa svim podstavkama) i/ili **Windows Sandbox**.
3. Kliknite **U redu** i ponovno pokrenite računalo kada vas Windows na to zatraži.

> **Napomena:** Hyper-V treba funkciju virtualizacije procesora koja mora biti uključena u BIOS-u odnosno UEFI-ju računala (kod Intela „VT-x“, kod AMD-a „SVM“ ili „AMD-V“). Na većini novijih računala već je aktivna. Ako Windows ne nudi Hyper-V, pomoći će priručnik vašeg računala ili vaš IT odjel.

Na poslovnim računalima pravila grupe mogu blokirati Hyper-V ili sandbox. Isolarium tada prikazuje napomenu; to može promijeniti samo vaš IT odjel.
