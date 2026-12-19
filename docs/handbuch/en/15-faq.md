# Frequently asked questions

**Does Isolarium cost anything?**
No. Isolarium is free software under the Apache License 2.0 and will stay free – without advertising and without a subscription.

**Does Isolarium work on Windows 11 Home?**
No. Windows 11 Home includes neither Hyper-V nor Windows Sandbox. You can install Isolarium there, but it has nothing to manage.

**Do I need administrator rights?**
Not for the “Just for me” installation; the “For all users” installation asks for them once. To work with VMs, you need either administrator rights or membership in the “Hyper-V Administrators” group (recommended). The sandbox works without either.

**Does Isolarium change my existing VMs?**
Only when you explicitly tell it to, for example with **Start**, **Apply checkpoint** or **Delete**. Before any step that deletes or overwrites something, Isolarium asks first.

**Can I still use Hyper-V Manager?**
Yes. Isolarium works with the same VMs as Hyper-V Manager. Changes made in one of the two programs are visible in the other after the next refresh.

**What is the difference between a VM and the sandbox?**
A VM is a permanent computer: whatever you install in it is kept. It can run any operating system. The sandbox is always a fresh Windows that disappears without a trace when it is stopped – ideal for one-off, risky things.

**Are my files from the sandbox kept?**
Only if you save them in a shared folder **with write access**. Everything else disappears when the sandbox is stopped.

**Can I start two sandboxes at the same time?**
No, Windows allows only one sandbox at a time.

**Where does Isolarium store my settings?**
In the folder `%LOCALAPPDATA%\Isolarium`. See chapter [Uninstalling and the data folder](#uninstalling-and-the-data-folder).

**Can I take Isolarium with me on a USB stick?**
The portable version (ZIP) runs without installation. The settings, however, are always stored in the user profile of the computer in question.

**Does Isolarium send data to the internet?**
No. Isolarium contains no telemetry. It only goes online when you start something yourself – for example **Report a translation error** (opens the browser) or installing Disk2vhd or qemu-img with winget.

**Is Isolarium also available in German?**
Yes – German is its original language, and Isolarium is available in 25 languages. You can switch at the bottom right of the status bar (see chapter [Languages](#languages)).
