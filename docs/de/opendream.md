[English](../opendream.md) | [Português (Brasil)](../pt-BR/opendream.md) | [Русский](../ru/opendream.md) | [Українська](../uk/opendream.md) | [Polski](../pl/opendream.md) | Deutsch | [Español](../es/opendream.md) | [简体中文](../zh-CN/opendream.md) | [Français](../fr/opendream.md)

# OpenDream-Spiele

Ab Version 0.14.0 kann die App BYOND-Spielen beitreten, die auf [OpenDream](https://github.com/OpenDreamProject/OpenDream)-Servern laufen, zum Beispiel vgstation13. Das ist eine inoffizielle Funktion, die in keiner Verbindung zu OpenDream, BYOND oder Space Wizards steht. OpenDream selbst ist noch in Entwicklung, daher funktionieren manche Spiele oder Features eventuell nicht.

## Was du brauchst

- **App-Version 0.14.0 oder neuer.** Ältere Versionen brechen mit der englischen Meldung „This server requires additional functionality that is not yet supported on your current platform“ ab (sinngemäß: Der Server benötigt zusätzliche Funktionen, die auf deiner Plattform noch nicht unterstützt werden).
- **Ein ARM64-Handy.** Das Webseiten-Modul wird nur für ARM64 gebaut, daher können x86-64-Builds (Emulatoren) OpenDream-Spielen nicht beitreten.
- **Einen Server mit Engine 300.0.1 (die Version, auf die OpenDream festgelegt ist).** Seit dem 1. Januar führt die App sie mit der korrigierten 300.0.4 aus, die denselben Ein-Fenster-Modus und ein neu gebautes Web-Ansicht-Modul hat. Die App lädt sie automatisch herunter. [Unterstützte Engines](../compatibility.md) (auf Englisch).
- Internetzugang. Beim ersten Verbinden werden die Engine 300.0.4, dann das Web-Ansicht-Modul und dann der Spielinhalt heruntergeladen. Das kann dauern.

## So spielst du

1. Öffne die App, melde dich wie gewohnt an und wähle einen Server (im Hub oder per Adresse).
2. Warte auf die Downloads. Du musst nichts einschalten: Die App erkennt selbst, dass es ein OpenDream-Spiel ist, und aktiviert den unten beschriebenen Modus.
3. Spiele mit dem Stick, Berührungen und der Tastatur. Die Oberflächenfenster des Spiels öffnen sich als Panels (siehe unten).

## Was bei OpenDream anders ist

- **Ein Fenster.** Android zeigt ein Fenster, daher öffnen sich die Popup-Fenster des Spiels (`browse()`-Fenster, eigene Panels des Spiels, tgui-Fenster) als Panels über dem Spiel. Ein Panel lässt sich an der Titelleiste verschieben, an den Rändern in der Größe ändern, schließen oder **minimieren**: Ein minimiertes Panel wandert in die Tab-Leiste am unteren Bildschirmrand, und ein Tippen auf den Tab holt es zurück. Ein Panel ist nie größer als 90 % des Bildschirms, auch wenn das Spiel mehr verlangt. Ein Panel behält immer seine Titelleiste, selbst wenn das Spiel ein Fenster ohne Titelleiste angefordert hat, weil sie auf dem Handy die einzige Möglichkeit ist, es zu verschieben, zu minimieren oder zu schließen.
- **Webseiten.** HTML- und tgui-Seiten werden von Android WebView über ein kleines Modul gezeichnet, das die App herunterlädt und prüft (siehe [so funktioniert es](../webview-module.md), auf Englisch). Ein Finger scrollt, Tippen klickt. Es sind höchstens 8 Seiten gleichzeitig offen; entzieht Android einer Seite den Renderer, wird die Seite neu aufgebaut (bis zu 3-mal).
- **Tastatur.** Die Bildschirmtastatur öffnet sich nur, wenn du ein Textfeld antippst (Chatzeile, Formularfeld auf einer Seite). Verschiebt das Spiel selbst den Tastaturfokus, zum Beispiel nach einem Klick auf die Karte, bleibt die Tastatur geschlossen.
- **Stick.** Der Stick drückt die **Pfeiltasten**, mit denen man sich in BYOND-Spielen bewegt (W/A/S/D funktionieren nur in ihrem „Hotkey-Modus“). Standardmäßig sitzt er unten links auf der Karte. Für diagonale Bewegung werden zwei Pfeiltasten gehalten.
- **2.5D-Ansicht.** Auf Servern mit 2.5D-Ansicht ist das Zeichnen auf Handys begrenzt, damit es spielbar bleibt; siehe die Tabelle unten.

## Änderungen auf der Serverseite

Vieles davon hängt vom **Client**-Code von OpenDream ab, den der Server an die Spieler sendet, daher kann nur der Serverbetreiber ihn hinzufügen. Die hier genannten Änderungen am OpenDream-Client gibt es upstream in OpenDream noch nicht. Die App verbindet sich trotzdem und spielt auf einem Server ohne sie, mit folgenden Unterschieden:

| Funktion | Ohne Client-Änderungen | Mit ihnen |
| --- | --- | --- |
| Fensterposition per `winset pos` | Popups öffnen sich zentriert und gestaffelt. Das Panel lässt sich weiterhin an seiner Titelleiste verschieben. | Die Position wird angewendet (über einen Befehl der Android-Engine), sodass das Spiel Fenster platzieren kann. |
| tgui-Fenster an der eigenen Kopfzeile ziehen | Funktioniert nicht: `winget` antwortet weiter mit der Position aus dem Skin, daher bewegt sich tgui nie davon weg. Nutze die Titelleiste des Panels. | Funktioniert: `winget` liefert die gespeicherte Position. |
| Option `titlebar` bei `browse()` | Wird ignoriert. Ein tgui-Fenster mit eigener Titelleiste bekommt zusätzlich die Panel-Titelleiste mit Beschriftung. | Das Fenster wird ohne Titelleiste erstellt; das Panel behält trotzdem eine schmale Leiste ohne Beschriftung. |
| Option `can_resize` bei `browse()` | Wird ignoriert. Jedes Panel lässt sich in der Größe ändern. | Wird ebenfalls ignoriert: Die Engine kann die Größenänderung eines Fensters nicht verbieten, daher lässt sich jedes Panel in der Größe ändern. |
| `cef_to_byond` (wie tgui Aufrufe sendet) | tgui funktioniert weiter über `byond://`-Links, aber schnell aufeinanderfolgende Aufrufe können sich gegenseitig ersetzen, und sehr lange Aufrufe (ab 2048 Zeichen) können abgeschnitten werden, sodass manche Oberflächenaktionen verloren gehen können. | Aufrufe werden nacheinander in der richtigen Reihenfolge gesendet, keiner geht verloren. |
| Warndialoge | Sie erscheinen, können aber beengt sein (Text am Rand abgeschnitten) oder in einem dunklen Skin schwer lesbar sein. | Sie werden mit der Schrift des Skins vermessen und auf dem Hintergrund des Skins gezeichnet. |
| Seitentitel von `browse()`-Fenstern | Die Titelleiste des Panels zeigt keinen Seitentitel. | Die Titelleiste zeigt den Seitentitel (ein Titel aus dem Skin oder aus `winset` hat weiterhin Vorrang). |
| Qualitätsgrenze der 2.5D-Ansicht | Die 2.5D-Ansicht wird in voller Skalierung gezeichnet, was auf einem Handy zu langsam sein kann. | Auf Handys wird sie mit höchstens 1 Pixel pro Icon-Pixel gezeichnet. Die Einstellung heißt `opendream.view3d_max_scale`; 0 bedeutet keine Begrenzung. |

Verhält sich ein Fenster auf deinem Server seltsam, frage die Administration, ob der Server Änderungen am OpenDream-Client hat.

## Bekannte Einschränkungen

- Nur Engine 299.2.7 oder 300.0.4 und nur ARM64 (siehe oben). Server mit anderen Engines zeigen die übliche Meldung „nicht verfügbar“ oder laufen ohne Webseiten. Server, die noch auf 299.2.x laufen, verbinden sich ohne Web-Fenster, bis sie aktualisiert sind: Das Web-Ansicht-Modul ist jetzt für 300.0.4 gebaut.
- Alles in einem OpenDream-Spiel hängt vom Servercode ab. Melde Probleme über einen [Geräte-Bericht](https://github.com/jknpj/SS14-Android/issues/new?template=device-report.yml) oder einen [Fehlerbericht](https://github.com/jknpj/SS14-Android/issues/new/choose) und lies [Logs teilen](share-logs.md), bevor du ein Log anhängst.
- Der verschiebbare Stick und die UI-Taste aus 0.14.0 stecken in der Engine 299.2.7 oder 300.0.4 und funktionieren daher auf jedem Server, der eine von beiden verwendet, auch auf SS14-Servern; siehe [Installation und Steuerung](install.md).
