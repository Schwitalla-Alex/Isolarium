# Languages

Isolarium is available in 25 languages. **German** is the original language, **English** has been checked by hand. All other languages are **machine-translated** (with a glossary for each language and a visual check of the dialogs), but have not been reviewed by native speakers.

| Code | Language | Native name | Writing direction | Translation |
|---|---|---|---|---|
| de | German | Deutsch | left → right | original |
| en | English | English | left → right | checked by hand |
| fr | French | Français | left → right | machine |
| es | Spanish | Español | left → right | machine |
| it | Italian | Italiano | left → right | machine |
| pt | Portuguese (Portugal) | Português | left → right | machine |
| nl | Dutch | Nederlands | left → right | machine |
| pl | Polish | Polski | left → right | machine |
| sv | Swedish | Svenska | left → right | machine |
| da | Danish | Dansk | left → right | machine |
| nb | Norwegian (Bokmål) | Norsk bokmål | left → right | machine |
| fi | Finnish | Suomi | left → right | machine |
| cs | Czech | Čeština | left → right | machine |
| sk | Slovak | Slovenčina | left → right | machine |
| hu | Hungarian | Magyar | left → right | machine |
| ro | Romanian | Română | left → right | machine |
| el | Greek | Ελληνικά | left → right | machine |
| bg | Bulgarian | Български | left → right | machine |
| hr | Croatian | Hrvatski | left → right | machine |
| sl | Slovenian | Slovenščina | left → right | machine |
| uk | Ukrainian | Українська | left → right | machine |
| ru | Russian | Русский | left → right | machine |
| ar | Arabic | العربية | right → left | machine |
| zh | Chinese (Simplified) | [中文（简体）]{lang=zh} | left → right | machine |
| ja | Japanese | [日本語]{lang=ja} | left → right | machine |

## Language at the first start

At the first start, Isolarium follows the display language of Windows. For a regional variant, the language itself applies – an Austrian or Swiss Windows therefore shows German. If Isolarium does not support the language of Windows, the interface appears in English. This also applies to Traditional Chinese (Taiwan, Hong Kong).

## Changing the language

At the bottom right of the status bar is the button with the globe and the current language. Clicking it opens the list of all languages, each in its native name.

![The language selection at the bottom right of the status bar.](../images/en/13-sprachmenue.png)

The interface changes **immediately**, without a restart. The first item, **As system**, follows the language of Windows again. Isolarium saves your choice in the file `einstellungen.json` in the data folder `%LOCALAPPDATA%\Isolarium`.

## Arabic: right-to-left writing

In Arabic, the whole window is mirrored: menus, buttons and the list start on the right. Paths, commands, file names, sizes and numbers, however, keep their left-to-right order and Latin digits.

![The Overview in Arabic – the window is mirrored.](../images/alle/19-uebersicht-arabisch.png)

## Language of the setup

The setup starts in the language of Windows; on the first page you can choose another one. For a **new installation**, Isolarium adopts this language if you changed it. For an update, the language set in Isolarium remains unchanged. The uninstaller appears in the language set in Isolarium.

## Reporting translation errors

Report mistakes and awkward wording in a translation via **Help** › **Report a translation error** or via the note at the very bottom of the language menu. Isolarium then opens a prepared form on GitHub in your browser, with the language and version already filled in. To submit it, you need a free GitHub account. Corrections are very welcome!
