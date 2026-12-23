[English](../share-logs.md) | [Português (Brasil)](../pt-BR/share-logs.md) | [Русский](../ru/share-logs.md) | [Українська](../uk/share-logs.md) | Polski | [Deutsch](../de/share-logs.md) | [Español](../es/share-logs.md) | [简体中文](../zh-CN/share-logs.md) | [Français](../fr/share-logs.md)

# Udostępnianie logów: co zawiera archiwum

W launcherze otwórz **„Opcje”** i dotknij **„Otwórz folder dzienników”**. Na Androidzie otwiera to okno **"Share logs"** („Udostępnij logi”, napis po angielsku). Dopóki nie naciśniesz **Share**, nic nie jest budowane; potem aplikacja buduje jedno archiwum i otwiera menu udostępniania Androida, w którym wybierasz, dokąd je wysłać. Sama aplikacja niczego nie wysyła.

**Issues na GitHubie są publiczne.** Przeczytaj tę stronę, zanim dołączysz log do któregoś z nich.

## Zawsze w archiwum

Te dwie grupy są zawsze dołączone i podają adres serwera oraz nazwę Twojego konta SS14 (bez hasła). Przycisk "What is always included?" („Co jest zawsze dołączane?”) w oknie mówi to samo.

| W archiwum | Co to jest |
| --- | --- |
| `launcher/` | Pliki logów launchera. |
| `client/client.log`, `client/crash.log` | Log i log awarii procesu gry, jeśli istnieją. |

## Dodatki do wyboru

Okno wymienia je z osobnym polem wyboru przy każdym. **Wszystkie trzy są domyślnie zaznaczone**; odznacz te, którymi nie chcesz się dzielić. Okno pojawia się po angielsku (lub po brazylijskim portugalsku, jeśli telefon jest tak ustawiony); poniżej w nawiasach jest tłumaczenie.

| Pole wyboru | Plik | Co zawiera |
| --- | --- | --- |
| Crash traces and exit reasons (a trace can hold snippets of memory) (ślady awarii i przyczyny zakończenia; ślad może zawierać fragmenty pamięci) | `client/exit-info.txt`, `client/exit-trace-N.bin` | Dlaczego według Androida procesy aplikacji ostatnio się zakończyły (do 8 wpisów, z danymi o pamięci) oraz ślad awarii lub ANR każdego z nich, do ok. 400 KB na ślad. Ślad to zrzut binarny i **może zawierać fragmenty pamięci**. Tylko na Androidzie 11 lub nowszym. |
| This app's phone log (logcat) (log telefonu dla tej aplikacji, logcat) | `client/logcat.txt` | Ostatnie 6000 wierszy własnego dziennika Androida tej aplikacji. Android nie pokazuje aplikacji wpisów innych aplikacji. |
| Web page log (page addresses, titles, console output) (log stron internetowych: adresy, tytuły, wyjście konsoli) | `client/wvhost.log` | Dla gier OpenDream: adresy i tytuły stron otwartych przez grę oraz to, co te strony zapisały w konsoli JavaScript. Do ok. 1 MiB. |

## Zanim to opublikujesz

- Załóż, że archiwum zdradza serwery, na których toczyła się Twoja gra, i Twoje konto.
- Jeśli nie odpowiada Ci, że to będzie publiczne, nie dołączaj go. Napisz w issue, że możesz przesłać je prywatnie.
- Odznacz ślady awarii, jeśli nie chcesz, by jakiekolwiek fragmenty pamięci opuściły Twój telefon.
- Możesz najpierw otworzyć archiwum na komputerze i sprawdzić jego zawartość.

[Instalacja i sterowanie](install.md) · [Gry na OpenDream](opendream.md)
