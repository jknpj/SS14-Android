[English](../share-logs.md) | [Português (Brasil)](../pt-BR/share-logs.md) | [Русский](../ru/share-logs.md) | [Українська](../uk/share-logs.md) | [Polski](../pl/share-logs.md) | [Deutsch](../de/share-logs.md) | Español | [简体中文](../zh-CN/share-logs.md) | [Français](../fr/share-logs.md)

# Compartir registros: qué contiene el zip

En el launcher, abre **Opciones** y toca **"Abrir directorio de logs"**. En Android esto abre un diálogo **"Share logs"** (Compartir registros). No se crea nada hasta que pulsas **Share** (Compartir); entonces la app crea un zip y abre el menú de compartir de Android para que elijas adónde va. La propia app no sube nada.

**Las issues de GitHub son públicas.** Lee esta página antes de adjuntar un registro a una.

## Siempre incluido en el zip

Estos dos grupos se incluyen siempre, y contienen la dirección del servidor y el nombre de tu cuenta de SS14 (sin contraseña). El botón "What is always included?" (¿Qué se incluye siempre?) del diálogo dice lo mismo.

| En el zip | Qué es |
| --- | --- |
| `launcher/` | Los archivos de registro del launcher. |
| `client/client.log`, `client/crash.log` | El registro y el registro de fallos del proceso del juego, si existen. |

## Extras que eliges

El diálogo los lista con una casilla cada uno. **Los tres empiezan marcados**; desmarca los que no quieras compartir. El diálogo está en inglés o en portugués de Brasil, según el idioma del teléfono.

| Casilla | Archivo | Qué contiene |
| --- | --- | --- |
| Crash traces and exit reasons (a trace can hold snippets of memory) (Trazas de fallos y motivos de salida; una traza puede contener fragmentos de memoria) | `client/exit-info.txt`, `client/exit-trace-N.bin` | Por qué Android dice que terminaron por última vez los procesos de la app (hasta 8 entradas, con cifras de memoria), y la traza del fallo o ANR de cada uno, de hasta unos 400 KB por traza. Una traza es un volcado binario y **puede contener fragmentos de memoria**. Solo en Android 11 o posterior. |
| This app's phone log (logcat) (El registro del teléfono de esta app, logcat) | `client/logcat.txt` | Las últimas 6000 líneas del registro de Android de esta misma app. Android no muestra a una app las entradas de otras apps. |
| Web page log (page addresses, titles, console output) (Registro de páginas web: direcciones, títulos y salida de la consola) | `client/wvhost.log` | Para juegos OpenDream: las direcciones y los títulos de las páginas que abrió el juego, y lo que esas páginas escribieron en su consola de JavaScript. Hasta aproximadamente 1 MiB. |

## Antes de publicar uno

- Da por hecho que el zip nombra los servidores en los que has jugado y tu cuenta.
- Si no te parece bien que eso sea público, no lo adjuntes. Indica en la issue que puedes enviarlo en privado.
- Desmarca las trazas de fallos si no quieres que ningún fragmento de memoria salga de tu teléfono.
- Puedes abrir el zip en tu ordenador y comprobar antes su contenido.

[Instalación y controles](install.md) · [Jugar a juegos OpenDream](opendream.md)
