[English](../install.md) | [Português (Brasil)](../pt-BR/install.md) | [Русский](../ru/install.md) | [Українська](../uk/install.md) | [Polski](../pl/install.md) | Deutsch | [Español](../es/install.md) | [简体中文](../zh-CN/install.md) | [Français](../fr/install.md)

# Installation und Steuerung

> **Status:** Das APK dieses Forks wurde statisch geprüft (Signatur, Manifest, Inhalt). Die Checkliste am Ende dieser Seite steht noch aus.

Voraussetzungen: Android 8 / API 26+, ARM64 oder x86-64, Internetzugang und freier Speicher für Engines und Inhalte. Der Umfang hängt vom Server ab. OpenDream-Spiele (BYOND) brauchen ein ARM64-Handy und die App in Version 0.14.0 oder neuer: [OpenDream-Spiele](opendream.md). [Plattformgrenzen](../compatibility.md) (auf Englisch).

## Installation

1. Öffne die [Releases](https://github.com/jknpj/SS14-Android/releases?q=android-host&expanded=true) und wähle das neueste `android-host-*`.
2. Lade `arm64-coreclr.apk` für ARM64 oder `x64-coreclr.apk` für x86-64 herunter.
3. Prüfe optional die Signatur: `apksigner verify --print-certs` muss den SHA-256-Fingerabdruck des Zertifikats `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e` anzeigen. Erlaube die Installation aus dem Browser bzw. Dateimanager und installiere das APK. Ein Release mit derselben Signatur lässt sich über das vorherige installieren. Meldet Android einen Signaturkonflikt mit einem älteren Paket, entferne zuerst dieses Paket (dabei werden seine Daten gelöscht).
4. Öffne Space Station 14, melde dich an, wähle einen Server im Hub oder gib eine Adresse ein.
5. Warte, bis Engine und Inhalt geladen sind. Im APK sind keine Engines enthalten; beim erneuten Beitreten werden nur geänderte Pakete geladen. Ein separates Spielarchiv oder ein lokaler Server sind nicht nötig.

Ist eine Engine-Version noch nicht portiert, nenne den Server und die angeforderte Version in einem [Issue](https://github.com/jknpj/SS14-Android/issues/new/choose).

## Updates

Der Launcher prüft und lädt ein neues APK selbst. Tippe auf **„Install update“** („Update installieren“; diese Beschriftung steht in der App auf Englisch) und bestätige die Installation in Android. Mit **„Continue“** („Weiter“) kannst du das Update aufschieben. Vor jeder Verbindung wird die benötigte Engine geprüft und bei Bedarf aktualisiert, auch bei Korrekturen derselben Version. [Details](../updates.md) (auf Englisch).

## Steuerung

- **Stick:** im Spiel verfügbar; in der Lobby ausgeblendet. Acht Richtungen; beim Loslassen oder Fokusverlust stoppt die Bewegung. Über **UI** lassen sich Skalierung und Sichtbarkeit des Sticks ändern.
- **Stick verschieben (0.14.0; Server mit Engine 299.2.2 (mit 299.2.7 ausgeführt), 299.2.7, 300.0.1 (mit 300.0.4 ausgeführt) oder 300.0.4, auch SS14):** Halte den Finger etwa 0,6 Sekunden auf dem Stick, ohne zu lenken, bis er golden wird, ziehe ihn dann an die gewünschte Stelle und lass los. Die Position wird gespeichert. SS14-Server und OpenDream-Spiele merken sich jeweils eine eigene Position.
- **UI-Taste (0.14.0; Engine 299.2.2 (mit 299.2.7 ausgeführt), 299.2.7, 300.0.1 (mit 300.0.4 ausgeführt) oder 300.0.4):** Tippen öffnet die Anzeigeeinstellungen; Ziehen verschiebt die Taste, ihre Position wird gespeichert. Standardmäßig sitzt sie auf SS14-Servern oben in der Mitte (wo sie immer war) und in OpenDream-Spielen oben links auf der Karte.
- **Positionen zurücksetzen (Engine 299.2.2 (mit 299.2.7 ausgeführt), 299.2.7, 300.0.1 (mit 300.0.4 ausgeführt) oder 300.0.4):** In den Anzeigeeinstellungen (**UI**-Taste) gibt es die Schaltfläche **„Reset joystick and UI button positions“** („Position von Stick und UI-Taste zurücksetzen“), die beide Elemente an ihre Standardplätze zurückbringt. Die App zeigt diese Beschriftung auf Englisch (oder Portugiesisch).
- **Kamera:** zwei Finger auf freier Spielfläche: Pinch — Zoom 1–4×, Drehen — Rotation. Der Stick berücksichtigt die Drehung, die Auswahl von Gegenständen die Kameraposition. Der serverseitige Sichtbereich bleibt erhalten.
- **Mobile Oberfläche:** Das Kontrollkästchen **„Mobile game interface“** („Mobile Spieloberfläche“; diese Beschriftung steht in der App auf Englisch) im Launcher aktiviert die [Anpassung von Chat, Menü, Lobby, Charaktereditor und Handbuch](../mobile-ui.md) (auf Englisch). Wird es deaktiviert, kehrt beim nächsten Spielstart die ursprüngliche Server-Oberfläche zurück.
- **Vollbild:** Die Systemleisten sind ausgeblendet; nach einem Wischen vom Rand kann Android sie kurz einblenden.

Die Kamerageste beginnt außerhalb von Fenstern, HUD und Tasten, solange der erste Finger kein Halten oder Ziehen im Spiel begonnen hat. Das Ausblenden des Sticks schaltet die Gesten nicht ab. Die Oberflächenskalierung ist auch im Launcher-Abschnitt „In-game display and controls“ („Anzeige und Steuerung im Spiel“) verfügbar.

## Debug

Öffne **UI → Debug**. Das Panel zeigt FPS, mittlere Frame-Zeit, CPU des Spielprozesses, Prozessspeicher (PSS), verwalteten .NET-Speicher und freien/gesamten RAM. Es aktualisiert sich einmal pro Sekunde und nur, solange es geöffnet ist.

Die CPU ist auf die Kernzahl normiert: ein ausgelasteter Kern von acht entspricht etwa 12,5 %. Der .NET-Speicher ist im Prozessspeicher enthalten; zähle ihn nicht zum PSS hinzu. Der Launcher läuft als eigener Prozess.

## Ein neues Release prüfen

1. Der Hub läuft im Vollbild; die Systemleisten sind ausgeblendet, die Serverzeilen einzeilig. Prüfe Konto und Favoriten.
2. Das Spiel lädt. Der Stick stoppt die Figur beim Loslassen, auch wenn ein zweiter Finger aufliegt.
3. Debug aktualisiert die Werte, lässt sich schließen und wieder öffnen.
4. Die Kamera zoomt und dreht; nach dem Drehen funktionieren Bewegung und Gegenstandsauswahl.
5. Das Handbuch passt auf den Bildschirm, lässt sich schließen und scrollen. In der Lobby ist der Chat unten in der rechten Spalte bündig mit deren Rändern verankert und nicht verdeckt; Aktionen, Info und Charakter sind über Tabs erreichbar, Credits und Titel sind nicht abgeschnitten. Prüfe im Editor Abschnittsauswahl, Farben, Drehung der Vorschau, Speichern und Zurücksetzen; das Formular darf kein horizontales Scrollen erfordern.
6. Late Join passt auf den Bildschirm, Abteilungen lassen sich wechseln, Rollen und Einschränkungen werden angezeigt. Der Chat in der Runde wechselt zwischen ausgeblendet, minimal und voll. Das Menü klappt zusammen, die Symbole sind zentriert, die Tasten reagieren auf das erste Tippen. Verlauf, Kanäle, Filter, Senden und Tastatur funktionieren.
7. Nach dem Ausschalten der mobilen Oberfläche und einem Neustart des Spiels kehrt das ursprüngliche Server-Layout zurück.
8. Beim Minimieren während der Bewegung bleibt die Figur stehen; nach der Rückkehr wird der Vollbildmodus wiederhergestellt. Die Tastatur öffnet und schließt sich.

## Logs

Ein [Bericht](https://github.com/jknpj/SS14-Android/issues/new/choose) braucht die APK-Version, Gerät und Android, Server, Engine-Version, Schritte und optional ein Log. Öffne im Launcher „Einstellungen“ und tippe auf „Log Ordner öffnen“. Seit 0.14.0 öffnet das den Dialog **„Share logs“** („Logs teilen“; diese Beschriftung steht auf Englisch) mit einer Liste optionaler Zusätze (Absturzspuren, Telefon-Log, Log der Webseiten), bevor etwas erstellt wird; danach wird das Archiv gebaut und das Android-Teilen-Menü geöffnet. [Was das Archiv enthält](share-logs.md). Bei einem Android-Absturz ist auch `adb logcat` nützlich. **Das Archiv enthält immer den Namen deines SS14-Kontos und Serveradressen (kein Passwort), und Issues sind öffentlich:** Hänge es nur an, wenn du damit einverstanden bist, und entferne persönliche Daten und Adressen privater Server. Berichte auf Portugiesisch sind willkommen; siehe die [portugiesische Fassung](../pt-BR/install.md).
