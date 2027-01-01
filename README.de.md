[English](README.md) | [Português (Brasil)](README.pt-BR.md) | [Русский](README.ru.md) | [Українська](README.uk.md) | [Polski](README.pl.md) | Deutsch | [Español](README.es.md) | [简体中文](README.zh-CN.md) | [Français](README.fr.md)

> Gepflegter Fork von [CibargStar/SS14-Android](https://github.com/CibargStar/SS14-Android) (MIT). Der englische Text ist maßgeblich; dies ist seine Übersetzung.

# Space Station 14 – Android

<img src="src/SS14.Android/Resources/drawable-nodpi/ss14_logo.png" width="80" alt="Space Station 14">

[![Android build](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml)
[![Engine builds](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml)

Ein inoffizieller Android-Port von Space Station 14 auf Basis des **originalen SS14.Launcher und RobustToolbox**. Die plattformspezifischen Änderungen liegen als [Patches](patches/README.md) gegen festgelegte Upstream-Quellen vor (die technische Dokumentation ist auf Englisch).

**Betreuer:** [jknpj](https://github.com/jknpj). **Ursprünglicher Autor:** [CibargStar](https://github.com/CibargStar), der den Port bis 0.12.0-dev geschrieben hat; die erste mobile Anpassung stammt von SolomonNumb1 und Ixee24 (siehe [patches/README.md](patches/README.md) und die [Lizenzen](#lizenzen)). Dieser Fork aktualisiert die unterstützten Engines, ersetzt die Signaturschlüssel durch eigene und baut das APK im Release-Modus. Er steht in keiner Verbindung zu Space Wizards.

**Experimentelle Alpha.** Ziel ist die Verbindung zu beliebigen Servern. Derzeit werden 10 Engine-Versionen unterstützt; die Unterstützung aller Forks und eine vollständige Spielrunde sind nicht verifiziert. Berichte von Testern sind willkommen (siehe [Ausprobieren](#ausprobieren-tester-gesucht)). [Kompatibilität](docs/compatibility.md) · [Prüfergebnisse](docs/current-validation.md) (auf Englisch).

**Neu in 0.14.0: OpenDream-Spiele.** Du kannst jetzt BYOND-Spiele spielen, die auf [OpenDream](https://github.com/OpenDreamProject/OpenDream)-Servern laufen (z. B. vgstation13). Erforderlich sind ein ARM64-Handy, App-Version 0.14.0 oder neuer und die Engine 300.0.1 (die App führt sie mit der korrigierten 300.0.4 aus); am besten funktioniert es auf Servern mit einigen OpenDream-Client-Änderungen, die es upstream noch nicht gibt. [OpenDream-Spiele](docs/de/opendream.md). Auf jedem Server mit Engine 299.2.2 (mit 299.2.7 ausgeführt), 299.2.7, 300.0.1 (mit 300.0.4 ausgeführt) oder 300.0.4 (auch SS14-Servern) lassen sich außerdem der Stick und die **UI**-Taste verschieben; andere Engines haben das noch nicht. Das Teilen von Logs ist übersichtlicher geworden ([was das Archiv enthält](docs/de/share-logs.md)). Wie es weitergeht, steht in der [ROADMAP](ROADMAP.md) (auf Englisch).

## Ausprobieren (Tester gesucht)

Dies ist ein **Vorab-Release** und braucht Tester.

1. Lade das APK vom [Release 0.14.0](https://github.com/jknpj/SS14-Android/releases/tag/android-host-0.14.0) herunter: `SS14-Android-0.14.0-arm64-coreclr.apk` für fast alle Handys oder `SS14-Android-0.14.0-x64-coreclr.apk` für Emulatoren (OpenDream-Spiele brauchen ARM64). Meldet Android einen Signaturkonflikt mit einem älteren Paket, entferne zuerst dieses Paket. Erlaube auf Nachfrage die Installation aus dem Browser oder Dateimanager. [Installationsdetails](docs/de/install.md).
2. Öffne die App, melde dich an und wähle wie gewohnt einen Server im Hub.

Was dich erwartet: Beim ersten Verbinden wird die Engine für den Server und danach sein Inhalt heruntergeladen; das kann dauern (Server mit Goob-Inhalt sind groß). Danach wird das Heruntergeladene wiederverwendet.

Bekanntes Problem: Auf manchen Mali-GPUs werden einige benutzerdefinierte Shader möglicherweise vereinfacht dargestellt. Ein Shader, der sich nicht kompilieren lässt, stoppt das Spiel nicht mehr: Die Engine versucht es erneut und zeichnet ihn andernfalls als einfachen Sprite. Diese Korrektur steckt in allen 10 Engines.

Um zu berichten, wie es lief, öffne einen [Geräte-Bericht](https://github.com/jknpj/SS14-Android/issues/new?template=device-report.yml) (Portugiesisch ist ebenfalls möglich). Um ein Log anzuhängen, öffne in der App „Einstellungen“ und tippe auf „Log Ordner öffnen“: Es erscheint der Dialog „Share logs“ (auf Englisch; „Logs teilen“) mit einer Liste optionaler Zusätze, danach wird das Archiv erstellt und das Teilen-Menü geöffnet ([was das Archiv enthält](docs/de/share-logs.md)). **Das Archiv enthält immer den Namen deines SS14-Kontos und Serveradressen (kein Passwort), und Issues sind öffentlich**, hänge es also nur an, wenn du damit einverstanden bist. Engine-Abdeckung und Einschränkungen: [Kompatibilität](docs/compatibility.md) (auf Englisch).

Die weiteren Sprachen stehen in der ersten Zeile dieser Seite.

## Herunterladen

APK-Builds werden auf der [Release-Seite](https://github.com/jknpj/SS14-Android/releases) als `android-host-*` veröffentlicht (das erste Release dieses Forks war 0.13.0; aktuell ist 0.14.0) · [Installation und Steuerung](docs/de/install.md) · [Änderungen](CHANGELOG.md) (auf Englisch)

Wähle für ARM64-Geräte `arm64-coreclr.apk`, für x86-64 `x64-coreclr.apk`. Das APK enthält Launcher, Loader und Laufzeitumgebung; Engines sind nicht enthalten. Engine und Serverinhalt lädt die App herunter. Separate Spieldateien oder ein lokaler Server sind nicht nötig.

Prüfe die Signatur vor der Installation: `apksigner verify --print-certs` muss den SHA-256-Fingerabdruck des Zertifikats `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e` anzeigen (er steht auch in [updates/apk-certificate-sha256.txt](updates/apk-certificate-sha256.txt)).

## Unterstützte Engine-Versionen

Server und Spieler stammen aus einer einzigen Hub-Momentaufnahme (23. Dezember 2026, 00:13 UTC) nach Auflösung der offiziellen Weiterleitungen; die Spielerzahlen ändern sich ständig. Aufgeführt sind die korrigierten Punkt-Releases vom 1. Januar 2027. Die Zahlen sind die Werte dieser Momentaufnahme für die zuvor veröffentlichten Versionen (die jetzt von diesen korrigierten Releases bedient werden); der Katalog leitet außerdem weitere Versionen jeder Linie auf sie um (zum Beispiel 284.0.0 bis 284.0.9, 289.0.11, 291.0.8, 293.0.7, 298.0.0 bis 298.0.2, 299.1.2 und 299.2.0), die tatsächliche Abdeckung ist also etwas höher.

| Engine | Ersetzt | Server | Spieler |
| --- | --- | --- | --- |
| 300.0.4 | 300.0.0 bis 300.0.3 | - | - |
| 299.3.5 | 299.3.0 bis 299.3.4 | 2 | 71 |
| 299.2.7 | 299.2.0 bis 299.2.6 | 13 | 513 |
| 299.1.7 | 299.1.0 bis 299.1.6 | 5 | 53 |
| 298.0.8 | 298.0.0 bis 298.0.7 | 1 | 219 |
| 297.0.9 | 297.0.0 bis 297.0.8 | 49 | 476 |
| 293.0.12 | 293.0.0 bis 293.0.11 | 9 | 59 |
| 291.0.13 | 291.0.0 bis 291.0.12 | 4 | 36 |
| 289.0.16 | 289.0.0 bis 289.0.15 | 14 | 66 |
| 284.0.15 | 284.0.0 bis 284.0.14 | 2 | 55 |

Zusammen decken diese Versionen 99 der 180 antwortenden Hub-Server und 1 548 von 2 010 Spielern (77 %) in dieser Momentaufnahme ab. Das ist eine Zählung der angeforderten Engine-Versionen und keine Aussage, dass auf diesen Servern gespielt werden kann. Die größten noch nicht portierten Versionen sind 270.1.12 und 270.1.11 (16 Server, 211 Spieler) sowie 278.0.8 (2 Server, 69 Spieler); ihre Patches erfordern manuelle Konfliktlösung. [Details](docs/compatibility.md) (auf Englisch).

**Server mit zurückgezogenen Builds werden über die offizielle Weiterleitung bedient.** Am 24. Dezember 2026 haben Space Wizards das vorherige Punkt-Release jeder Linie als `insecure` markiert (Sicherheitskorrektur) und auf das korrigierte Punkt-Release umgeleitet; ein Server, der eine zurückgezogene Version meldet (zum Beispiel 299.2.2, 299.3.0 oder 297.0.4), erhält daher die korrigierte Engine (299.2.7, 299.3.5 bzw. 297.0.9), genau wie im offiziellen Launcher. Die zurückgezogenen Binärdateien werden nicht mehr angeboten, und der Launcher prüft das Ziel weiterhin gegen das offizielle Manifest ([Widerruf](docs/updates.md#revocation), auf Englisch). Es wird angenommen, dass der Server mit dem korrigierten Build kompatibel ist; so verhält sich auch der offizielle Launcher. Ob ein bestimmter Server funktioniert, hängt von seiner Engine-Version und seinem Inhalt ab; siehe [Kompatibilität](docs/compatibility.md) (auf Englisch).

## Vertrauensmodell

Das unterscheidet sich vom offiziellen Launcher; lies es, bevor du dich mit deinem Hauptkonto anmeldest.

- **Die Engine ist von diesem Fork signiert, nicht von Space Wizards.** Die offiziellen Engine-Builds sind für Desktop-Plattformen gedacht, daher verwendet dieser Port eigene Android-Builds von RobustToolbox. Der Loader prüft jedes Engine-Paket mit einem im APK fest eingebauten öffentlichen Ed25519-Schlüssel ([updates/android-engine-public.pub](updates/android-engine-public.pub), SHA-256 der rohen 32 Schlüsselbytes `c05185a369510ff5df015fbecd4fa8c6bb7e1b556424405beaf8194390392f96`) und nicht mit dem offiziellen SS14-Schlüssel. Wer den passenden privaten Schlüssel besitzt und den Katalog veröffentlichen kann, kann Engine-Code ohne APK-Update und ohne Rückfrage auf jede Installation ausliefern. Die Engine selbst ist vertrauenswürdiger Code und läuft nicht in einer Sandbox; Verifier und Sandbox für *Serverinhalt* (`AssemblyTypeChecker`) bleiben aktiv.
- **Wo die Schlüssel liegen.** Der APK-Keystore und der Signaturschlüssel für Engines werden lokal erzeugt und nur verschlüsselt außerhalb dieses Repositorys und außerhalb von GitHub aufbewahrt (es gibt keine Repository-Secrets). Die CI baut Entwicklungsartefakte, die mit Einmalschlüsseln signiert sind; der Betreuer prüft sie und signiert lokal. Im Repository liegen nur der öffentliche Schlüssel und der Zertifikat-Fingerabdruck.
- **Offizielle Widerrufe werden beachtet, und im Fehlerfall wird blockiert (fail closed).** Vor dem Start einer Engine ruft der Launcher das offizielle Engine-Manifest ab und weigert sich, eine Version zu starten, die Space Wizards als `insecure` markieren, direkt oder über Manifest-Weiterleitungen, selbst wenn der Katalog des Forks sie noch enthält. Die letzte gute Kopie wird (mit Abrufzeitpunkt) im privaten Speicher der App abgelegt. Schlägt der Abruf aus irgendeinem Grund fehl, wird die gespeicherte Kopie verwendet, sofern sie höchstens 7 Tage alt ist; andernfalls startet die Engine nicht, und der Launcher meldet, dass er die Engine nicht gegen die offizielle Widerrufsliste prüfen konnte, und bittet darum, online zu gehen und es erneut zu versuchen. Auch der Katalog-Generator weigert sich, eine widerrufene Version zu veröffentlichen. [Details](docs/updates.md#revocation) (auf Englisch).
- **Release-Build.** Das APK ist im Release-Modus gebaut, nicht debugbar und mit dem Keystore dieses Forks signiert (v2/v3). Der Schlüssel ist neu: Mit einem Debug-Schlüssel signierte Builds von CibargStar gelten für diesen Fork nicht als vertrauenswürdig.
- **Update-Quelle.** Die App liest Kataloge von `raw.githubusercontent.com/jknpj/SS14-Android/updates/` und lädt Engines und APKs aus den Releases dieses Repositorys ausschließlich über HTTPS herunter. Mit einem anderen Schlüssel signierte Dateien bestehen die Signaturprüfung nicht, und die Verbindung wird abgebrochen; eine zuvor installierte Engine bleibt erhalten.

## Funktionen

- Originaler Launcher: offizieller Hub, Konten, Favoriten und Direktverbindung.
- Spielclient in einem eigenen Prozess; Engine-Signaturprüfungen und Inhalts-Sandbox bleiben erhalten (mit dem oben beschriebenen Vertrauensanker).
- Automatischer Download und automatische Aktualisierung des passenden Engine-Builds vor dem Verbinden.
- Launcher-Updates werden im Hintergrund geladen und über die Android-Bestätigung installiert; [so funktioniert es](docs/updates.md) (auf Englisch).
- Stick, Gesten zum Zoomen per Pinch und zum Drehen der Kamera, Vollbildmodus.
- Optionale [Anpassung von Chat, Menü, Lobby, Charaktereditor, Late Join und Handbuch](docs/mobile-ui.md) (auf Englisch).
- Skalierung einstellen, Stick ausblenden und FPS/CPU/Speicher-Anzeige über die **UI**-Taste.
- Verschiebbarer Stick (Finger etwa 0,6 s darauf halten, bis er golden wird, dann ziehen) und ziehbare **UI**-Taste mit Zurücksetzen in den Anzeigeeinstellungen — auf Servern mit Engine 299.2.2 (mit 299.2.7 ausgeführt), 299.2.7, 300.0.1 (mit 300.0.4 ausgeführt) oder 300.0.4. Siehe [Installation und Steuerung](docs/de/install.md).
- OpenDream-Spiele (BYOND): Ein-Fenster-Modus mit verschiebbaren, minimierbaren Panels, WebView-Host für HTML-/tgui-Seiten, Tastatur nur beim Antippen eines Textfelds und ein Stick, der Pfeiltasten drückt. [OpenDream-Spiele](docs/de/opendream.md).
- Ein Dialog „Share logs“ (auf Englisch), der vor dem Erstellen des Archivs zeigt, was darin enthalten ist: [was das Archiv enthält](docs/de/share-logs.md).

## Dokumentation

| Aufgabe | Dokument |
| --- | --- |
| Installieren, auf dem Handy prüfen, Logs sammeln | [Installation](docs/de/install.md) |
| OpenDream-Spiele (BYOND) spielen | [OpenDream-Spiele](docs/de/opendream.md) |
| Wissen, was das Log-Archiv enthält | [Logs teilen](docs/de/share-logs.md) |
| Aus dem Quellcode bauen | [Bauen](docs/building.md) (auf Englisch) |
| Den Aufbau des Ports verstehen | [Architektur](docs/architecture.md) (auf Englisch) |
| Prüfungen ausführen | [Testen](docs/testing.md) (auf Englisch) |
| Ein signiertes Release veröffentlichen | [Veröffentlichen](docs/releasing.md) (auf Englisch) |
| Änderungen beitragen | [CONTRIBUTING](CONTRIBUTING.md) (auf Englisch) |
| Die nächsten Aufgaben ansehen | [ROADMAP](ROADMAP.md) (auf Englisch) |
| In einer anderen Sprache lesen | Die erste Zeile jeder Seite listet die Übersetzungen: `README.<lang>.md` und `docs/<lang>/` für pt-BR, ru, uk, pl, de, es, zh-CN und fr |

Der englische Text ist maßgeblich. Die deutschen Dateien (`README.de.md`, `docs/de/`) müssen in derselben Änderung aktualisiert werden wie ihre englischen Originale.

## Lizenzen

Der Integrationscode steht unter der [MIT](LICENSE)-Lizenz. Upstream, Ressourcen und native Bibliotheken behalten ihre eigenen Lizenzen. [Quellen der Anpassungen und Autoren](patches/README.md). SS14-Symbol: AftrLite, CC-BY-SA-4.0; [Quellenangabe](src/SS14.Android/Assets/ss14-icon-attribution.txt).
