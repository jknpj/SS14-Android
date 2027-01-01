[English](../install.md) | Português (Brasil) | [Русский](../ru/install.md) | [Українська](../uk/install.md) | [Polski](../pl/install.md) | [Deutsch](../de/install.md) | [Español](../es/install.md) | [简体中文](../zh-CN/install.md) | [Français](../fr/install.md)

# Instalação e controles

> **Situação:** o APK deste fork foi verificado de forma estática (assinatura, manifesto, conteúdo). A lista de verificação no fim desta página ainda não foi feita.

Requisitos: Android 8 / API 26+, ARM64 ou x86-64, acesso à internet e espaço livre para motores e conteúdo. O espaço depende do servidor. Jogos OpenDream (BYOND) exigem um celular ARM64 e o app 0.14.0 ou mais novo: [Jogando jogos OpenDream](opendream.md). [Limitações da plataforma](../compatibility.md) (em inglês).

## Instalação

1. Abra as [Releases](https://github.com/jknpj/SS14-Android/releases?q=android-host&expanded=true) e escolha o `android-host-*` mais recente.
2. Baixe o `arm64-coreclr.apk` para ARM64 ou o `x64-coreclr.apk` para x86-64.
3. Opcionalmente, confira a assinatura: `apksigner verify --print-certs` deve mostrar o certificado com SHA-256 `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e`. Permita a instalação pelo navegador ou gerenciador de arquivos e instale o APK. Uma versão com a mesma assinatura se instala por cima da anterior. Se o Android informar um conflito de assinatura com um pacote mais antigo, desinstale esse pacote primeiro (isso apaga os dados dele).
4. Abra o Space Station 14, entre na sua conta e escolha um servidor no hub ou digite um endereço.
5. Aguarde o download do motor e do conteúdo. Não há motores dentro do APK; ao entrar de novo, só os pacotes que mudaram são baixados. Não é preciso um arquivo separado do jogo nem um servidor local.

Se a versão do motor ainda não foi portada, informe o servidor e a versão pedida em uma [issue](https://github.com/jknpj/SS14-Android/issues/new/choose).

## Atualizações

O launcher verifica e baixa sozinho um APK novo. Toque em **"Install update"** (Instalar atualização; o texto aparece em inglês no app) e confirme a instalação no Android. **"Continue"** (Continuar) adia a atualização. Antes de cada conexão, o motor necessário é verificado e, se preciso, atualizado, inclusive correções da mesma versão. [Detalhes](../updates.md) (em inglês).

## Controles

- **Joystick:** disponível no jogo; escondido no lobby. Oito direções; ao soltar ou perder o foco, o movimento para. Em **UI** dá para mudar a escala e esconder o joystick.
- **Mover o joystick (0.14.0; servidores no motor 299.2.2 (servido com a 299.2.7), 299.2.7, 300.0.1 (servido com a 300.0.4) ou 300.0.4, inclusive SS14):** deixe um dedo parado no joystick, sem direcionar, por cerca de 0,6 segundo, até ele ficar dourado; arraste para onde quiser e levante o dedo. A posição é guardada. Servidores SS14 e jogos OpenDream lembram cada um a sua posição.
- **O botão UI (0.14.0; motor 299.2.2 (servido com a 299.2.7), 299.2.7, 300.0.1 (servido com a 300.0.4) ou 300.0.4):** um toque abre as configurações de tela; arrastar move o botão, e a posição é guardada. Por padrão ele fica no centro do topo nos servidores SS14 (onde sempre esteve) e no canto superior esquerdo do mapa nos jogos OpenDream.
- **Redefinir posições (motor 299.2.2 (servido com a 299.2.7), 299.2.7, 300.0.1 (servido com a 300.0.4) ou 300.0.4):** as configurações de tela (botão **UI**) têm um botão que devolve os dois às posições padrão. O texto dele é **"Restaurar as posições do direcional e do botão UI"** em português e "Reset joystick and UI button positions" em inglês.
- **Câmera:** dois dedos no campo de jogo livre: pinça para aproximar de 1 a 4 vezes, giro para rotacionar. O joystick leva a rotação em conta, e a escolha de itens leva em conta a posição da câmera. A área de visão do servidor é mantida.
- **Interface móvel:** a caixa **"Mobile game interface"** (Interface móvel do jogo; em inglês no app) no launcher ativa a [adaptação do chat, dos menus, do lobby, do editor de personagem e do guia](../mobile-ui.md) (em inglês). Desativar devolve a interface original do servidor na próxima vez que o jogo abrir.
- **Tela cheia:** as barras do sistema ficam escondidas; depois de deslizar a partir da borda, o Android pode mostrá-las por um instante.

O gesto da câmera começa fora de janelas, do HUD e de botões, desde que o primeiro dedo não tenha começado a segurar ou arrastar algo no jogo. Esconder o joystick não desativa os gestos. A escala da interface também está na seção "In-game display and controls" (Tela e controles no jogo; em inglês no app) do launcher.

## Debug

Abra **UI → Debug**. O painel mostra FPS, tempo médio de quadro, CPU do processo do jogo, memória do processo (PSS), memória gerenciada do .NET e RAM livre/total. Ele atualiza uma vez por segundo, só enquanto estiver aberto.

A CPU é normalizada pelo número de núcleos: um núcleo ocupado de oito é cerca de 12,5%. A memória do .NET já está incluída na memória do processo; não some com o PSS. O launcher roda em um processo separado.

## Verificando uma versão nova

1. O hub funciona em tela cheia; as barras do sistema ficam escondidas e as linhas de servidor têm uma linha só. Confira a conta e os favoritos.
2. O jogo carrega. O joystick para o personagem ao soltar, inclusive com um segundo dedo apoiado.
3. O Debug atualiza os valores, fecha e abre de novo.
4. A câmera aproxima e gira; depois de girar, o movimento e a escolha de itens funcionam.
5. O guia cabe na tela, fecha e rola. No lobby, o chat fica fixo na parte de baixo da coluna da direita, alinhado às bordas e sem se esconder; ações, informações e o personagem ficam em abas, e Credits e a faixa de música não são cortados. No editor, confira a escolha de seções, as cores, a rotação da pré-visualização, salvar e redefinir; o formulário não precisa de rolagem horizontal.
6. O Late Join cabe na tela, os departamentos trocam, as funções e restrições aparecem. O chat da rodada alterna entre os modos escondido, mínimo e completo. O menu recolhe, os ícones ficam centralizados e os botões respondem no primeiro toque. Histórico, canais, filtros, envio e teclado funcionam.
7. Depois de desativar a interface móvel e reiniciar o jogo, volta o layout original do servidor.
8. Ao minimizar durante o movimento, o personagem para; ao voltar, a tela cheia é restaurada. O teclado abre e fecha.

## Logs

Um [relatório](https://github.com/jknpj/SS14-Android/issues/new/choose) precisa da versão do APK, do celular e do Android, do servidor, da versão do motor, dos passos e, opcionalmente, de um log. No launcher, abra Opções e use "Abrir pasta de log". Desde a 0.14.0 isso abre uma janela **"Compartilhar logs"** ("Share logs", em inglês) que lista os extras opcionais (rastros de falha, o log do celular, o log das páginas web) antes de montar qualquer coisa; depois ele monta um zip e abre o menu de compartilhamento do Android. [O que vai no zip](share-logs.md). Se o Android travar, o `adb logcat` também ajuda. **O zip sempre contém o nome da sua conta do SS14 e os endereços dos servidores (sem senha), e as issues são públicas:** só anexe se estiver tudo bem para você, e remova dados pessoais e endereços de servidores privados. Relatórios em português são bem-vindos.
