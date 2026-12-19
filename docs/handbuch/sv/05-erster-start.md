# Första start och behörigheter {#first-start-and-permissions}

Starta Isolarium från Start-menyn eller med genvägen på skrivbordet.

I Windows kan Hyper-V bara styras av två grupper av användare:

- av **administratörer** – då måste Isolarium köras ”som administratör”, och Kontroll av användarkonto frågar vid varje start, eller
- av medlemmar i gruppen **”Hyper-V-administratörer”** – då startar Isolarium helt normalt, utan någon fråga.

Gruppen är det rekommenderade sättet. Enklast är att lägga till ditt konto i installationsprogrammet (kryssrutan i systemkontrollen, se kapitlet [Installation](#installation)) och sedan logga ut från Windows en gång och logga in igen.

## Meddelandet ”Ingen behörighet för Hyper-V” {#the-no-permission-for-hyper-v-message}

Om behörigheterna saknas vid starten visar Isolarium det här meddelandet:

![Utan behörighet för Hyper-V förklarar Isolarium vid starten vad du ska göra.](../images/en/17-rechte-fenster.png){width=12cm}

Du har tre möjligheter:

- **Starta om som administratör** – Isolarium startas igen med administratörsbehörighet; Windows ber om ditt godkännande.
- **Fortsätt ändå** – Isolarium öppnas utan åtkomst till Hyper-V. Sandlådeprofiler och systemavbildningar kan du ändå använda; virtuella datorer visas inte.
- **Avsluta** – Isolarium stängs.

> **Rekommendation:** Om Isolarium endast är installerat för ditt användarkonto (installationsprogrammet med ”Endast för mig” eller ZIP i en egen mapp) rekommenderar meddelandet gruppen i stället för administratörsbehörighet. Skälet: programmappen kan även ändras av andra program utan administratörsbehörighet – om Isolarium startas med administratörsbehörighet skulle en sådan ändring köras med fullständig behörighet. Kör i så fall installationsprogrammet igen och markera kryssrutan för gruppen där. Eller installera Isolarium med installationsprogrammet och **För alla användare**: då kan endast administratörer ändra programfilerna (se kapitlet [Installation](#installation)).

> **Tips:** Om du nyss har lagts till i gruppen och meddelandet ändå visas loggar du ut från Windows en gång och loggar in igen. Först då gäller medlemskapet.

På företagsdatorer är det i regel IT-avdelningen som bestämmer vem som blir medlem i gruppen.
