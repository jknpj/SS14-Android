[English](README.md) | [Português (Brasil)](README.pt-BR.md) | [Русский](README.ru.md) | [Українська](README.uk.md) | [Polski](README.pl.md) | [Deutsch](README.de.md) | Español | [简体中文](README.zh-CN.md) | [Français](README.fr.md)

> Fork mantenido de [CibargStar/SS14-Android](https://github.com/CibargStar/SS14-Android) (MIT).

# Space Station 14 – Android

<img src="src/SS14.Android/Resources/drawable-nodpi/ss14_logo.png" width="80" alt="Space Station 14">

[![Android build](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml)
[![Engine builds](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml)

Un port **no oficial** de Space Station 14 para Android basado en el **SS14.Launcher y el RobustToolbox originales**. Los cambios de plataforma se mantienen en [patches](patches/README.md), aplicados sobre fuentes upstream fijadas.

**Mantenedor:** [jknpj](https://github.com/jknpj). **Autor original:** [CibargStar](https://github.com/CibargStar), que escribió el port hasta la 0.12.0-dev; la adaptación móvil inicial es de SolomonNumb1 e Ixee24 (véase [patches/README.md](patches/README.md) y las [licencias](#licencias)). Este fork actualiza los motores compatibles, sustituye las claves de firma por las suyas y compila el APK en modo Release. No tiene ninguna relación con Space Wizards.

**Alfa experimental.** El objetivo es conectarse a cualquier servidor. Actualmente se admiten 10 versiones de motor; no se ha verificado la compatibilidad con todos los forks ni una ronda completa de juego. Se agradecen los informes de los testers (véase [Pruébalo](#pruébalo-se-buscan-testers)). [Compatibilidad](docs/compatibility.md) · [Resultados de validación](docs/current-validation.md).

**Novedad de la 0.14.0: juegos OpenDream.** Ahora puedes jugar a juegos de BYOND que se ejecutan en servidores [OpenDream](https://github.com/OpenDreamProject/OpenDream) (como vgstation13). Hace falta un teléfono ARM64, la app 0.14.0 o posterior y el motor 300.0.1 (la app lo ejecuta con la 300.0.4 corregida), y funciona mejor en servidores que incluyen algunos cambios del cliente de OpenDream que todavía no están en upstream. [Jugar a juegos OpenDream](docs/es/opendream.md). En cualquier servidor que use el motor 299.2.2 (ejecutado con la 299.2.7), 299.2.7, 300.0.1 (ejecutado con la 300.0.4) o 300.0.4 (incluidos los servidores de SS14) también se pueden mover el joystick y el botón **UI**; los demás motores aún no lo tienen. El envío de registros es más claro ([qué contiene el zip](docs/es/share-logs.md)). Consulta el [ROADMAP](ROADMAP.md) para ver lo que viene después.

## Pruébalo: se buscan testers

Esta es una **versión preliminar** y necesita testers.

1. Descarga el APK de la [versión 0.14.0](https://github.com/jknpj/SS14-Android/releases/tag/android-host-0.14.0): `SS14-Android-0.14.0-arm64-coreclr.apk` para casi todos los teléfonos, o `SS14-Android-0.14.0-x64-coreclr.apk` para emuladores (los juegos OpenDream requieren ARM64). Si Android informa de un conflicto de firma con un paquete más antiguo, desinstala primero ese paquete. Permite la instalación desde el navegador o el gestor de archivos cuando Android te lo pida. [Detalles de la instalación](docs/es/install.md).
2. Abre la app, inicia sesión y elige un servidor del hub como de costumbre.

Qué esperar: la primera conexión descarga el motor de ese servidor y después su contenido, lo que puede tardar (los servidores basados en contenido de Goob son grandes). Las conexiones posteriores reutilizan lo descargado.

Problema conocido: en algunas GPU Mali, algunos shaders personalizados pueden mostrarse simplificados. Un shader que no compila ya no detiene el juego: el motor lo reintenta una vez y, si falla, lo dibuja como un sprite simple. Esta corrección está en los 10 motores.

Para contar cómo te fue, abre un [informe de dispositivo](https://github.com/jknpj/SS14-Android/issues/new?template=device-report.yml) (se aceptan informes en portugués). Para adjuntar un registro, abre Opciones en la app y usa "Abrir directorio de logs": se abre un diálogo "Share logs" (Compartir registros) que lista los extras opcionales, crea un zip y abre el menú de compartir ([qué contiene el zip](docs/es/share-logs.md)). **El zip siempre contiene el nombre de tu cuenta de SS14 y las direcciones de los servidores (sin contraseña), y las issues son públicas**, así que adjúntalo solo si te parece bien. Cobertura de motores y límites: [Compatibilidad](docs/compatibility.md).

Los demás idiomas aparecen en la primera línea de esta página.

## Descarga

Las compilaciones del APK se publican en la [página de Releases](https://github.com/jknpj/SS14-Android/releases) como `android-host-*` (la primera versión de este fork fue la 0.13.0; la actual es la 0.14.0) · [Instalación y controles](docs/es/install.md) · [Cambios](CHANGELOG.md)

Para dispositivos ARM64 elige `arm64-coreclr.apk`; para x86-64 elige `x64-coreclr.apk`. El APK contiene el launcher, el cargador y el runtime; no incluye motores. La app descarga el motor y el contenido del servidor. No hacen falta archivos de juego aparte ni un servidor local.

Comprueba la firma antes de instalar: `apksigner verify --print-certs` debe mostrar el digest SHA-256 del certificado `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e` (también en [updates/apk-certificate-sha256.txt](updates/apk-certificate-sha256.txt)).

## Versiones de motor compatibles

Los servidores y jugadores proceden de una instantánea del hub (23 de diciembre de 2026, 00:13 UTC), tras resolver las redirecciones oficiales; el número de jugadores cambia constantemente. Se listan las versiones corregidas del 1 de enero de 2027. Las cifras son las de esa instantánea para las versiones publicadas antes (que ahora atienden estas versiones corregidas); el catálogo también redirige a ellas otras versiones de cada línea (por ejemplo, la 284.0.0 a la 284.0.9, la 289.0.11, la 291.0.8, la 293.0.7, la 298.0.0 a la 298.0.2, la 299.1.2 y la 299.2.0), por lo que la cobertura real es algo mayor.

| Motor | Sustituye a | Servidores | Jugadores |
| --- | --- | --- | --- |
| 300.0.4 | de la 300.0.0 a la 300.0.3 | - | - |
| 299.3.5 | de la 299.3.0 a la 299.3.4 | 2 | 71 |
| 299.2.7 | de la 299.2.0 a la 299.2.6 | 13 | 513 |
| 299.1.7 | de la 299.1.0 a la 299.1.6 | 5 | 53 |
| 298.0.8 | de la 298.0.0 a la 298.0.7 | 1 | 219 |
| 297.0.9 | de la 297.0.0 a la 297.0.8 | 49 | 476 |
| 293.0.12 | de la 293.0.0 a la 293.0.11 | 9 | 59 |
| 291.0.13 | de la 291.0.0 a la 291.0.12 | 4 | 36 |
| 289.0.16 | de la 289.0.0 a la 289.0.15 | 14 | 66 |
| 284.0.15 | de la 284.0.0 a la 284.0.14 | 2 | 55 |

En conjunto resuelven 99 de los 180 servidores del hub que respondían y 1.548 de 2.010 jugadores (77 %) en esa instantánea. Es un recuento de las versiones de motor solicitadas, no una afirmación de que esos servidores sean jugables. Las versiones más grandes que aún no se han portado son la 270.1.12 y la 270.1.11 (16 servidores, 211 jugadores) y la 278.0.8 (2 servidores, 69 jugadores); sus patches requieren resolver conflictos a mano. [Detalles](docs/compatibility.md).

**Los servidores con compilaciones revocadas se atienden mediante la redirección oficial.** El 24 de diciembre de 2026 Space Wizards marcó la versión de parche anterior de cada línea como `insecure` (una corrección de seguridad) y la redirigió a la versión de parche corregida, de modo que un servidor que informe de una versión revocada (por ejemplo, la 299.2.2, la 299.3.0 o la 297.0.4) recibe el motor corregido (la 299.2.7, la 299.3.5 o la 297.0.9), igual que en el launcher oficial. Los binarios revocados ya no se ofrecen, y el launcher sigue comprobando el destino con el manifiesto oficial ([revocación](docs/updates.md#revocation)). Esto supone que el servidor es compatible con la compilación corregida, que es el comportamiento oficial. Que un servidor concreto funcione depende de su versión de motor y de su contenido; véase [compatibilidad](docs/compatibility.md).

## Modelo de confianza

Esto difiere del launcher oficial; léelo antes de iniciar sesión con una cuenta principal.

- **El motor está firmado por este fork, no por Space Wizards.** Las compilaciones oficiales del motor se dirigen a plataformas de escritorio, así que este port usa sus propias compilaciones de RobustToolbox para Android. El cargador verifica cada paquete de motor con una clave pública Ed25519 fijada en el APK ([updates/android-engine-public.pub](updates/android-engine-public.pub), SHA-256 de la clave cruda de 32 bytes `c05185a369510ff5df015fbecd4fa8c6bb7e1b556424405beaf8194390392f96`), no con la clave oficial de SS14. Quien tenga la clave privada correspondiente y pueda publicar el catálogo puede entregar código de motor a todas las instalaciones sin actualizar el APK y sin ningún aviso. El propio motor es código de confianza y no está aislado; el verificador y el sandbox para el *contenido del servidor* (`AssemblyTypeChecker`) siguen activados.
- **Dónde están las claves.** El keystore del APK y la clave de firma del motor se generan localmente y se guardan solo cifrados, fuera de este repositorio y fuera de GitHub (sin secretos del repositorio). La CI compila artefactos de desarrollo firmados con claves desechables; el mantenedor los verifica y los firma localmente. Solo se publican en el repositorio la clave pública y la huella del certificado.
- **Se respetan las revocaciones oficiales, y, si la comprobación no puede completarse, se bloquea el inicio (fail closed).** Antes de iniciar un motor, el launcher obtiene el manifiesto oficial de motores y rechaza una versión que Space Wizards marque como `insecure`, directamente o mediante las redirecciones del manifiesto, aunque el catálogo del fork la siga listando. La última copia válida se guarda (con la hora de descarga) en el almacenamiento privado de la app. Si la descarga falla por cualquier motivo, se usa la copia guardada si tiene como máximo 7 días; si no, el motor no se inicia y el launcher indica que no pudo verificar el motor con la lista oficial de revocaciones y que te conectes a internet y lo reintentes. El generador del catálogo tampoco publica una versión revocada. [Detalles](docs/updates.md#revocation).
- **Compilación Release.** El APK se compila en modo Release, no es depurable y está firmado con el keystore de este fork (v2/v3). La clave es nueva: este fork no confía en las compilaciones de CibargStar firmadas con la clave de depuración.
- **Origen de las actualizaciones.** La app lee sus catálogos de `raw.githubusercontent.com/jknpj/SS14-Android/updates/` y descarga motores y APK de las Releases de este repositorio, solo mediante HTTPS. Los archivos firmados con cualquier otra clave no pasan la comprobación de firma y la conexión se detiene; se conserva el motor instalado previamente.

## Funciones

- Launcher original: hub oficial, cuentas, favoritos y conexión directa.
- Cliente de juego en un proceso aparte; se conservan las comprobaciones de firma del motor y el sandbox de contenido (con la raíz de confianza descrita arriba).
- Descarga y actualización automáticas de la compilación de motor necesaria antes de conectar.
- Las actualizaciones del launcher se descargan en segundo plano y se instalan con la confirmación de Android; [cómo funciona](docs/updates.md).
- Joystick, zoom con pellizco y gestos de rotación de la cámara, modo de pantalla completa.
- [Adaptación opcional del chat, los menús, el lobby, el editor de personajes, Late Join y la guía](docs/mobile-ui.md).
- Ajuste de escala, ocultación del joystick y un panel de FPS/CPU/memoria mediante el botón **UI**.
- Un joystick que se puede mover (mantén un dedo sobre él unos 0,6 s hasta que se vuelva dorado y luego arrástralo) y un botón **UI** arrastrable, con un botón de restablecimiento en los ajustes de pantalla, en los servidores con el motor 299.2.2 (ejecutado con la 299.2.7), 299.2.7, 300.0.1 (ejecutado con la 300.0.4) o 300.0.4. Véase [Instalación y controles](docs/es/install.md).
- Juegos OpenDream (BYOND): modo de ventana única con paneles movibles y minimizables, un host WebView para páginas HTML/tgui, el teclado solo al tocar un campo de texto y un joystick que pulsa las teclas de flecha. [Jugar a juegos OpenDream](docs/es/opendream.md).
- Un diálogo "Share logs" (Compartir registros) que lista lo que se incluye antes de crear el zip: [qué contiene el zip](docs/es/share-logs.md).

## Documentación

| Tarea | Documento |
| --- | --- |
| Instalar, comprobar en un teléfono, recopilar registros | [Instalación](docs/es/install.md) |
| Jugar a juegos OpenDream (BYOND) | [Jugar a juegos OpenDream](docs/es/opendream.md) |
| Saber qué contiene el zip de registros | [Compartir registros](docs/es/share-logs.md) |
| Compilar desde el código fuente | [Building](docs/building.md) (en inglés) |
| Entender cómo está construido el port | [Architecture](docs/architecture.md) (en inglés) |
| Ejecutar las comprobaciones | [Testing](docs/testing.md) (en inglés) |
| Publicar una versión firmada | [Releasing](docs/releasing.md) (en inglés) |
| Contribuir con cambios | [CONTRIBUTING](CONTRIBUTING.md) (en inglés) |
| Ver las próximas tareas | [ROADMAP](ROADMAP.md) (en inglés) |
| Leer en otro idioma | La primera línea de cada página enumera las traducciones: `README.<lang>.md` y `docs/<lang>/` para pt-BR, ru, uk, pl, de, es, zh-CN y fr |

El inglés es la fuente de referencia. Los archivos en español (`README.es.md`, `docs/es/`) deben actualizarse en el mismo cambio que sus originales en inglés.

## Licencias

El código de integración es [MIT](LICENSE). Upstream, los recursos y las bibliotecas nativas conservan sus propias licencias. [Fuentes de las adaptaciones y autores](patches/README.md). Icono de SS14: AftrLite, CC-BY-SA-4.0; [atribución](src/SS14.Android/Assets/ss14-icon-attribution.txt).
