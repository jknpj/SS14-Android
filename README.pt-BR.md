[English](README.md) | Português (Brasil) | [Русский](README.ru.md) | [Українська](README.uk.md) | [Polski](README.pl.md) | [Deutsch](README.de.md) | [Español](README.es.md) | [简体中文](README.zh-CN.md) | [Français](README.fr.md)

> Fork mantido de [CibargStar/SS14-Android](https://github.com/CibargStar/SS14-Android) (MIT). O README em inglês é a fonte de referência; esta é a versão em português das partes voltadas a quem quer testar. A documentação técnica continua em inglês.

# Space Station 14 – Android

<img src="src/SS14.Android/Resources/drawable-nodpi/ss14_logo.png" width="80" alt="Space Station 14">

Um port **não oficial** de Space Station 14 para Android, baseado no **SS14.Launcher e no RobustToolbox originais**. As mudanças de plataforma ficam em [patches](patches/README.md) aplicados sobre fontes upstream fixadas (documentação técnica em inglês).

**Mantenedor:** [jknpj](https://github.com/jknpj). **Autor original:** [CibargStar](https://github.com/CibargStar), que escreveu o port até a versão 0.12.0-dev; a adaptação móvel inicial é de SolomonNumb1 e Ixee24 (veja [patches/README.md](patches/README.md)). Este fork atualiza os motores suportados, troca as chaves de assinatura pelas suas próprias e compila o APK em modo Release. Não tem nenhuma ligação com a Space Wizards.

**Alfa experimental.** O objetivo é conectar em qualquer servidor. Hoje há 9 versões de motor suportadas; o suporte a todos os forks e uma rodada completa de jogo não foram verificados. Relatos de testadores são bem-vindos (veja [Teste](#teste-procuramos-testadores)). [Compatibilidade](docs/compatibility.md) (em inglês).

**Novo na 0.14.0: jogos OpenDream.** Agora dá para jogar jogos BYOND que rodam em servidores [OpenDream](https://github.com/OpenDreamProject/OpenDream) (como o vgstation13). É preciso um celular ARM64, o app 0.14.0 ou mais novo e o motor 299.2.2 (o app o serve com a 299.2.3 corrigida; o OpenDream na 299.2.3 ainda não foi confirmado em um celular), e funciona melhor em servidores que tenham algumas mudanças de cliente do OpenDream que ainda não estão no OpenDream oficial. [Jogando jogos OpenDream](docs/pt-BR/opendream.md). Em qualquer servidor que rode o motor 299.2.2 (servido com a 299.2.3) ou 299.2.3 (inclusive servidores SS14) o joystick e o botão **UI** também podem ser movidos; os outros motores ainda não têm isso. O compartilhamento de logs ficou mais claro ([o que vai no zip](docs/pt-BR/share-logs.md)). Veja o [ROADMAP](ROADMAP.md) (em inglês) para o que vem a seguir.

## Teste (procuramos testadores)

Esta é uma **pré-versão** e precisa de testadores.

1. Baixe o APK da [versão 0.14.0](https://github.com/jknpj/SS14-Android/releases/tag/android-host-0.14.0): `SS14-Android-0.14.0-arm64-coreclr.apk` para quase todos os celulares, ou `SS14-Android-0.14.0-x64-coreclr.apk` para emuladores (jogos OpenDream exigem ARM64). Se o Android informar um conflito de assinatura com um pacote mais antigo, desinstale esse pacote primeiro. Permita a instalação pelo navegador ou gerenciador de arquivos quando o Android pedir. [Detalhes da instalação](docs/pt-BR/install.md).
2. Abra o app, entre na sua conta e escolha um servidor no hub, como de costume.

O que esperar: a primeira conexão baixa o motor do servidor e depois o conteúdo dele, o que pode demorar (servidores baseados em conteúdo Goob são grandes). As conexões seguintes reaproveitam o que já foi baixado.

Problema conhecido: em algumas GPUs Mali, alguns shaders personalizados podem aparecer de forma simples. Um shader que não compila não encerra mais o jogo: o motor tenta de novo uma vez e, se falhar, desenha o shader como um sprite simples. Essa correção está nos 9 motores.

Para contar como foi, abra um [relatório de dispositivo](https://github.com/jknpj/SS14-Android/issues/new?template=device-report.yml) (pode escrever em português). Para anexar um log, abra Opções no app e use "Abrir pasta de log": abre uma janela "Compartilhar logs" que mostra os extras opcionais, monta um zip e abre o menu de compartilhamento ([o que vai no zip](docs/pt-BR/share-logs.md)). **O zip sempre contém o nome da sua conta do SS14 e os endereços dos servidores (sem senha), e as issues são públicas**; só anexe se estiver tudo bem para você. Se preferir, diga na issue que pode enviar o log em particular.

## Confiança e segurança

Isto é diferente do launcher oficial; leia antes de entrar com uma conta principal. Em resumo: o motor é assinado por este fork (não pela Space Wizards) e compilado a partir das tags oficiais do RobustToolbox; versões revogadas pela Space Wizards são recusadas e seguem os redirecionamentos oficiais. Detalhes completos em inglês: [Trust model](README.md#trust-model).

Para conferir o APK, o certificado deve ter o SHA-256 `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e` (também em [updates/apk-certificate-sha256.txt](updates/apk-certificate-sha256.txt)).

## Documentação

| Tarefa | Documento |
| --- | --- |
| Instalar, usar e coletar logs | [Instalação e controles](docs/pt-BR/install.md) |
| Jogar jogos OpenDream (BYOND) | [Jogando jogos OpenDream](docs/pt-BR/opendream.md) |
| Saber o que vai no zip de logs | [Compartilhar logs](docs/pt-BR/share-logs.md) |
| Quais servidores funcionam | [Compatibility](docs/compatibility.md) (em inglês) |
| Compilar a partir do código-fonte | [Building](docs/building.md) (em inglês) |
| Contribuir | [CONTRIBUTING](CONTRIBUTING.md) (em inglês) |
| Ler em outro idioma | A primeira linha de cada página lista as traduções: `README.<lang>.md` e `docs/<lang>/` para pt-BR, ru, uk, pl, de, es, zh-CN e fr |

O inglês é a fonte de referência. Os arquivos em português (`README.pt-BR.md` e `docs/pt-BR/`) precisam ser atualizados na mesma mudança que os originais em inglês.

## Licenças

O código de integração é [MIT](LICENSE). Upstream, recursos e bibliotecas nativas mantêm as próprias licenças. [Fontes das adaptações e autores](patches/README.md). Ícone do SS14: AftrLite, CC-BY-SA-4.0; [atribuição](src/SS14.Android/Assets/ss14-icon-attribution.txt).
