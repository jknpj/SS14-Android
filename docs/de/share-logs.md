[English](../share-logs.md) | [Português (Brasil)](../pt-BR/share-logs.md) | [Русский](../ru/share-logs.md) | [Українська](../uk/share-logs.md) | [Polski](../pl/share-logs.md) | Deutsch | [Español](../es/share-logs.md) | [简体中文](../zh-CN/share-logs.md) | [Français](../fr/share-logs.md)

# Logs teilen: was das Archiv enthält

Öffne im Launcher **„Einstellungen“** und tippe auf **„Log Ordner öffnen“**. Unter Android öffnet das den Dialog **„Share logs“** („Logs teilen“, Beschriftung auf Englisch). Solange du nicht **Share** drückst, wird nichts erstellt; danach baut die App ein einzelnes Archiv und öffnet das Android-Teilen-Menü, damit du selbst wählst, wohin es geht. Die App lädt selbst nichts hoch.

**Issues auf GitHub sind öffentlich.** Lies diese Seite, bevor du ein Log an eines anhängst.

## Immer im Archiv

Diese beiden Gruppen sind immer enthalten und nennen die Serveradresse und den Namen deines SS14-Kontos (kein Passwort). Die Schaltfläche „What is always included?“ („Was ist immer enthalten?“) im Dialog sagt dasselbe.

| Im Archiv | Was es ist |
| --- | --- |
| `launcher/` | Die Logdateien des Launchers. |
| `client/client.log`, `client/crash.log` | Das Log und das Absturz-Log des Spielprozesses, falls vorhanden. |

## Zusätze nach deiner Wahl

Der Dialog listet sie auf, jeweils mit eigenem Kontrollkästchen. **Alle drei sind standardmäßig angehakt**; entferne den Haken bei denen, die du nicht teilen möchtest. Der Dialog erscheint auf Englisch (oder auf brasilianischem Portugiesisch, wenn das Telefon so eingestellt ist); die Übersetzung steht unten in Klammern.

| Kontrollkästchen | Datei | Was es enthält |
| --- | --- | --- |
| Crash traces and exit reasons (a trace can hold snippets of memory) (Absturzspuren und Beendigungsgründe; eine Spur kann Speicherfragmente enthalten) | `client/exit-info.txt`, `client/exit-trace-N.bin` | Warum die Prozesse der App laut Android zuletzt beendet wurden (bis zu 8 Einträge, mit Speicherwerten) sowie die Absturz- bzw. ANR-Spur zu jedem, etwa bis zu 400 KB pro Spur. Eine Spur ist ein Binärabzug und **kann Speicherfragmente enthalten**. Nur unter Android 11 oder neuer. |
| This app's phone log (logcat) (Telefon-Log dieser App, logcat) | `client/logcat.txt` | Die letzten 6000 Zeilen von Androids eigenem Log dieser App. Android zeigt einer App keine Einträge anderer Apps. |
| Web page log (page addresses, titles, console output) (Log der Webseiten: Adressen, Titel, Konsolenausgabe) | `client/wvhost.log` | Für OpenDream-Spiele: Adressen und Titel der vom Spiel geöffneten Seiten und das, was diese Seiten in die JavaScript-Konsole geschrieben haben. Bis etwa 1 MiB. |

## Bevor du es veröffentlichst

- Gehe davon aus, dass das Archiv die Server nennt, auf denen du gespielt hast, und dein Konto.
- Wenn es dir nicht recht ist, dass das öffentlich wird, hänge es nicht an. Schreibe im Issue, dass du es privat schicken kannst.
- Entferne den Haken bei den Absturzspuren, wenn keine Speicherfragmente dein Handy verlassen sollen.
- Du kannst das Archiv am Computer öffnen und den Inhalt zuerst prüfen.

[Installation und Steuerung](install.md) · [OpenDream-Spiele](opendream.md)
