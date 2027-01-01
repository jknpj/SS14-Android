[English](../install.md) | [Português (Brasil)](../pt-BR/install.md) | [Русский](../ru/install.md) | [Українська](../uk/install.md) | Polski | [Deutsch](../de/install.md) | [Español](../es/install.md) | [简体中文](../zh-CN/install.md) | [Français](../fr/install.md)

# Instalacja i sterowanie

> **Status:** APK tego forka zostało zweryfikowane statycznie (podpis, manifest, zawartość). Lista kontrolna na końcu tej strony czeka jeszcze na wykonanie.

Wymagania: Android 8 / API 26+, ARM64 lub x86-64, dostęp do internetu i wolne miejsce na silniki oraz zawartość. Ilość zależy od serwera. Gry na OpenDream (BYOND) wymagają telefonu z ARM64 i aplikacji w wersji 0.14.0 lub nowszej: [Gry na OpenDream](opendream.md). [Ograniczenia platformy](../compatibility.md) (po angielsku).

## Instalacja

1. Otwórz [Releases](https://github.com/jknpj/SS14-Android/releases?q=android-host&expanded=true) i wybierz najnowsze `android-host-*`.
2. Pobierz `arm64-coreclr.apk` dla ARM64 lub `x64-coreclr.apk` dla x86-64.
3. Opcjonalnie sprawdź podpis: `apksigner verify --print-certs` musi pokazać skrót SHA-256 certyfikatu `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e`. Zezwól na instalację z przeglądarki lub menedżera plików i zainstaluj APK. Wydanie z tym samym podpisem instaluje się w miejsce poprzedniego. Jeśli Android zgłasza konflikt podpisu ze starszym pakietem, najpierw odinstaluj ten pakiet (to usuwa jego dane).
4. Otwórz Space Station 14, zaloguj się na konto, wybierz serwer z huba lub wpisz adres.
5. Poczekaj, aż pobierze się silnik i zawartość. W APK nie ma silników; przy ponownym wejściu pobierane są tylko zmienione pakiety. Osobne archiwum gry ani lokalny serwer nie są potrzebne.

Jeśli wersja silnika nie została jeszcze przeniesiona, podaj serwer i żądaną wersję w [issue](https://github.com/jknpj/SS14-Android/issues/new/choose).

## Aktualizacje

Launcher sam sprawdza i pobiera nowe APK. Naciśnij **"Install update"** („Zainstaluj aktualizację”; ten napis w aplikacji jest po angielsku) i potwierdź instalację w Androidzie. **"Continue"** („Kontynuuj”) pozwala odłożyć aktualizację. Przed każdym połączeniem potrzebny silnik jest sprawdzany i w razie potrzeby aktualizowany, także o poprawki tej samej wersji. [Szczegóły](../updates.md) (po angielsku).

## Sterowanie

- **Drążek:** dostępny w grze; w lobby ukryty. Osiem kierunków; po puszczeniu lub utracie fokusu ruch ustaje. Przez **UI** można zmienić skalę i ukryć drążek.
- **Przesuwanie drążka (0.14.0; serwery z silnikiem 299.2.2 (uruchamiany na 299.2.7), 299.2.7, 300.0.1 (uruchamiany na 300.0.4) lub 300.0.4, także SS14):** przytrzymaj palec na drążku bez sterowania przez ok. 0,6 sekundy, aż zmieni kolor na złoty, potem przeciągnij go, gdzie chcesz, i puść palec. Miejsce zostaje zapamiętane. Serwery SS14 i gry OpenDream zapamiętują swoje położenie osobno.
- **Przycisk UI (0.14.0; silnik 299.2.2 (uruchamiany na 299.2.7), 299.2.7, 300.0.1 (uruchamiany na 300.0.4) lub 300.0.4):** dotknięcie otwiera ustawienia ekranu; przeciągnięcie przesuwa przycisk, a jego miejsce zostaje zapamiętane. Domyślnie jest na górze pośrodku na serwerach SS14 (gdzie był zawsze) i w lewym górnym rogu mapy w grach OpenDream.
- **Reset położeń (silnik 299.2.2 (uruchamiany na 299.2.7), 299.2.7, 300.0.1 (uruchamiany na 300.0.4) lub 300.0.4):** w ustawieniach ekranu (przycisk **UI**) jest przycisk **"Reset joystick and UI button positions"** („Zresetuj położenie drążka i przycisku UI”), który przywraca oba elementy na miejsca domyślne. Napis na przycisku aplikacja pokazuje po angielsku (lub po portugalsku).
- **Kamera:** dwa palce na wolnym polu gry: szczypnięcie — powiększenie 1–4×, obrót — obracanie. Drążek uwzględnia obrót, wybór przedmiotów uwzględnia położenie kamery. Zakres widzenia serwera zostaje zachowany.
- **Interfejs mobilny:** pole wyboru **"Mobile game interface"** („Mobilny interfejs gry”; ten napis w aplikacji jest po angielsku) w launcherze włącza [adaptację czatu, menu, lobby, edytora postaci i poradnika](../mobile-ui.md) (po angielsku). Wyłączenie przywraca oryginalny interfejs serwera przy następnym uruchomieniu gry.
- **Pełny ekran:** paski systemowe są ukryte; po przesunięciu od krawędzi Android może je na chwilę pokazać.

Gest kamery zaczyna się poza oknami, HUD-em i przyciskami, o ile pierwszy palec nie zaczął przytrzymania ani przeciągania w grze. Ukrycie drążka nie wyłącza gestów. Skala interfejsu jest też dostępna w sekcji launchera "In-game display and controls" („Ekran i sterowanie w grze”).

## Debug

Otwórz **UI → Debug**. Panel pokazuje FPS, średni czas klatki, CPU procesu gry, pamięć procesu (PSS), pamięć zarządzaną .NET oraz wolną/całkowitą RAM. Odświeża się raz na sekundę i tylko dopóki jest otwarty.

CPU jest znormalizowane do liczby rdzeni: jeden zajęty rdzeń z ośmiu to ok. 12,5%. Pamięć .NET wchodzi w skład pamięci procesu; nie dodawaj jej do PSS. Launcher działa jako osobny proces.

## Sprawdzanie nowego wydania

1. Hub działa na pełnym ekranie; paski systemowe są ukryte, a każdy serwer zajmuje jeden wiersz. Sprawdź konto i ulubione.
2. Gra się ładuje. Drążek zatrzymuje postać po puszczeniu, także gdy trzymany jest drugi palec.
3. Debug odświeża odczyty, zamyka się i otwiera ponownie.
4. Kamera przybliża i obraca; po obrocie działają ruch i wybór przedmiotów.
5. Poradnik mieści się na ekranie, zamyka się i przewija. W lobby czat jest przypięty do dołu prawej kolumny, równo z jej krawędziami i nie jest ukryty; akcje, informacje i postać są dostępne na kartach, a Credits i utwór nie są ucięte. W edytorze sprawdź wybór sekcji, kolory, obrót podglądu, zapis i reset; formularz nie powinien wymagać przewijania w poziomie.
6. Late Join mieści się na ekranie, działy się przełączają, role i ograniczenia są widoczne. Czat w rundzie przełącza się między trybem ukrytym, minimalnym i pełnym. Menu się zwija, ikony są wyśrodkowane, przyciski reagują od pierwszego dotknięcia. Działają historia, kanały, filtry, wysyłanie i klawiatura.
7. Po wyłączeniu interfejsu mobilnego i ponownym uruchomieniu gry wraca oryginalny układ serwera.
8. Przy zminimalizowaniu w trakcie ruchu postać się zatrzymuje; po powrocie przywracany jest pełny ekran. Klawiatura otwiera się i zamyka.

## Logi

[Raport](https://github.com/jknpj/SS14-Android/issues/new/choose) wymaga wersji APK, urządzenia i Androida, serwera, wersji silnika, kroków oraz — opcjonalnie — logu. W launcherze otwórz „Opcje” i użyj „Otwórz folder dzienników”. Od 0.14.0 otwiera to okno **"Share logs"** („Udostępnij logi”; ten napis jest po angielsku) z listą opcjonalnych dodatków (ślady awarii, log telefonu, log stron internetowych), zanim cokolwiek zostanie zbudowane; potem powstaje archiwum i otwiera się menu udostępniania Androida. [Co zawiera archiwum](share-logs.md). Przy awarii Androida przydatne jest też `adb logcat`. **Archiwum zawsze zawiera nazwę Twojego konta SS14 i adresy serwerów (bez hasła), a issues są publiczne:** dołączaj je tylko wtedy, gdy Ci to odpowiada, i usuń dane osobowe oraz adresy prywatnych serwerów. Raporty po portugalsku są mile widziane; zob. [wersję portugalską](../pt-BR/install.md).
