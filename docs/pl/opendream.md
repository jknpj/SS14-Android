[English](../opendream.md) | [Português (Brasil)](../pt-BR/opendream.md) | [Русский](../ru/opendream.md) | [Українська](../uk/opendream.md) | Polski | [Deutsch](../de/opendream.md) | [Español](../es/opendream.md) | [简体中文](../zh-CN/opendream.md) | [Français](../fr/opendream.md)

# Gry na OpenDream

Od wersji 0.14.0 aplikacja potrafi dołączać do gier BYOND działających na serwerach [OpenDream](https://github.com/OpenDreamProject/OpenDream), na przykład vgstation13. To funkcja nieoficjalna, niepowiązana z OpenDream, BYOND ani Space Wizards. Sam OpenDream wciąż się rozwija, więc niektóre gry lub funkcje mogą nie działać.

## Czego potrzebujesz

- **Aplikacji w wersji 0.14.0 lub nowszej.** Starsze wersje zatrzymują się z komunikatem „Ta gra wymaga dodatkowej funkcjonalności, która nie jest wspierana na twojej platformie. Spróbuj ponownie później lub połącz się z innym serwerem.”
- **Telefonu z ARM64.** Moduł stron internetowych jest zbudowany tylko dla ARM64, więc buildy x86-64 (emulatory) nie mogą dołączać do gier na OpenDream.
- **Serwera na silniku 300.0.1 (wersji, której używa OpenDream).** Od 1 stycznia aplikacja uruchamia go na poprawionym 300.0.4, który ma ten sam tryb jednego okna i przebudowany moduł widoku internetowego. Aplikacja pobiera go automatycznie. [Obsługiwane silniki](../compatibility.md) (po angielsku).
- Dostępu do internetu. Pierwsze połączenie pobiera silnik 300.0.4, potem moduł widoku internetowego, potem zawartość gry. To może chwilę potrwać.

## Jak grać

1. Otwórz aplikację, zaloguj się jak zwykle i wybierz serwer (z huba lub po adresie).
2. Poczekaj na pobieranie. Niczego nie trzeba włączać: aplikacja sama zauważa, że to gra OpenDream, i włącza tryb opisany poniżej.
3. Graj za pomocą drążka, dotknięć i klawiatury. Okna interfejsu gry otwierają się jako panele (zob. niżej).

## Czym różni się gra na OpenDream

- **Jedno okno.** Android pokazuje jedno okno, więc wyskakujące okna gry (okna `browse()`, własne panele gry, okna tgui) otwierają się jako panele nad grą. Panel można przesuwać za pasek tytułu, zmieniać mu rozmiar za krawędzie, zamykać albo **minimalizować**: zminimalizowany panel trafia na pasek kart u dołu ekranu, a dotknięcie jego karty go przywraca. Panel nigdy nie jest większy niż 90% ekranu, nawet jeśli gra prosi o więcej. Panel zawsze zachowuje swój pasek, nawet jeśli gra zażądała okna bez paska tytułu, bo na telefonie pasek to jedyny sposób, by je przesunąć, zminimalizować lub zamknąć.
- **Strony internetowe.** Strony HTML i tgui rysuje Android WebView przez mały moduł, który aplikacja pobiera i weryfikuje (zob. [jak to działa](../webview-module.md), po angielsku). Jeden palec przewija, dotknięcie klika. Jednocześnie otwartych jest najwyżej 8 stron; jeśli Android odbierze stronie renderer, strona jest odbudowywana (do 3 razy).
- **Klawiatura.** Klawiatura ekranowa otwiera się tylko po dotknięciu pola tekstowego (paska czatu, pola formularza na stronie). Gdy gra sama przenosi fokus klawiatury, na przykład po kliknięciu w mapę, klawiatura zostaje zamknięta.
- **Drążek.** Drążek naciska **strzałki**, na których poruszają się gry BYOND (W/A/S/D działają tylko w ich „trybie skrótów”). Domyślnie jest w lewym dolnym rogu mapy. Dla przekątnej przytrzymywane są dwie strzałki.
- **Widok 2.5D.** Na serwerach z widokiem 2.5D rysowanie na telefonach jest ograniczone, aby dało się grać; zob. tabelę poniżej.

## Zmiany po stronie serwera

Wiele z tego zależy od kodu **klienta** OpenDream, który serwer wysyła graczom, więc dodać go może tylko operator serwera. Wspomnianych tu zmian klienta OpenDream nie ma jeszcze w upstreamowym OpenDream. Aplikacja i tak łączy się i gra na serwerze, który ich nie ma, z następującymi różnicami:

| Funkcja | Bez zmian klienta | Z nimi |
| --- | --- | --- |
| Przesuwanie okna przez `winset pos` | Wyskakujące okna otwierają się wyśrodkowane i kaskadowo. Panel nadal można przesunąć za jego pasek. | Pozycja jest stosowana (poleceniem silnika Androida), więc gra może rozmieszczać okna. |
| Przeciąganie okien tgui za ich własny nagłówek | Nie działa: `winget` wciąż odpowiada pozycją ze skórki, więc tgui nigdy się z niej nie rusza. Użyj paska panelu. | Działa: `winget` zwraca zapisaną pozycję. |
| Opcja `titlebar` w `browse()` | Ignorowana. Okno tgui z własnym paskiem tytułu dostaje dodatkowo pasek panelu z napisem. | Okno jest tworzone bez paska tytułu; panel nadal zachowuje swój wąski pasek, bez napisu. |
| Opcja `can_resize` w `browse()` | Ignorowana. Rozmiar każdego panelu można zmieniać. | Także ignorowana: silnik nie może zablokować zmiany rozmiaru okna, więc rozmiar każdego panelu można zmieniać. |
| `cef_to_byond` (jak tgui wysyła wywołania) | tgui nadal działa przez linki `byond://`, ale wywołania następujące szybko po sobie mogą się nawzajem zastępować, a bardzo długie (2048 znaków lub więcej) mogą zostać ucięte, więc część akcji interfejsu może zginąć. | Wywołania są wysyłane jedno po drugim, po kolei, i żadne nie ginie. |
| Okna alertów | Pojawiają się, ale mogą być ciasne (tekst ucięty przy krawędzi) lub trudne do odczytania w ciemnej skórce. | Mierzone czcionką skórki i rysowane na tle skórki. |
| Tytuły stron okien `browse()` | Pasek panelu nie pokazuje tytułu strony. | Pasek pokazuje tytuł strony (tytuł ze skórki lub z `winset` nadal ma pierwszeństwo). |
| Ograniczenie jakości widoku 2.5D | Widok 2.5D rysuje się w pełnej skali, co na telefonie może być za wolne. | Na telefonach rysuje się w skali najwyżej 1 piksela na piksel ikony. Ustawienie to `opendream.view3d_max_scale`; 0 oznacza brak limitu. |

Jeśli okno na Twoim serwerze zachowuje się dziwnie, zapytaj obsługę, czy serwer ma zmiany klienta OpenDream.

## Znane ograniczenia

- Tylko silnik 299.2.7 lub 300.0.4 i tylko ARM64 (zob. wyżej). Serwery na innych silnikach pokazują zwykły komunikat „niedostępne” albo działają bez stron internetowych. Serwery, które nadal działają na 299.2.x, łączą się bez paneli internetowych, dopóki się nie zaktualizują: moduł widoku internetowego jest teraz zbudowany dla 300.0.4.
- Wszystko w grze na OpenDream zależy od kodu serwera. Zgłaszaj problemy przez [raport o urządzeniu](https://github.com/jknpj/SS14-Android/issues/new?template=device-report.yml) lub [raport o błędzie](https://github.com/jknpj/SS14-Android/issues/new/choose) i przeczytaj [Udostępnianie logów](share-logs.md), zanim dołączysz log.
- Przesuwany drążek i przycisk UI z 0.14.0 są w silniku 299.2.7 lub 300.0.4, więc działają na każdym serwerze, który używa jednego z nich, także na serwerach SS14; zob. [Instalacja i sterowanie](install.md).
