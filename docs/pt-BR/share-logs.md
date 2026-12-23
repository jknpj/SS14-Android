[English](../share-logs.md) | Português (Brasil) | [Русский](../ru/share-logs.md) | [Українська](../uk/share-logs.md) | [Polski](../pl/share-logs.md) | [Deutsch](../de/share-logs.md) | [Español](../es/share-logs.md) | [简体中文](../zh-CN/share-logs.md) | [Français](../fr/share-logs.md)

# Compartilhar logs: o que vai no zip

No launcher, abra **Options** e toque em **"Open log directory"**. No Android isso abre uma janela **"Compartilhar logs"** ("Share logs", em inglês). Nada é montado até você apertar **Share**; aí o app monta um zip e abre o menu de compartilhamento do Android para você escolher para onde ele vai. O próprio app não envia nada.

**As issues no GitHub são públicas.** Leia esta página antes de anexar um log a uma delas.

## Sempre no zip

Estes dois grupos sempre entram, e eles trazem o endereço do servidor e o nome da sua conta do SS14 (sem senha). O botão "What is always included?" da janela diz o mesmo.

| No zip | O que é |
| --- | --- |
| `launcher/` | Os arquivos de log do launcher. |
| `client/client.log`, `client/crash.log` | O log e o log de falhas do processo do jogo, se existirem. |

## Extras que você escolhe

A janela lista estes itens, cada um com uma caixa. **Os três começam marcados**; desmarque o que não quiser compartilhar.

| Caixa | Arquivo | O que tem |
| --- | --- | --- |
| Crash traces and exit reasons (a trace can hold snippets of memory) | `client/exit-info.txt`, `client/exit-trace-N.bin` | Por que o Android diz que os processos do app terminaram por último (até 8 entradas, com números de memória) e o rastro de falha ou ANR de cada um, até cerca de 400 KB por rastro. O rastro é um despejo binário e **pode conter trechos da memória**. Só no Android 11 ou mais novo. |
| This app's phone log (logcat) | `client/logcat.txt` | As últimas 6000 linhas do log do Android deste app. O Android não mostra a um app as entradas de outros apps. |
| Web page log (page addresses, titles, console output) | `client/wvhost.log` | Em jogos OpenDream: os endereços e títulos das páginas que o jogo abriu e o que essas páginas escreveram no console de JavaScript. Até cerca de 1 MiB. |

A janela segue o idioma do celular (inglês ou português do Brasil). A tabela mostra os nomes em inglês; em português eles são: "Rastros de falha e motivos de encerramento (um rastro pode conter trechos de memória)", "Log do celular deste app (logcat)" e "Log das páginas web (endereços, títulos, saída do console)", com os botões "Compartilhar", "Cancelar" e "O que sempre vai?".

## Antes de postar um

- Considere que o zip mostra os servidores em que você jogou e a sua conta.
- Se não estiver tudo bem para você isso ser público, não anexe. Diga na issue que pode enviar em particular.
- Desmarque os rastros de falha se não quiser que trechos de memória saiam do seu celular.
- Você pode abrir o zip no computador e conferir o conteúdo antes.

[Instalação e controles](install.md) · [Jogando jogos OpenDream](opendream.md)
