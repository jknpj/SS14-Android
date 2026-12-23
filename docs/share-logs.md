English | [Português (Brasil)](pt-BR/share-logs.md) | [Русский](ru/share-logs.md) | [Українська](uk/share-logs.md) | [Polski](pl/share-logs.md) | [Deutsch](de/share-logs.md) | [Español](es/share-logs.md) | [简体中文](zh-CN/share-logs.md) | [Français](fr/share-logs.md)

# Share logs: what is in the zip

In the launcher, open **Options** and tap **"Open log directory"**. On Android this opens a **"Share logs"** dialog. Nothing is built until you press **Share**; then the app builds one zip and opens Android's share sheet so you choose where it goes. The app itself uploads nothing.

**Issues on GitHub are public.** Read this page before attaching a log to one.

## Always in the zip

These two groups are always included, and they name the server address and your SS14 account name (no password). The dialog's "What is always included?" button says the same.

| In the zip | What it is |
| --- | --- |
| `launcher/` | The launcher's log files. |
| `client/client.log`, `client/crash.log` | The game process's log and crash log, if they exist. |

## Extras you choose

The dialog lists these with a checkbox each. **All three start ticked**; untick any you do not want to share. The dialog is in English or Brazilian Portuguese, following the phone's language.

| Checkbox | File | What it holds |
| --- | --- | --- |
| Crash traces and exit reasons (a trace can hold snippets of memory) | `client/exit-info.txt`, `client/exit-trace-N.bin` | Why Android says the app's processes last exited (up to 8 entries, with memory figures), and the crash or ANR trace of each, up to about 400 KB per trace. A trace is a binary dump and **can contain snippets of memory**. Only on Android 11 or later. |
| This app's phone log (logcat) | `client/logcat.txt` | The last 6000 lines of this app's own Android log. Android does not show an app other apps' entries. |
| Web page log (page addresses, titles, console output) | `client/wvhost.log` | For OpenDream games: the addresses and titles of the pages the game opened, and what those pages wrote to their JavaScript console. Up to about 1 MiB. |

## Before you post one

- Assume the zip names the servers you played on and your account.
- If you are not fine with that being public, do not attach it. Say in the issue that you can send it privately.
- Untick the crash traces if you do not want any memory snippets to leave your phone.
- You can open the zip on your computer and check its contents first.

[Installation and controls](install.md) · [Playing OpenDream games](opendream.md)
