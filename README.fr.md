[English](README.md) | [Português (Brasil)](README.pt-BR.md) | [Русский](README.ru.md) | [Українська](README.uk.md) | [Polski](README.pl.md) | [Deutsch](README.de.md) | [Español](README.es.md) | [简体中文](README.zh-CN.md) | Français

> Fork maintenu de [CibargStar/SS14-Android](https://github.com/CibargStar/SS14-Android) (MIT).

# Space Station 14 – Android

<img src="src/SS14.Android/Resources/drawable-nodpi/ss14_logo.png" width="80" alt="Space Station 14">

[![Android build](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml)
[![Engine builds](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml)

Un portage Android **non officiel** de Space Station 14 reposant sur le **SS14.Launcher et le RobustToolbox d'origine**. Les modifications propres à la plateforme sont conservées dans des [patches](patches/README.md) appliqués à des sources upstream épinglées.

**Mainteneur :** [jknpj](https://github.com/jknpj). **Auteur original :** [CibargStar](https://github.com/CibargStar), qui a écrit le portage jusqu'à la 0.12.0-dev ; l'adaptation mobile initiale est de SolomonNumb1 et Ixee24 (voir [patches/README.md](patches/README.md) et les [licences](#licences)). Ce fork met à jour les moteurs pris en charge, remplace les clés de signature par les siennes et compile l'APK en mode Release. Il n'a aucun lien avec Space Wizards.

**Alpha expérimentale.** L'objectif est de se connecter à n'importe quel serveur. 10 versions de moteur sont actuellement prises en charge ; la prise en charge de tous les forks et une partie complète n'ont pas été vérifiées. Les retours des testeurs sont les bienvenus (voir [Essayer, testeurs recherchés](#essayer-testeurs-recherchés)). [Compatibilité](docs/compatibility.md) · [Résultats de validation](docs/current-validation.md).

**Nouveau dans la 0.14.0 : les jeux OpenDream.** Vous pouvez désormais jouer à des jeux BYOND qui tournent sur des serveurs [OpenDream](https://github.com/OpenDreamProject/OpenDream) (comme vgstation13). Il faut un téléphone ARM64, l'application 0.14.0 ou plus récente et le moteur 300.0.1 (l'application l'exécute sur la 300.0.4 corrigée) ; cela fonctionne mieux sur les serveurs qui embarquent certaines modifications du client OpenDream qui ne sont pas encore dans upstream. [Jouer aux jeux OpenDream](docs/fr/opendream.md). Sur tout serveur qui utilise le moteur 299.2.2 (exécuté sur la 299.2.7), 299.2.7, 300.0.1 (exécuté sur la 300.0.4) ou 300.0.4 (serveurs SS14 compris), le joystick et le bouton **UI** peuvent aussi être déplacés ; les autres moteurs n'ont pas encore cette fonction. Le partage des journaux est plus clair ([contenu du zip](docs/fr/share-logs.md)). Voir la [ROADMAP](ROADMAP.md) pour la suite.

## Essayer, testeurs recherchés

Ceci est une **préversion** et elle a besoin de testeurs.

1. Téléchargez l'APK depuis la [version 0.14.0](https://github.com/jknpj/SS14-Android/releases/tag/android-host-0.14.0) : `SS14-Android-0.14.0-arm64-coreclr.apk` pour presque tous les téléphones, ou `SS14-Android-0.14.0-x64-coreclr.apk` pour les émulateurs (les jeux OpenDream exigent l'ARM64). Si Android signale un conflit de signature avec un paquet plus ancien, désinstallez d'abord ce paquet. Autorisez l'installation depuis votre navigateur ou votre gestionnaire de fichiers lorsqu'Android le demande. [Détails de l'installation](docs/fr/install.md).
2. Ouvrez l'application, connectez-vous et choisissez un serveur dans le hub comme d'habitude.

À quoi s'attendre : la première connexion télécharge le moteur de ce serveur puis son contenu, ce qui peut prendre du temps (les serveurs basés sur le contenu de Goob sont volumineux). Les connexions suivantes réutilisent ces téléchargements.

Problème connu : sur certains GPU Mali, certains shaders personnalisés peuvent s'afficher de façon simplifiée. Un shader qui ne compile pas n'arrête plus le jeu : le moteur le réessaie une fois, sinon il le dessine comme un simple sprite. Ce correctif est présent dans les 10 moteurs.

Pour raconter comment cela s'est passé, ouvrez un [rapport d'appareil](https://github.com/jknpj/SS14-Android/issues/new?template=device-report.yml) (le portugais est bienvenu). Pour joindre un journal, ouvrez Options dans l'application et utilisez « Ouvrir l'historique d'activité (log directory) » : cela ouvre une boîte de dialogue « Share logs » (Partager les journaux) qui liste les extras facultatifs, construit un zip et ouvre la feuille de partage ([contenu du zip](docs/fr/share-logs.md)). **Le zip contient toujours le nom de votre compte SS14 et les adresses des serveurs (pas de mot de passe), et les issues sont publiques** ; ne le joignez que si cela vous convient. Couverture des moteurs et limites : [Compatibilité](docs/compatibility.md).

Les autres langues sont listées sur la première ligne de cette page.

## Téléchargement

Les builds de l'APK sont publiés sur la [page des Releases](https://github.com/jknpj/SS14-Android/releases) sous le nom `android-host-*` (la première version de ce fork était la 0.13.0 ; la version actuelle est la 0.14.0) · [Installation et commandes](docs/fr/install.md) · [Modifications](CHANGELOG.md)

Pour les appareils ARM64, choisissez `arm64-coreclr.apk` ; pour x86-64, choisissez `x64-coreclr.apk`. L'APK contient le launcher, le chargeur et le runtime ; il n'y a aucun moteur à l'intérieur. Le moteur et le contenu du serveur sont téléchargés par l'application. Aucun fichier de jeu séparé ni serveur local n'est nécessaire.

Vérifiez la signature avant d'installer : `apksigner verify --print-certs` doit afficher l'empreinte SHA-256 du certificat `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e` (également dans [updates/apk-certificate-sha256.txt](updates/apk-certificate-sha256.txt)).

## Versions de moteur prises en charge

Les serveurs et les joueurs proviennent d'un instantané du hub (23 décembre 2026, 00:13 UTC), après résolution des redirections officielles ; le nombre de joueurs varie en permanence. Les versions listées sont les correctifs du 1er janvier 2027. Les chiffres sont ceux de cet instantané pour les versions publiées auparavant (désormais servies par ces versions corrigées) ; le catalogue redirige aussi vers elles d'autres versions de chaque lignée (par exemple la 284.0.0 à la 284.0.9, la 289.0.11, la 291.0.8, la 293.0.7, la 298.0.0 à la 298.0.2, la 299.1.2 et la 299.2.0), donc la couverture réelle est un peu plus élevée.

| Moteur | Remplace | Serveurs | Joueurs |
| --- | --- | --- | --- |
| 300.0.4 | de la 300.0.0 à la 300.0.3 | - | - |
| 299.3.5 | de la 299.3.0 à la 299.3.4 | 2 | 71 |
| 299.2.7 | de la 299.2.0 à la 299.2.6 | 13 | 513 |
| 299.1.7 | de la 299.1.0 à la 299.1.6 | 5 | 53 |
| 298.0.8 | de la 298.0.0 à la 298.0.7 | 1 | 219 |
| 297.0.9 | de la 297.0.0 à la 297.0.8 | 49 | 476 |
| 293.0.12 | de la 293.0.0 à la 293.0.11 | 9 | 59 |
| 291.0.13 | de la 291.0.0 à la 291.0.12 | 4 | 36 |
| 289.0.16 | de la 289.0.0 à la 289.0.15 | 14 | 66 |
| 284.0.15 | de la 284.0.0 à la 284.0.14 | 2 | 55 |

Ensemble, elles couvrent 99 des 180 serveurs du hub qui répondaient et 1 548 des 2 010 joueurs (77 %) dans cet instantané. Il s'agit d'un décompte des versions de moteur demandées, pas d'une affirmation que ces serveurs sont jouables. Les plus grosses versions pas encore portées sont la 270.1.12 et la 270.1.11 (16 serveurs, 211 joueurs) et la 278.0.8 (2 serveurs, 69 joueurs) ; leurs patches nécessitent une résolution manuelle des conflits. [Détails](docs/compatibility.md).

**Les serveurs sur des builds révoquées sont servis par la redirection officielle.** Le 24 décembre 2026, Space Wizards a marqué la version corrective précédente de chaque lignée comme `insecure` (un correctif de sécurité) et l'a redirigée vers la version corrective, de sorte qu'un serveur qui annonce une version révoquée (par exemple la 299.2.2, la 299.3.0 ou la 297.0.4) reçoit le moteur corrigé (la 299.2.7, la 299.3.5 ou la 297.0.9), comme dans le launcher officiel. Les binaires révoqués ne sont plus proposés, et le launcher vérifie toujours la cible auprès du manifeste officiel ([révocation](docs/updates.md#revocation)). Cela suppose que le serveur soit compatible avec la build corrigée, ce qui est le comportement officiel. Le bon fonctionnement d'un serveur donné dépend de sa version de moteur et de son contenu ; voir la [compatibilité](docs/compatibility.md).

## Modèle de confiance

Ceci diffère du launcher officiel ; lisez-le avant de vous connecter avec un compte principal.

- **Le moteur est signé par ce fork, pas par Space Wizards.** Les builds officielles du moteur ciblent les plateformes de bureau ; ce portage utilise donc ses propres builds Android de RobustToolbox. Le chargeur vérifie chaque paquet de moteur avec une clé publique Ed25519 épinglée dans l'APK ([updates/android-engine-public.pub](updates/android-engine-public.pub), SHA-256 de la clé brute de 32 octets `c05185a369510ff5df015fbecd4fa8c6bb7e1b556424405beaf8194390392f96`), et non avec la clé officielle de SS14. Quiconque détient la clé privée correspondante et peut publier le catalogue peut livrer du code de moteur à toutes les installations sans mise à jour de l'APK ni invite. Le moteur lui-même est du code de confiance et n'est pas isolé ; le vérificateur et le bac à sable pour le *contenu des serveurs* (`AssemblyTypeChecker`) restent activés.
- **Où sont les clés.** Le keystore de l'APK et la clé de signature du moteur sont générés localement et conservés uniquement sous forme chiffrée, en dehors de ce dépôt et de GitHub (aucun secret de dépôt). La CI compile des artefacts de développement signés avec des clés jetables ; le mainteneur les vérifie et les signe localement. Seules la clé publique et l'empreinte du certificat sont versionnées.
- **Les révocations officielles sont respectées, et, si la vérification échoue, le moteur est bloqué (fail closed).** Avant de démarrer un moteur, le launcher récupère le manifeste officiel des moteurs et refuse une version que Space Wizards marque `insecure`, directement ou via les redirections du manifeste, même si le catalogue du fork la liste encore. La dernière bonne copie est enregistrée (avec son heure de récupération) dans le stockage privé de l'application. Si la récupération échoue pour une raison quelconque, la copie enregistrée est utilisée si elle a au plus 7 jours ; sinon le moteur n'est pas démarré et le launcher indique qu'il n'a pas pu vérifier le moteur par rapport à la liste officielle de révocation et vous invite à vous connecter à internet et à réessayer. Le générateur de catalogue refuse aussi de publier une version révoquée. [Détails](docs/updates.md#revocation).
- **Build Release.** L'APK est compilé en mode Release, n'est pas débogable et est signé avec le keystore de ce fork (v2/v3). La clé est nouvelle : les builds de CibargStar signées avec la clé de débogage ne sont pas considérées comme fiables par ce fork.
- **Source des mises à jour.** L'application lit ses catalogues depuis `raw.githubusercontent.com/jknpj/SS14-Android/updates/` et télécharge les moteurs et les APK depuis les Releases de ce dépôt, uniquement en HTTPS. Les fichiers signés par une autre clé échouent à la vérification de signature et la connexion s'arrête ; le moteur précédemment installé est conservé.

## Fonctionnalités

- Launcher d'origine : hub officiel, comptes, favoris et connexion directe.
- Client de jeu dans un processus séparé ; les vérifications de signature du moteur et le bac à sable de contenu sont conservés (avec la racine de confiance décrite ci-dessus).
- Téléchargement et mise à jour automatiques de la build de moteur requise avant la connexion.
- Les mises à jour du launcher sont téléchargées en arrière-plan et installées via la confirmation d'Android ; [comment cela fonctionne](docs/updates.md).
- Joystick, zoom par pincement et gestes de rotation de la caméra, mode plein écran.
- [Adaptation facultative du chat, des menus, du lobby, de l'éditeur de personnage, de Late Join et du guide](docs/mobile-ui.md).
- Réglage de l'échelle, masquage du joystick et panneau FPS/CPU/mémoire via le bouton **UI**.
- Un joystick déplaçable (posez un doigt dessus environ 0,6 s jusqu'à ce qu'il devienne doré, puis faites-le glisser) et un bouton **UI** déplaçable, avec un bouton de réinitialisation dans les réglages d'affichage, sur les serveurs qui utilisent le moteur 299.2.2 (exécuté sur la 299.2.7), 299.2.7, 300.0.1 (exécuté sur la 300.0.4) ou 300.0.4. Voir [Installation et commandes](docs/fr/install.md).
- Jeux OpenDream (BYOND) : mode fenêtre unique avec des panneaux déplaçables et réductibles, un hôte WebView pour les pages HTML/tgui, le clavier uniquement quand vous touchez un champ de texte, et un joystick qui appuie sur les touches fléchées. [Jouer aux jeux OpenDream](docs/fr/opendream.md).
- Une boîte de dialogue « Share logs » (Partager les journaux) qui liste ce qui est inclus avant la construction du zip : [contenu du zip](docs/fr/share-logs.md).

## Documentation

| Tâche | Document |
| --- | --- |
| Installer, vérifier sur un téléphone, collecter les journaux | [Installation](docs/fr/install.md) |
| Jouer aux jeux OpenDream (BYOND) | [Jouer aux jeux OpenDream](docs/fr/opendream.md) |
| Savoir ce que contient le zip des journaux | [Partager les journaux](docs/fr/share-logs.md) |
| Compiler depuis les sources | [Building](docs/building.md) (en anglais) |
| Comprendre comment le portage est assemblé | [Architecture](docs/architecture.md) (en anglais) |
| Lancer les vérifications | [Testing](docs/testing.md) (en anglais) |
| Publier une version signée | [Releasing](docs/releasing.md) (en anglais) |
| Contribuer | [CONTRIBUTING](CONTRIBUTING.md) (en anglais) |
| Voir les prochaines tâches | [ROADMAP](ROADMAP.md) (en anglais) |
| Lire dans une autre langue | La première ligne de chaque page liste les traductions : `README.<lang>.md` et `docs/<lang>/` pour pt-BR, ru, uk, pl, de, es, zh-CN et fr |

L'anglais est la source de référence. Les fichiers en français (`README.fr.md`, `docs/fr/`) doivent être mis à jour dans la même modification que leurs originaux anglais.

## Licences

Le code d'intégration est sous licence [MIT](LICENSE). L'upstream, les ressources et les bibliothèques natives conservent leurs propres licences. [Sources des adaptations et auteurs](patches/README.md). Icône de SS14 : AftrLite, CC-BY-SA-4.0 ; [attribution](src/SS14.Android/Assets/ss14-icon-attribution.txt).
