[English](../opendream.md) | [Português (Brasil)](../pt-BR/opendream.md) | [Русский](../ru/opendream.md) | [Українська](../uk/opendream.md) | [Polski](../pl/opendream.md) | [Deutsch](../de/opendream.md) | Español | [简体中文](../zh-CN/opendream.md) | [Français](../fr/opendream.md)

# Jugar a juegos OpenDream

Desde la 0.14.0 la app puede unirse a juegos de BYOND que se ejecutan en servidores [OpenDream](https://github.com/OpenDreamProject/OpenDream), por ejemplo vgstation13. Esto no es oficial y no está afiliado a OpenDream, BYOND ni Space Wizards. OpenDream sigue en desarrollo, así que algunos juegos o funciones pueden no funcionar.

## Qué necesitas

- **App 0.14.0 o posterior.** Las apps anteriores se detienen con "This server requires additional functionality that is not yet supported on your current platform" (Este servidor requiere una funcionalidad adicional que todavía no es compatible con tu plataforma actual).
- **Un teléfono ARM64.** El módulo de páginas web se compila solo para ARM64, así que las compilaciones x86-64 (emuladores) no pueden unirse a juegos OpenDream.
- **Un servidor con el motor 300.0.1 (la versión que fija OpenDream).** Desde el 1 de enero la app lo ejecuta con la 300.0.4 corregida, que tiene el mismo modo de ventana única y un módulo de vista web recompilado. La app lo descarga automáticamente. [Motores compatibles](../compatibility.md) (en inglés).
- Acceso a internet. La primera conexión descarga el motor 300.0.4, luego el módulo de vista web y después el contenido del juego. Esto puede tardar.

## Cómo jugar

1. Abre la app, inicia sesión como de costumbre y elige el servidor (desde el hub o por dirección).
2. Espera a que terminen las descargas. No hay que activar nada: la app detecta que el juego es un juego OpenDream y activa el modo descrito a continuación.
3. Juega con el joystick, toques y el teclado. Las ventanas de la interfaz del juego se abren como paneles (véase más abajo).

## Qué es diferente en un juego OpenDream

- **Una sola ventana.** Android muestra una ventana, así que las ventanas emergentes del juego (las ventanas de `browse()`, los paneles propios del juego, las ventanas de tgui) se abren como paneles sobre el juego. Un panel se puede mover por su barra de título, redimensionar por sus bordes, cerrar o **minimizar**: un panel minimizado pasa a una barra de pestañas en la parte inferior de la pantalla, y al tocar su pestaña vuelve. Un panel nunca es mayor que el 90 % de la pantalla, aunque el juego pida más. Un panel siempre conserva su barra, incluso si el juego pidió una ventana sin barra de título, porque en un teléfono la barra es la única forma de moverlo, minimizarlo o cerrarlo.
- **Páginas web.** Las páginas HTML y tgui las dibuja el WebView de Android, mediante un pequeño módulo que la app descarga y verifica (véase [cómo funciona](../webview-module.md), en inglés). Un dedo desplaza, un toque hace clic. Hay como máximo 8 páginas abiertas a la vez; si Android libera el renderizador de una página, la página se reconstruye (hasta 3 veces).
- **Teclado.** El teclado en pantalla se abre solo al tocar un campo de texto (la barra de chat, un campo de formulario de una página). Cuando el juego mueve el foco del teclado por sí mismo, por ejemplo tras un clic en el mapa, el teclado permanece cerrado.
- **Joystick.** El joystick pulsa las **teclas de flecha**, que son las que usan los juegos de BYOND para moverse (W/A/S/D solo funcionan en su "modo de teclas rápidas"). Su lugar predeterminado es la esquina inferior izquierda del mapa. Para una diagonal se mantienen dos flechas.
- **Vista 2.5D.** En los servidores que tienen una vista 2.5D, el dibujado se limita en los teléfonos para que siga siendo jugable; véase la tabla siguiente.

## Cambios del lado del servidor

Gran parte de esto depende del código del **cliente** de OpenDream que el servidor envía a los jugadores, así que solo el operador del servidor puede añadirlo. Los cambios del cliente de OpenDream mencionados aquí todavía no están en el OpenDream upstream. La app se conecta y juega igualmente en un servidor que no los tiene, con estas diferencias:

| Función | Sin los cambios del cliente | Con ellos |
| --- | --- | --- |
| Mover una ventana con `winset pos` | Las ventanas emergentes se abren centradas y en cascada. Aun así puedes mover un panel por su barra. | Se aplica la posición (un comando del motor de Android), así que el juego puede colocar las ventanas. |
| Arrastrar las ventanas de tgui por su propia cabecera | No funciona: `winget` sigue respondiendo la posición del skin, así que tgui nunca se desplaza de ella. Usa la barra del panel. | Funciona: `winget` devuelve la posición guardada. |
| Opción `titlebar` de `browse()` | Se ignora. Una ventana de tgui con su propia barra de título también recibe la barra del panel con un rótulo. | La ventana se crea sin barra de título; el panel conserva su barra estrecha, sin rótulo. |
| Opción `can_resize` de `browse()` | Se ignora. Todos los paneles se pueden redimensionar. | También se ignora: el motor no puede impedir que se redimensione una ventana, así que todos los paneles se pueden redimensionar. |
| `cef_to_byond` (cómo envía tgui las llamadas) | tgui sigue funcionando mediante enlaces `byond://`, pero las llamadas que llegan en rápida sucesión pueden sustituirse entre sí, y las muy largas (2048 caracteres o más) pueden cortarse, así que algunas acciones de la interfaz pueden perderse. | Las llamadas se envían una tras otra, en orden, y no se pierde ninguna. |
| Diálogos de alerta | Aparecen, pero pueden verse apretados (texto cortado en el borde) o difíciles de leer en un skin oscuro. | Se miden con la fuente del skin y se pintan con el fondo del skin. |
| Títulos de página de las ventanas de `browse()` | La barra del panel no muestra el título de la página. | La barra muestra el título de la página (un título del skin o de un `winset` sigue teniendo prioridad). |
| Límite de calidad de la vista 2.5D | La vista 2.5D se dibuja a escala completa, lo que puede ser demasiado lento en un teléfono. | En los teléfonos se dibuja a no más de 1 píxel por píxel de icono. El ajuste es `opendream.view3d_max_scale`; 0 significa sin límite. |

Si una ventana se comporta de forma extraña en tu servidor, pregunta a su personal si el servidor tiene los cambios del cliente de OpenDream.

## Límites conocidos

- Solo el motor 299.2.7 o 300.0.4 y solo ARM64 (véase arriba). Los servidores con otros motores muestran el mensaje habitual de "no disponible" o funcionan sin páginas web. Los servidores que siguen en la 299.2.x se unen sin paneles web hasta que se actualicen: el módulo de vista web ahora está compilado para la 300.0.4.
- Todo en un juego OpenDream depende del código del servidor. Informa de los problemas con un [informe de dispositivo](https://github.com/jknpj/SS14-Android/issues/new?template=device-report.yml) o un [informe de errores](https://github.com/jknpj/SS14-Android/issues/new/choose), y lee [Compartir registros](share-logs.md) antes de adjuntar un registro.
- El joystick y el botón UI movibles de la 0.14.0 están en el motor 299.2.7 o 300.0.4, así que funcionan en todos los servidores que usan alguno de los dos, SS14 incluido; véase [Instalación y controles](install.md).
