# První spuštění a oprávnění {#first-start-and-permissions}

Spusťte Isolarium z nabídky Start nebo pomocí zástupce na ploše.

Hyper-V mohou ve Windows ovládat jen dvě skupiny uživatelů:

- **správci** – pak musí Isolarium běžet „jako správce“ a nástroj Řízení uživatelských účtů se zeptá při každém spuštění, nebo
- členové skupiny **„Správci technologie Hyper-V“** – pak se Isolarium spustí zcela normálně, bez dotazu.

Doporučenou cestou je skupina. Nejjednodušší je přidat svůj účet v instalačním programu (zaškrtávací políčko v kontrole systému, viz kapitola [Instalace](#installation)) a potom se jednou odhlásit ze systému Windows a znovu přihlásit.

## Upozornění „Žádné oprávnění pro Hyper-V“ {#the-no-permission-for-hyper-v-message}

Pokud při spuštění chybí oprávnění, zobrazí Isolarium toto upozornění:

![Bez oprávnění pro Hyper-V Isolarium při spuštění vysvětlí, co je třeba udělat.](../images/en/17-rechte-fenster.png){width=12cm}

Máte tři možnosti:

- **Restartovat jako správce** – Isolarium se znovu spustí s právy správce; Windows požádá o váš souhlas.
- **Přesto pokračovat** – Isolarium se otevře bez přístupu k Hyper-V. Profily sandboxu a bitové kopie systému můžete přesto používat; virtuální počítače se nezobrazí.
- **Ukončit** – Isolarium se zavře.

> **Doporučení:** Pokud je Isolarium nainstalováno jen pro váš uživatelský účet (instalační program s volbou „Jen pro mě“ nebo ZIP ve vlastní složce), doporučí upozornění místo práv správce skupinu. Důvod: Složku programu by mohly změnit i jiné programy bez práv správce – při spuštění s právy správce by taková změna běžela s plnými právy. V tomto případě spusťte instalační program znovu a zaškrtněte v něm políčko pro skupinu. Nebo nainstalujte Isolarium instalačním programem s volbou **Pro všechny uživatele**: programové soubory pak mohou měnit jen správci (viz kapitola [Instalace](#installation)).

> **Tip:** Pokud jste byli právě přidáni do skupiny a upozornění se přesto zobrazí, jednou se odhlaste ze systému Windows a znovu se přihlaste. Teprve potom členství platí.

Na firemních počítačích obvykle rozhoduje o členství ve skupině IT oddělení.
