[English](../install.md) | [Português (Brasil)](../pt-BR/install.md) | [Русский](../ru/install.md) | [Українська](../uk/install.md) | [Polski](../pl/install.md) | [Deutsch](../de/install.md) | [Español](../es/install.md) | [简体中文](../zh-CN/install.md) | Français

# Installation et commandes

> **État :** l'APK de ce fork a été vérifié de façon statique (signature, manifeste, contenu). La liste de contrôle à la fin de cette page reste à faire.

Prérequis : Android 8 / API 26+, ARM64 ou x86-64, accès à internet et espace libre pour les moteurs et le contenu. La quantité dépend du serveur. Les jeux OpenDream (BYOND) exigent un téléphone ARM64 et l'application 0.14.0 ou plus récente : [Jouer aux jeux OpenDream](opendream.md). [Limites de la plateforme](../compatibility.md) (en anglais).

## Installation

1. Ouvrez les [Releases](https://github.com/jknpj/SS14-Android/releases?q=android-host&expanded=true) et choisissez le `android-host-*` le plus récent.
2. Téléchargez `arm64-coreclr.apk` pour l'ARM64 ou `x64-coreclr.apk` pour le x86-64.
3. Vous pouvez vérifier la signature : `apksigner verify --print-certs` doit afficher l'empreinte SHA-256 du certificat `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e`. Autorisez l'installation depuis le navigateur ou le gestionnaire de fichiers et installez l'APK. Une version avec la même signature s'installe par-dessus la précédente. Si Android signale un conflit de signature avec un paquet plus ancien, désinstallez d'abord ce paquet (cela supprime ses données).
4. Ouvrez Space Station 14, connectez-vous à votre compte, choisissez un serveur dans le hub ou saisissez une adresse.
5. Attendez le téléchargement du moteur et du contenu. L'APK ne contient aucun moteur ; lors des connexions suivantes, seuls les paquets modifiés sont téléchargés. Aucune archive de jeu séparée ni serveur local n'est nécessaire.

Si la version du moteur n'a pas encore été portée, indiquez le serveur et la version demandée dans une [issue](https://github.com/jknpj/SS14-Android/issues/new/choose).

## Mises à jour

Le launcher vérifie et télécharge automatiquement un nouvel APK. Appuyez sur **« Install update »** (Installer la mise à jour ; libellé en anglais dans l'application) et confirmez l'installation dans Android. **« Continue »** (Continuer) permet de reporter la mise à jour. Avant chaque connexion, le moteur requis est vérifié et, si nécessaire, mis à jour, y compris les correctifs de la même version. [Détails](../updates.md) (en anglais).

## Commandes

- **Joystick :** disponible en jeu ; masqué dans le lobby. Huit directions ; au relâchement ou à la perte du focus, le mouvement s'arrête. Via **UI**, vous pouvez changer l'échelle et masquer le joystick.
- **Déplacer le joystick (0.14.0 ; serveurs sur le moteur 299.2.2 (exécuté sur la 299.2.7), 299.2.7, 300.0.1 (exécuté sur la 300.0.4) ou 300.0.4, SS14 compris) :** posez un doigt sur le joystick sans le diriger pendant environ 0,6 seconde, jusqu'à ce qu'il devienne doré, puis faites-le glisser où vous voulez et levez le doigt. L'emplacement est conservé. Les serveurs SS14 et les jeux OpenDream retiennent chacun le leur.
- **Le bouton UI (0.14.0 ; moteur 299.2.2 (exécuté sur la 299.2.7), 299.2.7, 300.0.1 (exécuté sur la 300.0.4) ou 300.0.4) :** un appui ouvre les réglages d'affichage ; le faire glisser déplace le bouton, et son emplacement est conservé. Par défaut, il se trouve en haut au centre sur les serveurs SS14 (où il a toujours été) et en haut à gauche de la carte dans les jeux OpenDream.
- **Réinitialiser les positions (moteur 299.2.2 (exécuté sur la 299.2.7), 299.2.7, 300.0.1 (exécuté sur la 300.0.4) ou 300.0.4) :** les réglages d'affichage (le bouton **UI**) comportent un bouton « Reset joystick and UI button positions » (Réinitialiser les positions du joystick et du bouton UI ; en portugais, « Restaurar as posições do direcional e do botão UI ») qui remet les deux à leur emplacement par défaut.
- **Caméra :** deux doigts sur la zone de jeu libre : pincez pour zoomer de 1 à 4×, tournez pour faire pivoter. Le joystick tient compte de la rotation, la sélection d'objets tient compte de la position de la caméra. La zone de visibilité du serveur est préservée.
- **Interface mobile :** la case **« Mobile game interface »** (Interface mobile du jeu ; en anglais dans l'application) du launcher active l'[adaptation du chat, des menus, du lobby, de l'éditeur de personnage et du guide](../mobile-ui.md) (en anglais). La désactiver rétablit l'interface d'origine du serveur au prochain démarrage du jeu.
- **Plein écran :** les barres système sont masquées ; après un balayage depuis le bord, Android peut les afficher temporairement.

Le geste de caméra commence en dehors des fenêtres, du HUD et des boutons, tant que le premier doigt n'a pas commencé un appui prolongé ou un glissement dans le jeu. Masquer le joystick ne désactive pas les gestes. L'échelle de l'interface est aussi disponible dans la section « In-game display and controls » (Affichage et commandes en jeu ; en anglais dans l'application) du launcher.

## Debug

Ouvrez **UI → Debug**. Le panneau affiche les FPS, le temps moyen par image, le CPU du processus du jeu, la mémoire du processus (PSS), la mémoire gérée .NET et la RAM libre/totale. Il se met à jour une fois par seconde, uniquement tant qu'il est ouvert.

Le CPU est normalisé par le nombre de cœurs : un cœur occupé sur huit représente environ 12,5 %. La mémoire .NET fait partie de la mémoire du processus ; ne l'ajoutez pas au PSS. Le launcher s'exécute dans un processus séparé.

## Vérifier une nouvelle version

1. Le hub fonctionne en plein écran ; les barres système sont masquées et les lignes de serveur tiennent sur une seule ligne. Vérifiez le compte et les favoris.
2. Le jeu se charge. Le joystick arrête le personnage au relâchement, y compris pendant qu'un second doigt est posé.
3. Debug met à jour ses valeurs, se ferme et se rouvre.
4. La caméra zoome et pivote ; après la rotation, le déplacement et la sélection d'objets fonctionnent.
5. Le guide tient à l'écran, se ferme et défile. Dans le lobby, le chat est ancré en bas de la colonne de droite, aligné sur ses bords et non masqué ; les actions, les informations et le personnage sont dans des onglets, et Credits et la piste ne sont pas coupés. Dans l'éditeur, vérifiez la sélection des sections, les couleurs, la rotation de l'aperçu, l'enregistrement et la réinitialisation ; le formulaire ne nécessite pas de défilement horizontal.
6. Late Join tient à l'écran, les départements changent, les rôles et les restrictions s'affichent. Le chat de la manche bascule entre les modes masqué, minimal et complet. Le menu se replie, les icônes sont centrées, les boutons répondent dès le premier toucher. L'historique, les canaux, les filtres, l'envoi et le clavier fonctionnent.
7. Après avoir désactivé l'interface mobile et redémarré le jeu, la disposition d'origine du serveur revient.
8. Lorsque l'application est réduite pendant un déplacement, le personnage s'arrête ; au retour, le plein écran est rétabli. Le clavier s'ouvre et se ferme.

## Journaux

Un [rapport](https://github.com/jknpj/SS14-Android/issues/new/choose) nécessite la version de l'APK, l'appareil et la version d'Android, le serveur, la version du moteur, les étapes et, facultativement, un journal. Dans le launcher, ouvrez Options et utilisez « Ouvrir l'historique d'activité (log directory) ». Depuis la 0.14.0, cela ouvre une boîte de dialogue **« Share logs »** (Partager les journaux) qui liste les extras facultatifs (traces de plantage, journal du téléphone, journal des pages web) avant de construire quoi que ce soit ; ensuite elle construit un zip et ouvre la feuille de partage d'Android. [Contenu du zip](share-logs.md). En cas de plantage d'Android, `adb logcat` est aussi utile. **Le zip contient toujours le nom de votre compte SS14 et les adresses des serveurs (pas de mot de passe), et les issues sont publiques :** ne le joignez que si cela vous convient, et retirez les données personnelles et les adresses de serveurs privés. Les rapports en portugais sont bienvenus ; voir la [version portugaise](../pt-BR/install.md).
