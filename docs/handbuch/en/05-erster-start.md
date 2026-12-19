# First start and permissions

Start Isolarium from the Start menu or with the shortcut on the desktop.

In Windows, only two groups of users can control Hyper-V:

- **administrators** – then Isolarium has to run “as administrator”, and User Account Control asks for consent at every start, or
- members of the **“Hyper-V Administrators”** group – then Isolarium starts normally, without a prompt.

The group is the recommended way. The easiest way is to add your account during setup (option in the system check, see chapter [Installation](#installation)) and then sign out of Windows once and sign in again.

## The “No permission for Hyper-V” message

If the permissions are missing at startup, Isolarium shows this message:

![Without permissions for Hyper-V, Isolarium explains at startup what to do.](../images/en/17-rechte-fenster.png){width=12cm}

You have three options:

- **Restart as administrator** – Isolarium starts again with administrator rights; Windows asks for your consent.
- **Continue anyway** – Isolarium opens without access to Hyper-V. You can still use sandbox profiles and system images; VMs are not shown.
- **Exit** – Isolarium closes.

> **Recommendation:** If Isolarium is installed just for your user account (setup “Just for me”, or ZIP in a folder of its own), the message recommends the group instead of administrator rights. The reason: other programs could change the program folder without administrator rights – if Isolarium were started with administrator rights, such a change would run with full rights. In this case, run the setup again and select the option for the group there. Or install Isolarium with the setup option **For all users**: then only administrators can change the program files (see chapter [Installation](#installation)).

> **Tip:** If you were just added to the group and the message still appears, sign out of Windows once and sign in again. Only then does the membership take effect.

On company computers, the IT department usually decides who becomes a member of the group.
