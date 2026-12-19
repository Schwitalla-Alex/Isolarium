# Časté otázky {#frequently-asked-questions}

**Stojí Isolarium niečo?**
Nie. Isolarium je slobodný softvér pod licenciou Apache 2.0 a zostane bezplatné – bez reklamy a bez predplatného.

**Funguje Isolarium v systéme Windows 11 Home?**
Nie. Windows 11 Home neobsahuje Hyper-V ani Windows Sandbox. Isolarium sa síce dá nainštalovať, ale nemôže tam nič spravovať.

**Potrebujem práva správcu?**
Na inštaláciu „Iba pre mňa“ nie; inštalácia „Pre všetkých používateľov“ si o ne raz vypýta. Na prácu s virtuálnymi počítačmi potrebujete buď práva správcu, alebo členstvo v skupine „Správcovia technológie Hyper-V“ (odporúča sa). Sandbox funguje bez oboch.

**Mení Isolarium moje existujúce virtuálne počítače?**
Iba ak to výslovne pokynete, napríklad tlačidlom **Spustiť**, **Použiť kontrolný bod** alebo **Odstrániť**. Pred každým krokom, ktorý niečo odstráni alebo prepíše, sa Isolarium opýta.

**Môžem naďalej používať Správcu technológie Hyper-V?**
Áno. Isolarium pracuje s rovnakými virtuálnymi počítačmi ako Správca technológie Hyper-V. Zmeny v jednom z týchto programov uvidíte v druhom po nasledujúcom obnovení.

**Aký je rozdiel medzi virtuálnym počítačom a sandboxom?**
Virtuálny počítač je trvalý počítač: čo v ňom nainštalujete, zostane zachované. Môže mať ľubovoľný operačný systém. Sandbox je vždy čerstvý Windows, ktorý po ukončení zmizne bez stopy – ideálny na jednorazové, riskantné veci.

**Zachovajú sa moje súbory zo sandboxu?**
Iba ak ich uložíte do zdieľaného priečinka **s prístupom na zápis**. Všetko ostatné po ukončení sandboxu zmizne.

**Môžem spustiť dva sandboxy naraz?**
Nie, Windows povoľuje naraz iba jeden sandbox.

**Kam ukladá Isolarium moje nastavenia?**
Do priečinka `%LOCALAPPDATA%\Isolarium`. Pozrite si kapitolu [Odinštalovanie a priečinok s údajmi](#uninstalling-and-the-data-folder).

**Môžem si Isolarium vziať so sebou na USB kľúči?**
Prenosná verzia (ZIP) beží bez inštalácie. Nastavenia sú však vždy v používateľskom profile príslušného počítača.

**Posiela Isolarium údaje na internet?**
Nie. Isolarium neobsahuje žiadnu telemetriu. Na internet sa pripája, iba ak niečo sami spustíte – napríklad **Nahlásiť chybu v preklade** (otvorí prehliadač) alebo inštaláciu Disk2vhd či qemu-img pomocou winget.

**Existuje Isolarium aj v slovenčine?**
Áno – Isolarium je k dispozícii v 25 jazykoch, medzi nimi slovenčina (preložená strojovo) a angličtina (skontrolovaná ručne). Prepnúť ich môžete vpravo dole v stavovom riadku (pozrite si kapitolu [Jazyky](#languages)).
