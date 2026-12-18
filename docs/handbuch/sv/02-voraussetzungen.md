# Systemkrav {#system-requirements}

| Krav | Förklaring |
|---|---|
| Windows 11 **Pro**, **Enterprise** eller **Education**, 64-bitars | Windows 11 **Home** innehåller varken Hyper-V eller Windows-sandlåda. Isolarium kan visserligen installeras där, men är till nytta först efter en uppgradering. |
| **Hyper-V** aktiverat | för virtuella datorer, kontrollpunkter, migrering och import |
| **Windows-sandlåda** aktiverad | för sandlådeprofiler; helst den nya versionen med kommandot `wsb.exe`, som ingår i ett aktuellt Windows 11 |
| Administratörsbehörighet **eller** medlemskap i gruppen **”Hyper-V-administratörer”** | Gruppen rekommenderas: då startar Isolarium utan någon fråga från Kontroll av användarkonto (se kapitlet [Första start och behörigheter](#first-start-and-permissions)). |
| Minne och diskutrymme | Varje virtuell dator och varje sandlåda behöver eget minne (minst 4 GB för Windows 11 som gäst) och utrymme för sina virtuella hårddiskar. |

Du behöver **inte** installera .NET – allt som Isolarium behöver ingår i nedladdningen.

## Aktivera Hyper-V och Windows-sandlåda {#turning-on-hyper-v-and-windows-sandbox}

Om Hyper-V och Windows-sandlåda redan är aktiverade visar installationsprogrammet för Isolarium i systemkontrollen (se kapitlet [Installation](#installation)). Om något saknas aktiverar du det så här:

1. Öppna Start-menyn och skriv **Aktivera eller inaktivera Windows-funktioner**.
2. Markera **Hyper-V** (med alla underpunkter) och/eller **Windows-sandlåda**.
3. Klicka på **OK** och starta om datorn när Windows uppmanar dig att göra det.

> **Anmärkning:** Hyper-V kräver en virtualiseringsfunktion i processorn som måste vara aktiverad i datorns BIOS eller UEFI (hos Intel ”VT-x”, hos AMD ”SVM” eller ”AMD-V”). På de flesta nyare datorer är den redan aktiv. Om Windows inte erbjuder Hyper-V kan du få hjälp i handboken till din dator eller av din IT-avdelning.

På företagsdatorer kan grupprinciper spärra Hyper-V eller sandlådan. Isolarium visar då ett meddelande om det; detta kan bara din IT-avdelning ändra.
