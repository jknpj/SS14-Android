[English](../install.md) | [Português (Brasil)](../pt-BR/install.md) | [Русский](../ru/install.md) | [Українська](../uk/install.md) | [Polski](../pl/install.md) | [Deutsch](../de/install.md) | Español | [简体中文](../zh-CN/install.md) | [Français](../fr/install.md)

# Instalación y controles

> **Estado:** el APK de este fork se ha verificado de forma estática (firma, manifiesto, contenido). La lista de comprobación del final de esta página todavía está por hacer.

Requisitos: Android 8 / API 26+, ARM64 o x86-64, acceso a internet y espacio libre para motores y contenido. La cantidad depende del servidor. Los juegos OpenDream (BYOND) requieren un teléfono ARM64 y la app 0.14.0 o posterior: [Jugar a juegos OpenDream](opendream.md). [Limitaciones de la plataforma](../compatibility.md) (en inglés).

## Instalación

1. Abre las [Releases](https://github.com/jknpj/SS14-Android/releases?q=android-host&expanded=true) y elige el `android-host-*` más reciente.
2. Descarga `arm64-coreclr.apk` para ARM64 o `x64-coreclr.apk` para x86-64.
3. Opcionalmente, comprueba la firma: `apksigner verify --print-certs` debe mostrar el digest SHA-256 del certificado `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e`. Permite la instalación desde el navegador o el gestor de archivos e instala el APK. Una versión con la misma firma se instala sobre la anterior. Si Android informa de un conflicto de firma con un paquete más antiguo, desinstala primero ese paquete (esto borra sus datos).
4. Abre Space Station 14, inicia sesión en tu cuenta y elige un servidor del hub o introduce una dirección.
5. Espera a que se descarguen el motor y el contenido. El APK no incluye motores; al volver a entrar solo se descargan los paquetes que han cambiado. No hace falta un archivo de juego aparte ni un servidor local.

Si la versión del motor aún no se ha portado, indica el servidor y la versión solicitada en una [issue](https://github.com/jknpj/SS14-Android/issues/new/choose).

## Actualizaciones

El launcher busca y descarga automáticamente un APK nuevo. Pulsa **"Install update"** (Instalar actualización; este texto aparece en inglés en la app) y confirma la instalación en Android. **"Continue"** (Continuar) permite posponer la actualización. Antes de cada conexión se comprueba el motor necesario y, si hace falta, se actualiza, incluidas las correcciones de la misma versión. [Detalles](../updates.md) (en inglés).

## Controles

- **Joystick:** disponible en el juego; oculto en el lobby. Ocho direcciones; al soltar o perder el foco, el movimiento se detiene. Con **UI** puedes cambiar la escala y ocultar el joystick.
- **Mover el joystick (0.14.0; servidores con el motor 299.2.2 (ejecutado con la 299.2.7), 299.2.7, 300.0.1 (ejecutado con la 300.0.4) o 300.0.4, SS14 incluido):** mantén un dedo sobre el joystick sin dirigirlo durante unos 0,6 segundos, hasta que se vuelva dorado; después arrástralo adonde quieras y levanta el dedo. La posición se conserva. Los servidores de SS14 y los juegos OpenDream recuerdan cada uno su propia posición.
- **El botón UI (0.14.0; motor 299.2.2 (ejecutado con la 299.2.7), 299.2.7, 300.0.1 (ejecutado con la 300.0.4) o 300.0.4):** un toque abre los ajustes de pantalla; arrastrarlo mueve el botón, y su posición se conserva. De forma predeterminada está en el centro superior en los servidores de SS14 (donde siempre ha estado) y en la esquina superior izquierda del mapa en los juegos OpenDream.
- **Restablecer posiciones (motor 299.2.2 (ejecutado con la 299.2.7), 299.2.7, 300.0.1 (ejecutado con la 300.0.4) o 300.0.4):** los ajustes de pantalla (el botón **UI**) tienen un botón "Reset joystick and UI button positions" (Restablecer las posiciones del joystick y del botón UI; en portugués, "Restaurar as posições do direcional e do botão UI") que devuelve ambos a sus posiciones predeterminadas.
- **Cámara:** dos dedos sobre el campo de juego libre: pellizca para hacer zoom de 1 a 4×, gira para rotar. El joystick tiene en cuenta la rotación y la selección de objetos tiene en cuenta la posición de la cámara. Se conserva el área de visibilidad del servidor.
- **Interfaz móvil:** la casilla **"Mobile game interface"** (Interfaz de juego móvil; en inglés en la app) del launcher activa la [adaptación del chat, los menús, el lobby, el editor de personajes y la guía](../mobile-ui.md) (en inglés). Al desactivarla se restaura la interfaz original del servidor la próxima vez que se inicie el juego.
- **Pantalla completa:** las barras del sistema están ocultas; tras deslizar desde el borde, Android puede mostrarlas temporalmente.

El gesto de la cámara empieza fuera de las ventanas, del HUD y de los botones, siempre que el primer dedo no haya iniciado una pulsación larga o un arrastre en el juego. Ocultar el joystick no desactiva los gestos. La escala de la interfaz también está disponible en la sección "In-game display and controls" (Pantalla y controles en el juego; en inglés en la app) del launcher.

## Debug

Abre **UI → Debug**. El panel muestra los FPS, el tiempo medio de fotograma, la CPU del proceso del juego, la memoria del proceso (PSS), la memoria administrada de .NET y la RAM libre/total. Se actualiza una vez por segundo, solo mientras está abierto.

La CPU se normaliza por el número de núcleos: un núcleo ocupado de ocho equivale a aproximadamente un 12,5 %. La memoria de .NET forma parte de la memoria del proceso; no la sumes al PSS. El launcher se ejecuta como un proceso aparte.

## Comprobar una versión nueva

1. El hub funciona en pantalla completa; las barras del sistema están ocultas y las filas de servidores ocupan una sola línea. Comprueba la cuenta y los favoritos.
2. El juego carga. El joystick detiene al personaje al soltarlo, también mientras se mantiene un segundo dedo apoyado.
3. Debug actualiza sus lecturas, se cierra y se vuelve a abrir.
4. La cámara hace zoom y rota; tras rotar, el movimiento y la selección de objetos funcionan.
5. La guía cabe en la pantalla, se cierra y se desplaza. En el lobby, el chat queda fijado en la parte inferior de la columna derecha, alineado con sus bordes y sin ocultarse; las acciones, la información y el personaje están en pestañas, y Credits y la pista de música no se cortan. En el editor, comprueba la selección de secciones, los colores, la rotación de la vista previa, guardar y restablecer; el formulario no necesita desplazamiento horizontal.
6. Late Join cabe en la pantalla, los departamentos cambian y se muestran los roles y las restricciones. El chat de la ronda alterna entre los modos oculto, mínimo y completo. El menú se pliega, los iconos están centrados y los botones responden desde el primer toque. Historial, canales, filtros, envío y teclado funcionan.
7. Tras desactivar la interfaz móvil y reiniciar el juego, vuelve el diseño original del servidor.
8. Al minimizar durante el movimiento, el personaje se detiene; al volver, se restaura la pantalla completa. El teclado se abre y se cierra.

## Registros

Un [informe](https://github.com/jknpj/SS14-Android/issues/new/choose) necesita la versión del APK, el dispositivo y la versión de Android, el servidor, la versión del motor, los pasos y, opcionalmente, un registro. En el launcher abre Opciones y usa "Abrir directorio de logs". Desde la 0.14.0 esto abre un diálogo **"Share logs"** (Compartir registros) que lista los extras opcionales (trazas de fallos, el registro del teléfono, el registro de las páginas web) antes de crear nada; después crea un zip y abre el menú de compartir de Android. [Qué contiene el zip](share-logs.md). Si Android falla, `adb logcat` también es útil. **El zip siempre contiene el nombre de tu cuenta de SS14 y las direcciones de los servidores (sin contraseña), y las issues son públicas:** adjúntalo solo si te parece bien, y elimina los datos personales y las direcciones de servidores privados. Se aceptan informes en portugués; véase la [versión en portugués](../pt-BR/install.md).
