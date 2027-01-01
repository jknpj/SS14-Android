[English](../opendream.md) | Português (Brasil) | [Русский](../ru/opendream.md) | [Українська](../uk/opendream.md) | [Polski](../pl/opendream.md) | [Deutsch](../de/opendream.md) | [Español](../es/opendream.md) | [简体中文](../zh-CN/opendream.md) | [Français](../fr/opendream.md)

# Jogando jogos OpenDream

Desde a versão 0.14.0, o app consegue entrar em jogos BYOND que rodam em servidores [OpenDream](https://github.com/OpenDreamProject/OpenDream), por exemplo o vgstation13. Isto é não oficial e não tem ligação com o OpenDream, o BYOND nem a Space Wizards. O próprio OpenDream ainda está em desenvolvimento, então alguns jogos ou recursos podem não funcionar.

## O que você precisa

- **App 0.14.0 ou mais novo.** Apps mais antigos param com "This server requires additional functionality that is not yet supported on your current platform".
- **Um celular ARM64.** O módulo de páginas web é compilado só para ARM64, então as versões x86-64 (emuladores) não conseguem entrar em jogos OpenDream.
- **Um servidor no motor 300.0.1 (a versão fixada pelo OpenDream).** Desde 1 de janeiro o app o serve com a 300.0.4 corrigida, que tem o mesmo shim de janela única e um módulo de web view recompilado. O app baixa esse motor sozinho. [Motores suportados](../compatibility.md) (em inglês).
- Acesso à internet. A primeira conexão baixa o motor 300.0.4, depois o módulo de web view e depois o conteúdo do jogo. Isso pode demorar.

## Como jogar

1. Abra o app, entre na conta como de costume e escolha o servidor (pelo hub ou pelo endereço).
2. Aguarde os downloads. Não é preciso ligar nada: o app percebe que o jogo é um jogo OpenDream e ativa o modo descrito abaixo.
3. Jogue com o joystick, toques e o teclado. As janelas da interface do jogo abrem como painéis (veja abaixo).

## O que muda em um jogo OpenDream

- **Uma janela só.** O Android mostra uma janela, então as janelas extras do jogo (as janelas do `browse()`, os painéis do próprio jogo, as janelas do tgui) abrem como painéis sobre o jogo. Um painel pode ser movido pela barra de título, redimensionado pelas bordas, fechado ou **minimizado**: um painel minimizado vai para uma barra de abas na parte de baixo da tela, e tocar na aba o traz de volta. Um painel nunca fica maior que 90% da tela, mesmo que o jogo peça mais. O painel sempre mantém a barra, mesmo que o jogo tenha pedido uma janela sem barra de título, porque no celular a barra é a única forma de mover, minimizar ou fechar.
- **Páginas web.** As páginas HTML e tgui são desenhadas pelo WebView do Android, por meio de um módulo pequeno que o app baixa e verifica (veja [como funciona](../webview-module.md), em inglês). Um dedo rola, um toque clica. No máximo 8 páginas ficam abertas ao mesmo tempo; se o Android tomar de volta o renderizador de uma página, ela é refeita (até 3 vezes).
- **Teclado.** O teclado na tela só abre quando você toca em um campo de texto (a barra do chat, um campo de formulário em uma página). Quando o próprio jogo move o foco do teclado, por exemplo depois de um clique no mapa, o teclado continua fechado.
- **Joystick.** O joystick aperta as **setas**, que é com o que os jogos BYOND andam (W/A/S/D só funcionam no "hotkey mode" deles). A posição inicial é o canto inferior esquerdo do mapa. Duas setas são seguradas para a diagonal.
- **Visão 2.5D.** Em servidores que têm uma visão 2.5D, o desenho é limitado nos celulares para continuar jogável; veja a tabela abaixo.

## Mudanças do lado do servidor

Boa parte disso depende do código do **cliente** OpenDream que o servidor envia aos jogadores, então só quem opera o servidor pode adicioná-lo. As mudanças de cliente do OpenDream citadas aqui ainda não estão no OpenDream oficial. O app conecta e joga mesmo em um servidor sem elas, com estas diferenças:

| Recurso | Sem as mudanças de cliente | Com elas |
| --- | --- | --- |
| Mover uma janela com `winset pos` | Os popups abrem centralizados e em cascata. Você ainda pode mover um painel pela barra dele. | A posição é aplicada (por um comando do motor Android), então o jogo consegue posicionar janelas. |
| Arrastar janelas tgui pelo cabeçalho delas | Não funciona: o `winget` continua devolvendo a posição da skin, então o tgui nunca sai dela. Use a barra do painel. | Funciona: o `winget` devolve a posição guardada. |
| Opção `titlebar` do `browse()` | Ignorada. Uma janela tgui com barra de título própria também ganha a barra do painel com legenda. | A janela é criada sem barra de título; o painel ainda mantém a barra fina dele, sem legenda. |
| Opção `can_resize` do `browse()` | Ignorada. Todo painel pode ser redimensionado. | Também ignorada: o motor não consegue impedir que uma janela seja redimensionada, então todo painel pode ser redimensionado. |
| `cef_to_byond` (como o tgui envia chamadas) | O tgui ainda funciona por links `byond://`, mas chamadas em sequência rápida podem se substituir, e as muito longas (2048 caracteres ou mais) podem ser cortadas, então algumas ações da interface podem ser perdidas. | As chamadas são enviadas uma depois da outra, em ordem, e nenhuma se perde. |
| Janelas de alerta | Aparecem, mas podem ficar apertadas (texto cortado na borda) ou difíceis de ler em uma skin escura. | Medidas na fonte da skin e pintadas com o fundo da skin. |
| Títulos de página das janelas `browse()` | A barra do painel não mostra o título da página. | A barra mostra o título da página (um título da skin ou de um `winset` continua valendo mais). |
| Limite de qualidade da visão 2.5D | A visão 2.5D é desenhada em escala cheia, o que pode ser lento demais no celular. | No celular é desenhada com no máximo 1 pixel por pixel de ícone. A configuração é `opendream.view3d_max_scale`; 0 significa sem limite. |

Se uma janela se comporta de forma estranha no seu servidor, pergunte à equipe dele se o servidor tem as mudanças de cliente do OpenDream.

## Limites conhecidos

- Só o motor 299.2.7 ou 300.0.4 e só ARM64 (veja acima). Servidores em outros motores mostram a mensagem usual de "não disponível" ou funcionam sem páginas web. Servidores que ainda estão na 299.2.x entram sem painéis web até atualizarem: o módulo de visualização web agora é compilado para a 300.0.4.
- Tudo em um jogo OpenDream depende do código do servidor. Relate problemas com um [relatório de dispositivo](https://github.com/jknpj/SS14-Android/issues/new?template=device-report.yml) ou um [relatório de bug](https://github.com/jknpj/SS14-Android/issues/new/choose) (pode escrever em português) e leia [Compartilhar logs](share-logs.md) antes de anexar um log.
- O joystick e o botão UI móveis da 0.14.0 estão no motor 299.2.7 ou 300.0.4, então funcionam em todo servidor que usa um dos dois, inclusive servidores SS14; veja [Instalação e controles](install.md).
