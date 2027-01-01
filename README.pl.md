[English](README.md) | [Português (Brasil)](README.pt-BR.md) | [Русский](README.ru.md) | [Українська](README.uk.md) | Polski | [Deutsch](README.de.md) | [Español](README.es.md) | [简体中文](README.zh-CN.md) | [Français](README.fr.md)

> Utrzymywany fork [CibargStar/SS14-Android](https://github.com/CibargStar/SS14-Android) (MIT). Tekst angielski jest wersją źródłową; to jest jego tłumaczenie.

# Space Station 14 – Android

<img src="src/SS14.Android/Resources/drawable-nodpi/ss14_logo.png" width="80" alt="Space Station 14">

[![Android build](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml)
[![Engine builds](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml)

Nieoficjalny port Space Station 14 na Androida, oparty na **oryginalnych SS14.Launcher i RobustToolbox**. Zmiany platformowe są trzymane w [łatkach](patches/README.md) do przypiętych źródeł upstream (dokumentacja techniczna jest po angielsku).

**Opiekun:** [jknpj](https://github.com/jknpj). **Pierwotny autor:** [CibargStar](https://github.com/CibargStar), który napisał port do wersji 0.12.0-dev; początkowa adaptacja mobilna pochodzi od SolomonNumb1 i Ixee24 (zob. [patches/README.md](patches/README.md) i [licencje](#licencje)). Ten fork aktualizuje obsługiwane silniki, zastępuje klucze podpisu własnymi i buduje APK w trybie Release. Nie ma żadnych powiązań ze Space Wizards.

**Eksperymentalna alfa.** Celem jest łączenie się z dowolnym serwerem. Obecnie obsługiwanych jest 10 wersji silnika; obsługa wszystkich forków i pełna runda gry nie zostały zweryfikowane. Raporty od testerów są mile widziane (zob. [Wypróbuj](#wypróbuj-potrzebni-testerzy)). [Zgodność](docs/compatibility.md) · [Wyniki weryfikacji](docs/current-validation.md) (po angielsku).

**Nowość w 0.14.0: gry na OpenDream.** Można teraz grać w gry BYOND działające na serwerach [OpenDream](https://github.com/OpenDreamProject/OpenDream) (np. vgstation13). Potrzebny jest telefon z ARM64, aplikacja w wersji 0.14.0 lub nowszej i silnik 300.0.1 (aplikacja uruchamia go na poprawionym 300.0.4); działa to najlepiej na serwerach, które mają pewne zmiany klienta OpenDream, których nie ma jeszcze w upstreamie. [Gry na OpenDream](docs/pl/opendream.md). Na każdym serwerze z silnikiem 299.2.2 (uruchamiany na 299.2.7), 299.2.7, 300.0.1 (uruchamiany na 300.0.4) lub 300.0.4 (także na serwerach SS14) drążek i przycisk **UI** można też przesuwać; inne silniki jeszcze tego nie mają. Udostępnianie logów jest jaśniejsze ([co zawiera archiwum](docs/pl/share-logs.md)). Co dalej, opisuje [ROADMAP](ROADMAP.md) (po angielsku).

## Wypróbuj (potrzebni testerzy)

To jest **wersja przedpremierowa** i potrzebuje testerów.

1. Pobierz APK z [wydania 0.14.0](https://github.com/jknpj/SS14-Android/releases/tag/android-host-0.14.0): `SS14-Android-0.14.0-arm64-coreclr.apk` dla prawie wszystkich telefonów albo `SS14-Android-0.14.0-x64-coreclr.apk` dla emulatorów (gry na OpenDream wymagają ARM64). Jeśli Android zgłosi konflikt podpisu ze starszym pakietem, najpierw odinstaluj ten pakiet. Gdy Android o to poprosi, zezwól na instalację z przeglądarki lub menedżera plików. [Szczegóły instalacji](docs/pl/install.md).
2. Otwórz aplikację, zaloguj się i wybierz serwer z huba jak zwykle.

Czego się spodziewać: pierwsze połączenie pobiera silnik dla danego serwera, a potem jego zawartość, co może chwilę potrwać (serwery oparte na zawartości Goob są duże). Kolejne połączenia korzystają z już pobranych plików.

Znany problem: na niektórych GPU Mali niektóre niestandardowe shadery mogą być renderowane w uproszczonej formie. Shader, który się nie kompiluje, nie zatrzymuje już gry: silnik próbuje jeszcze raz, a jeśli się nie uda, rysuje go jako zwykły sprite. Ta poprawka jest we wszystkich 10 silnikach.

Aby opisać, jak poszło, otwórz [raport o urządzeniu](https://github.com/jknpj/SS14-Android/issues/new?template=device-report.yml) (można pisać po portugalsku). Aby dołączyć log, otwórz w aplikacji „Opcje” i użyj „Otwórz folder dzienników”: pojawi się okno "Share logs" (po angielsku; „Udostępnij logi”) z listą opcjonalnych dodatków, potem powstanie archiwum i otworzy się menu udostępniania ([co zawiera archiwum](docs/pl/share-logs.md)). **Archiwum zawsze zawiera nazwę Twojego konta SS14 i adresy serwerów (bez hasła), a issues są publiczne**, więc dołączaj je tylko wtedy, gdy Ci to odpowiada. Pokrycie silników i ograniczenia: [Zgodność](docs/compatibility.md) (po angielsku).

Pozostałe języki są wymienione w pierwszym wierszu tej strony.

## Pobierz

Buildy APK są publikowane na [stronie wydań](https://github.com/jknpj/SS14-Android/releases) jako `android-host-*` (pierwszym wydaniem tego forka była 0.13.0; obecne to 0.14.0) · [Instalacja i sterowanie](docs/pl/install.md) · [Zmiany](CHANGELOG.md) (po angielsku)

Dla urządzeń ARM64 wybierz `arm64-coreclr.apk`; dla x86-64 — `x64-coreclr.apk`. APK zawiera launcher, loader i środowisko uruchomieniowe; silników w środku nie ma. Silnik i zawartość serwera pobiera aplikacja. Osobne pliki gry ani lokalny serwer nie są potrzebne.

Sprawdź podpis przed instalacją: `apksigner verify --print-certs` musi pokazać skrót SHA-256 certyfikatu `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e` (jest też w [updates/apk-certificate-sha256.txt](updates/apk-certificate-sha256.txt)).

## Obsługiwane wersje silnika

Serwery i gracze pochodzą z jednej migawki huba (23 grudnia 2026, 00:13 UTC), po rozwiązaniu oficjalnych przekierowań; liczba graczy stale się zmienia. Wymienione są poprawione wydania z 1 stycznia 2027. Liczby to dane z tej migawki dla wersji opublikowanych wcześniej (obsługują je teraz te poprawione wydania); katalog przekierowuje na nie także dalsze wersje każdej linii (na przykład 284.0.0–284.0.9, 289.0.11, 291.0.8, 293.0.7, 298.0.0–298.0.2, 299.1.2 i 299.2.0), więc rzeczywiste pokrycie jest nieco wyższe.

| Silnik | Zastępuje | Serwerów | Graczy |
| --- | --- | --- | --- |
| 300.0.4 | od 300.0.0 do 300.0.3 | - | - |
| 299.3.5 | od 299.3.0 do 299.3.4 | 2 | 71 |
| 299.2.7 | od 299.2.0 do 299.2.6 | 13 | 513 |
| 299.1.7 | od 299.1.0 do 299.1.6 | 5 | 53 |
| 298.0.8 | od 298.0.0 do 298.0.7 | 1 | 219 |
| 297.0.9 | od 297.0.0 do 297.0.8 | 49 | 476 |
| 293.0.12 | od 293.0.0 do 293.0.11 | 9 | 59 |
| 291.0.13 | od 291.0.0 do 291.0.12 | 4 | 36 |
| 289.0.16 | od 289.0.0 do 289.0.15 | 14 | 66 |
| 284.0.15 | od 284.0.0 do 284.0.14 | 2 | 55 |

Razem te wersje obejmują 99 ze 180 odpowiadających serwerów huba i 1 548 z 2 010 graczy (77%) w tej migawce. To zliczenie żądanych wersji silnika, a nie twierdzenie, że na tych serwerach da się grać. Największe jeszcze nieprzeniesione wersje to 270.1.12 i 270.1.11 (16 serwerów, 211 graczy) oraz 278.0.8 (2 serwery, 69 graczy); ich łatki wymagają ręcznego rozwiązania konfliktów. [Szczegóły](docs/compatibility.md) (po angielsku).

**Serwery na wycofanych buildach są obsługiwane przez oficjalne przekierowanie.** 24 grudnia 2026 Space Wizards oznaczyli poprzednie wydanie poprawkowe każdej linii jako `insecure` (poprawka bezpieczeństwa) i przekierowali je na poprawione wydanie, więc serwer zgłaszający wycofaną wersję (na przykład 299.2.2, 299.3.0 lub 297.0.4) dostaje poprawiony silnik (299.2.7, 299.3.5 lub 297.0.9), tak jak w oficjalnym launcherze. Wycofane pliki binarne nie są już oferowane, a launcher nadal sprawdza cel względem oficjalnego manifestu ([unieważnienie](docs/updates.md#revocation), po angielsku). Zakłada się, że serwer jest zgodny z naprawionym buildem; tak samo działa oficjalny launcher. To, czy dany serwer działa, zależy od jego wersji silnika i zawartości; zob. [zgodność](docs/compatibility.md) (po angielsku).

## Model zaufania

Różni się to od oficjalnego launchera; przeczytaj to, zanim zalogujesz się głównym kontem.

- **Silnik jest podpisany przez ten fork, a nie przez Space Wizards.** Oficjalne buildy silnika są przeznaczone na platformy desktopowe, więc ten port używa własnych androidowych buildów RobustToolbox. Loader weryfikuje każdy pakiet silnika kluczem publicznym Ed25519 przypiętym w APK ([updates/android-engine-public.pub](updates/android-engine-public.pub), SHA-256 surowych 32 bajtów klucza `c05185a369510ff5df015fbecd4fa8c6bb7e1b556424405beaf8194390392f96`), a nie oficjalnym kluczem SS14. Kto ma pasujący klucz prywatny i może publikować katalog, może dostarczyć kod silnika do każdej instalacji bez aktualizacji APK i bez pytania. Sam silnik jest kodem zaufanym i nie działa w piaskownicy; weryfikator i piaskownica dla *zawartości serwera* (`AssemblyTypeChecker`) pozostają włączone.
- **Gdzie są klucze.** Magazyn kluczy APK i klucz podpisu silników są generowane lokalnie i przechowywane wyłącznie w postaci zaszyfrowanej poza tym repozytorium i poza GitHubem (brak sekretów repozytorium). CI buduje artefakty deweloperskie podpisane kluczami jednorazowymi; opiekun je weryfikuje i podpisuje lokalnie. W repozytorium są tylko klucz publiczny i odcisk certyfikatu.
- **Oficjalne unieważnienia są respektowane, a sprawdzenie kończy się odmową w razie błędu.** Przed uruchomieniem silnika launcher pobiera oficjalny manifest silników i odmawia uruchomienia wersji, którą Space Wizards oznaczają jako `insecure`, bezpośrednio lub przez przekierowania manifestu, nawet jeśli katalog forka wciąż ją zawiera. Ostatnia dobra kopia jest zapisywana (z czasem pobrania) w prywatnej pamięci aplikacji. Jeśli pobranie z jakiegokolwiek powodu się nie powiedzie, używana jest zapisana kopia, o ile ma najwyżej 7 dni; w przeciwnym razie silnik się nie uruchamia, a launcher informuje, że nie mógł zweryfikować silnika względem oficjalnej listy unieważnień, i prosi o połączenie z internetem i ponowną próbę. Generator katalogu również odmawia publikacji unieważnionej wersji. [Szczegóły](docs/updates.md#revocation) (po angielsku).
- **Build Release.** APK jest zbudowane w trybie Release, nie jest debugowalne i jest podpisane magazynem kluczy tego forka (v2/v3). Klucz jest nowy: buildy CibargStar podpisane kluczem debugowym nie są przez ten fork uznawane za zaufane.
- **Źródło aktualizacji.** Aplikacja czyta katalogi z `raw.githubusercontent.com/jknpj/SS14-Android/updates/` i pobiera silniki oraz APK z Releases tego repozytorium, wyłącznie przez HTTPS. Pliki podpisane jakimkolwiek innym kluczem nie przechodzą weryfikacji podpisu i połączenie zostaje przerwane; wcześniej zainstalowany silnik zostaje zachowany.

## Funkcje

- Oryginalny launcher: oficjalny hub, konta, ulubione i bezpośrednie połączenie.
- Klient gry w osobnym procesie; kontrola podpisu silnika i piaskownica zawartości zostały zachowane (z opisanym wyżej korzeniem zaufania).
- Automatyczne pobieranie i aktualizacja potrzebnego buildu silnika przed połączeniem.
- Aktualizacje launchera są pobierane w tle i instalowane przez potwierdzenie Androida; [jak to działa](docs/updates.md) (po angielsku).
- Drążek, gesty powiększania szczypnięciem i obracania kamery, tryb pełnoekranowy.
- Opcjonalna [adaptacja czatu, menu, lobby, edytora postaci, Late Join i poradnika](docs/mobile-ui.md) (po angielsku).
- Ustawienie skali, ukrywanie drążka i panel FPS/CPU/pamięci pod przyciskiem **UI**.
- Drążek, który można przesuwać (przytrzymaj na nim palec ok. 0,6 s, aż zmieni kolor na złoty, potem przeciągnij), i przeciągany przycisk **UI** z przyciskiem resetu w ustawieniach ekranu — na serwerach z silnikiem 299.2.2 (uruchamiany na 299.2.7), 299.2.7, 300.0.1 (uruchamiany na 300.0.4) lub 300.0.4. Zob. [Instalacja i sterowanie](docs/pl/install.md).
- Gry OpenDream (BYOND): tryb jednego okna z przesuwanymi, minimalizowanymi panelami, host WebView dla stron HTML/tgui, klawiatura tylko po dotknięciu pola tekstowego i drążek naciskający strzałki. [Gry na OpenDream](docs/pl/opendream.md).
- Okno "Share logs" (po angielsku), które przed zbudowaniem archiwum pokazuje, co do niego trafi: [co zawiera archiwum](docs/pl/share-logs.md).

## Dokumentacja

| Zadanie | Dokument |
| --- | --- |
| Zainstalować, sprawdzić na telefonie, zebrać logi | [Instalacja](docs/pl/install.md) |
| Grać w gry OpenDream (BYOND) | [Gry na OpenDream](docs/pl/opendream.md) |
| Dowiedzieć się, co zawiera archiwum logów | [Udostępnianie logów](docs/pl/share-logs.md) |
| Zbudować ze źródeł | [Budowanie](docs/building.md) (po angielsku) |
| Zrozumieć, jak zbudowany jest port | [Architektura](docs/architecture.md) (po angielsku) |
| Uruchomić testy | [Testowanie](docs/testing.md) (po angielsku) |
| Wydać podpisane wydanie | [Wydawanie](docs/releasing.md) (po angielsku) |
| Wnieść zmiany | [CONTRIBUTING](CONTRIBUTING.md) (po angielsku) |
| Zobaczyć kolejne zadania | [ROADMAP](ROADMAP.md) (po angielsku) |
| Czytać w innym języku | Pierwszy wiersz każdej strony wymienia tłumaczenia: `README.<lang>.md` i `docs/<lang>/` dla pt-BR, ru, uk, pl, de, es, zh-CN i fr |

Tekst angielski jest wersją źródłową. Pliki polskie (`README.pl.md`, `docs/pl/`) trzeba aktualizować w tej samej zmianie co ich angielskie oryginały.

## Licencje

Kod integracji jest na licencji [MIT](LICENSE). Upstream, zasoby i biblioteki natywne zachowują własne licencje. [Źródła adaptacji i autorzy](patches/README.md). Ikona SS14: AftrLite, CC-BY-SA-4.0; [atrybucja](src/SS14.Android/Assets/ss14-icon-attribution.txt).
