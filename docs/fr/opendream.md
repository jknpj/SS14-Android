[English](../opendream.md) | [Português (Brasil)](../pt-BR/opendream.md) | [Русский](../ru/opendream.md) | [Українська](../uk/opendream.md) | [Polski](../pl/opendream.md) | [Deutsch](../de/opendream.md) | [Español](../es/opendream.md) | [简体中文](../zh-CN/opendream.md) | Français

# Jouer aux jeux OpenDream

Depuis la 0.14.0, l'application peut rejoindre des jeux BYOND qui tournent sur des serveurs [OpenDream](https://github.com/OpenDreamProject/OpenDream), par exemple vgstation13. Ceci n'est pas officiel et n'est affilié ni à OpenDream, ni à BYOND, ni à Space Wizards. OpenDream est encore en développement, donc certains jeux ou fonctions peuvent ne pas marcher.

## Ce qu'il vous faut

- **L'application 0.14.0 ou plus récente.** Les anciennes versions s'arrêtent avec « Ce jeu nécessite des fonctionnalités supplémentaires qui ne sont pas prises en charge par votre platforme actuelle » (« platforme » est la graphie du launcher).
- **Un téléphone ARM64.** Le module de pages web est compilé uniquement pour l'ARM64 ; les builds x86-64 (émulateurs) ne peuvent donc pas rejoindre des jeux OpenDream.
- **Un serveur sur le moteur 300.0.1 (la version épinglée par OpenDream).** Depuis le 1er janvier, l'application l'exécute sur la 300.0.4 corrigée, qui a le même mode fenêtre unique et un module de vue web recompilé. L'application le télécharge automatiquement. [Moteurs pris en charge](../compatibility.md) (en anglais).
- Un accès à internet. La première connexion télécharge le moteur 300.0.4, puis le module de vue web, puis le contenu du jeu. Cela peut prendre du temps.

## Comment jouer

1. Ouvrez l'application, connectez-vous comme d'habitude et choisissez le serveur (depuis le hub ou par adresse).
2. Attendez la fin des téléchargements. Il n'y a rien à activer : l'application détecte que le jeu est un jeu OpenDream et active le mode décrit ci-dessous.
3. Jouez avec le joystick, les appuis et le clavier. Les fenêtres de l'interface du jeu s'ouvrent sous forme de panneaux (voir ci-dessous).

## Ce qui change dans un jeu OpenDream

- **Une seule fenêtre.** Android affiche une seule fenêtre ; les fenêtres contextuelles du jeu (les fenêtres `browse()`, les panneaux propres au jeu, les fenêtres tgui) s'ouvrent donc comme des panneaux par-dessus le jeu. Un panneau peut être déplacé par sa barre de titre, redimensionné par ses bords, fermé ou **réduit** : un panneau réduit va dans une barre d'onglets en bas de l'écran, et toucher son onglet le fait revenir. Un panneau n'est jamais plus grand que 90 % de l'écran, même si le jeu en demande davantage. Un panneau garde toujours sa barre, même si le jeu a demandé une fenêtre sans barre de titre, car sur un téléphone la barre est le seul moyen de le déplacer, de le réduire ou de le fermer.
- **Pages web.** Les pages HTML et tgui sont dessinées par le WebView d'Android, via un petit module que l'application télécharge et vérifie (voir [comment cela fonctionne](../webview-module.md), en anglais). Un doigt fait défiler, un appui clique. Au plus 8 pages sont ouvertes à la fois ; si Android reprend le moteur de rendu d'une page, la page est reconstruite (jusqu'à 3 fois).
- **Clavier.** Le clavier virtuel ne s'ouvre que lorsque vous touchez un champ de texte (la barre de chat, un champ de formulaire sur une page). Lorsque le jeu déplace lui-même le focus du clavier, par exemple après un clic sur la carte, le clavier reste fermé.
- **Joystick.** Le joystick appuie sur les **touches fléchées**, qui servent à se déplacer dans les jeux BYOND (W/A/S/D ne fonctionnent que dans leur « mode raccourcis clavier »). Son emplacement par défaut est le coin inférieur gauche de la carte. Deux flèches sont maintenues pour une diagonale.
- **Vue 2.5D.** Sur les serveurs qui ont une vue 2.5D, le rendu est limité sur les téléphones pour que cela reste jouable ; voir le tableau ci-dessous.

## Modifications côté serveur

Beaucoup de choses dépendent du code **client** d'OpenDream que le serveur envoie aux joueurs ; seul l'opérateur du serveur peut donc l'ajouter. Les modifications du client OpenDream mentionnées ici ne sont pas encore dans l'OpenDream upstream. L'application se connecte et joue quand même sur un serveur qui ne les a pas, avec ces différences :

| Fonction | Sans les modifications du client | Avec elles |
| --- | --- | --- |
| Déplacer une fenêtre avec `winset pos` | Les fenêtres contextuelles s'ouvrent centrées et en cascade. Vous pouvez toujours déplacer un panneau par sa barre. | La position est appliquée (une commande du moteur Android), de sorte que le jeu peut placer les fenêtres. |
| Faire glisser les fenêtres tgui par leur propre en-tête | Ne marche pas : `winget` continue de renvoyer la position du skin, donc tgui ne s'en écarte jamais. Utilisez la barre du panneau. | Fonctionne : `winget` renvoie la position enregistrée. |
| Option `titlebar` de `browse()` | Ignorée. Une fenêtre tgui avec sa propre barre de titre reçoit aussi la barre du panneau avec un intitulé. | La fenêtre est créée sans barre de titre ; le panneau garde sa barre fine, sans intitulé. |
| Option `can_resize` de `browse()` | Ignorée. Chaque panneau peut être redimensionné. | Également ignorée : le moteur ne peut pas empêcher le redimensionnement d'une fenêtre, donc chaque panneau peut être redimensionné. |
| `cef_to_byond` (la façon dont tgui envoie les appels) | tgui fonctionne toujours via des liens `byond://`, mais les appels qui arrivent en succession rapide peuvent se remplacer, et les très longs (2048 caractères ou plus) peuvent être tronqués, de sorte que certaines actions de l'interface peuvent être perdues. | Les appels sont envoyés l'un après l'autre, dans l'ordre, et aucun n'est perdu. |
| Boîtes de dialogue d'alerte | Elles s'affichent, mais peuvent être à l'étroit (texte coupé au bord) ou difficiles à lire dans un skin sombre. | Mesurées dans la police du skin et peintes avec l'arrière-plan du skin. |
| Titres de page des fenêtres `browse()` | La barre du panneau n'affiche aucun titre de page. | La barre affiche le titre de la page (un titre du skin ou d'un `winset` reste prioritaire). |
| Plafond de qualité de la vue 2.5D | La vue 2.5D est dessinée à pleine échelle, ce qui peut être trop lent sur un téléphone. | Sur les téléphones, elle est dessinée à au plus 1 pixel par pixel d'icône. Le réglage est `opendream.view3d_max_scale` ; 0 signifie aucune limite. |

Si une fenêtre se comporte bizarrement sur votre serveur, demandez à son équipe si le serveur a les modifications du client OpenDream.

## Limites connues

- Uniquement le moteur 299.2.7 ou 300.0.4 et uniquement l'ARM64 (voir ci-dessus). Les serveurs sur d'autres moteurs affichent le message habituel « non disponible » ou fonctionnent sans pages web. Les serveurs encore sur la 299.2.x se connectent sans panneaux web tant qu'ils ne sont pas mis à jour : le module de vue web est maintenant compilé pour la 300.0.4.
- Tout dans un jeu OpenDream dépend du code du serveur. Signalez les problèmes avec un [rapport d'appareil](https://github.com/jknpj/SS14-Android/issues/new?template=device-report.yml) ou un [rapport de bug](https://github.com/jknpj/SS14-Android/issues/new/choose), et lisez [Partager les journaux](share-logs.md) avant de joindre un journal.
- Le joystick et le bouton UI déplaçables de la 0.14.0 sont dans le moteur 299.2.7 ou 300.0.4 ; ils fonctionnent donc sur tous les serveurs qui utilisent l'un des deux, serveurs SS14 compris ; voir [Installation et commandes](install.md).
