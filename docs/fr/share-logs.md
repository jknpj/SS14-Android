[English](../share-logs.md) | [Português (Brasil)](../pt-BR/share-logs.md) | [Русский](../ru/share-logs.md) | [Українська](../uk/share-logs.md) | [Polski](../pl/share-logs.md) | [Deutsch](../de/share-logs.md) | [Español](../es/share-logs.md) | [简体中文](../zh-CN/share-logs.md) | Français

# Partager les journaux : contenu du zip

Dans le launcher, ouvrez **Options** et appuyez sur **« Ouvrir l'historique d'activité (log directory) »**. Sur Android, cela ouvre une boîte de dialogue **« Share logs »** (Partager les journaux). Rien n'est construit tant que vous n'avez pas appuyé sur **Share** (Partager) ; l'application construit alors un zip et ouvre la feuille de partage d'Android pour que vous choisissiez sa destination. L'application elle-même ne téléverse rien.

**Les issues sur GitHub sont publiques.** Lisez cette page avant d'y joindre un journal.

## Toujours dans le zip

Ces deux groupes sont toujours inclus, et ils contiennent l'adresse du serveur et le nom de votre compte SS14 (pas de mot de passe). Le bouton « What is always included? » (Qu'est-ce qui est toujours inclus ?) de la boîte de dialogue dit la même chose.

| Dans le zip | Ce que c'est |
| --- | --- |
| `launcher/` | Les fichiers journaux du launcher. |
| `client/client.log`, `client/crash.log` | Le journal et le journal de plantage du processus du jeu, s'ils existent. |

## Extras que vous choisissez

La boîte de dialogue les liste avec une case à cocher chacun. **Les trois sont cochés au départ** ; décochez ceux que vous ne voulez pas partager. La boîte de dialogue est en anglais ou en portugais brésilien, selon la langue du téléphone.

| Case à cocher | Fichier | Ce qu'il contient |
| --- | --- | --- |
| Crash traces and exit reasons (a trace can hold snippets of memory) (Traces de plantage et raisons de sortie ; une trace peut contenir des fragments de mémoire) | `client/exit-info.txt`, `client/exit-trace-N.bin` | Pourquoi Android indique que les processus de l'application se sont terminés pour la dernière fois (jusqu'à 8 entrées, avec des chiffres de mémoire), et la trace du plantage ou de l'ANR de chacun, jusqu'à environ 400 Ko par trace. Une trace est un vidage binaire et **peut contenir des fragments de mémoire**. Uniquement sur Android 11 ou plus récent. |
| This app's phone log (logcat) (Le journal du téléphone de cette application) | `client/logcat.txt` | Les 6000 dernières lignes du journal Android de cette application elle-même. Android ne montre pas à une application les entrées des autres applications. |
| Web page log (page addresses, titles, console output) (Journal des pages web : adresses, titres et sortie de la console) | `client/wvhost.log` | Pour les jeux OpenDream : les adresses et les titres des pages ouvertes par le jeu, et ce que ces pages ont écrit dans leur console JavaScript. Jusqu'à environ 1 Mio. |

## Avant d'en publier un

- Partez du principe que le zip nomme les serveurs sur lesquels vous avez joué et votre compte.
- Si vous n'êtes pas d'accord pour que cela soit public, ne le joignez pas. Indiquez dans l'issue que vous pouvez l'envoyer en privé.
- Décochez les traces de plantage si vous ne voulez pas que des fragments de mémoire quittent votre téléphone.
- Vous pouvez ouvrir le zip sur votre ordinateur et vérifier d'abord son contenu.

[Installation et commandes](install.md) · [Jouer aux jeux OpenDream](opendream.md)
