[English](README.md) | [Português (Brasil)](README.pt-BR.md) | [Русский](README.ru.md) | [Українська](README.uk.md) | [Polski](README.pl.md) | [Deutsch](README.de.md) | [Español](README.es.md) | 简体中文 | [Français](README.fr.md)

> [CibargStar/SS14-Android](https://github.com/CibargStar/SS14-Android)（MIT）的维护分支。

# Space Station 14 – Android

<img src="src/SS14.Android/Resources/drawable-nodpi/ss14_logo.png" width="80" alt="Space Station 14">

[![Android build](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml)
[![Engine builds](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml)

这是 Space Station 14 的**非官方** Android 移植版，基于**原版 SS14.Launcher 和 RobustToolbox**。平台相关的改动以[补丁](patches/README.md)的形式保存，应用在固定版本的上游源码之上。

**维护者：**[jknpj](https://github.com/jknpj)。**原作者：**[CibargStar](https://github.com/CibargStar)，他编写了截至 0.12.0-dev 的移植版；最初的移动端适配由 SolomonNumb1 和 Ixee24 完成（参见 [patches/README.md](patches/README.md) 和[许可证](#许可证)）。本分支更新了所支持的引擎，把签名密钥换成了自己的，并以 Release 模式构建 APK。它与 Space Wizards 没有任何关联。

**实验性 Alpha。**目标是能够连接任何服务器。目前支持 10 个引擎版本；尚未验证对所有分支服务器的支持，也未验证完整的一局游戏。欢迎测试者反馈（参见[参与测试](#参与测试)）。[兼容性](docs/compatibility.md) · [验证结果](docs/current-validation.md)。

**0.14.0 新增：OpenDream 游戏。**现在你可以玩运行在 [OpenDream](https://github.com/OpenDreamProject/OpenDream) 服务器上的 BYOND 游戏（例如 vgstation13）。需要 ARM64 手机、0.14.0 或更新版本的应用以及 300.0.1（应用用修复后的 300.0.4 运行它）引擎；在带有一些尚未进入上游的 OpenDream 客户端改动的服务器上效果最好。[玩 OpenDream 游戏](docs/zh-CN/opendream.md)。在任何运行 299.2.2（实际使用 299.2.7）、299.2.7、300.0.1（实际使用 300.0.4）或 300.0.4 引擎的服务器上（包括 SS14 服务器），摇杆和 **UI** 按钮也可以移动；其他引擎暂时还没有此功能。日志分享也更清晰了（[压缩包里有什么](docs/zh-CN/share-logs.md)）。后续计划见 [ROADMAP](ROADMAP.md)。

## 参与测试

这是一个**预发布版本**，需要测试者。

1. 从 [0.14.0 版本](https://github.com/jknpj/SS14-Android/releases/tag/android-host-0.14.0)下载 APK：几乎所有手机使用 `SS14-Android-0.14.0-arm64-coreclr.apk`，模拟器使用 `SS14-Android-0.14.0-x64-coreclr.apk`（OpenDream 游戏需要 ARM64）。如果 Android 提示与旧软件包存在签名冲突，请先卸载该软件包。当 Android 询问时，允许从浏览器或文件管理器安装。[安装详情](docs/zh-CN/install.md)。
2. 打开应用，登录，像往常一样从大厅（hub）选择一个服务器。

预期情况：第一次连接会下载该服务器所需的引擎，然后下载其内容，这可能需要一段时间（基于 Goob 内容的服务器体积较大）。之后的连接会复用这些下载内容。

已知问题：在部分 Mali GPU 上，一些自定义着色器可能只显示为简单效果。无法编译的着色器不再导致游戏中断：引擎会重试一次，否则将其绘制为普通精灵。该修复已包含在全部 10 个引擎中。

要反馈使用情况，请提交[设备报告](https://github.com/jknpj/SS14-Android/issues/new?template=device-report.yml)（欢迎使用葡萄牙语）。要附上日志，请在应用中打开 设置 并使用 "打开日志文件夹"：它会打开一个 "Share logs"（分享日志）对话框，列出可选的附加内容，生成一个 zip 压缩包并打开分享面板（[压缩包里有什么](docs/zh-CN/share-logs.md)）。**压缩包始终包含你的 SS14 账号名和服务器地址（不含密码），而 issue 是公开的**，所以只有在你能接受这一点时才附上它。引擎覆盖范围和限制：[兼容性](docs/compatibility.md)。

其他语言列在本页第一行。

## 下载

APK 构建以 `android-host-*` 的名称发布在 [Releases 页面](https://github.com/jknpj/SS14-Android/releases)（本分支的首个版本是 0.13.0；当前版本是 0.14.0） · [安装与操作](docs/zh-CN/install.md) · [更新日志](CHANGELOG.md)

ARM64 设备请选择 `arm64-coreclr.apk`；x86-64 请选择 `x64-coreclr.apk`。APK 内包含启动器、加载器和运行时，不包含引擎。引擎和服务器内容由应用下载。不需要单独的游戏文件，也不需要本地服务器。

安装前请检查签名：`apksigner verify --print-certs` 必须显示证书 SHA-256 摘要 `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e`（同样见 [updates/apk-certificate-sha256.txt](updates/apk-certificate-sha256.txt)）。

## 支持的引擎版本

服务器和玩家数据来自一次 hub 快照（2026 年 12 月 23 日 00:13 UTC），已在解析官方重定向之后统计；玩家数量时刻在变化。列出的是 2027 年 1 月 1 日发布的修复版本。数字是该快照中此前已发布版本的统计（现在由这些修复版本提供服务）；目录还会把每个系列的更多版本重定向到它们（例如 284.0.0 到 284.0.9、289.0.11、291.0.8、293.0.7、298.0.0 到 298.0.2、299.1.2 和 299.2.0），因此实际覆盖范围会略高。

| 引擎 | 替代 | 服务器 | 玩家 |
| --- | --- | --- | --- |
| 300.0.4 | 300.0.0 到 300.0.3 | - | - |
| 299.3.5 | 299.3.0 到 299.3.4 | 2 | 71 |
| 299.2.7 | 299.2.0 到 299.2.6 | 13 | 513 |
| 299.1.7 | 299.1.0 到 299.1.6 | 5 | 53 |
| 298.0.8 | 298.0.0 到 298.0.7 | 1 | 219 |
| 297.0.9 | 297.0.0 到 297.0.8 | 49 | 476 |
| 293.0.12 | 293.0.0 到 293.0.11 | 9 | 59 |
| 291.0.13 | 291.0.0 到 291.0.12 | 4 | 36 |
| 289.0.16 | 289.0.0 到 289.0.15 | 14 | 66 |
| 284.0.15 | 284.0.0 到 284.0.14 | 2 | 55 |

这些版本合计覆盖了该快照中 180 个有响应的 hub 服务器中的 99 个，以及 2,010 名玩家中的 1,548 名（77%）。这里统计的是被请求的引擎版本，并不表示这些服务器都可以正常游玩。尚未移植的最大版本是 270.1.12 和 270.1.11（16 个服务器，211 名玩家）以及 278.0.8（2 个服务器，69 名玩家）；它们的补丁需要手动解决冲突。[详情](docs/compatibility.md)。

**使用已撤销构建的服务器通过官方重定向提供服务。**2026 年 12 月 24 日，Space Wizards 将每个系列的上一个补丁版本标记为 `insecure`（安全修复），并重定向到修复后的补丁版本，因此报告已撤销版本（例如 299.2.2、299.3.0 或 297.0.4）的服务器会得到修复后的引擎（299.2.7、299.3.5 或 297.0.9），与官方启动器一致。被撤销的二进制文件不再提供，启动器仍会对照官方清单检查目标版本（[撤销](docs/updates.md#revocation)）。这假定服务器与修复后的构建兼容，这也是官方的行为。某个服务器能否正常运行取决于它的引擎版本和内容；参见[兼容性](docs/compatibility.md)。

## 信任模型

这与官方启动器不同；用主账号登录之前请先阅读。

- **引擎由本分支签名，而不是 Space Wizards。**官方引擎构建面向桌面平台，所以本移植版使用自己构建的 Android 版 RobustToolbox。加载器使用固定在 APK 中的 Ed25519 公钥验证每个引擎包（[updates/android-engine-public.pub](updates/android-engine-public.pub)，32 字节原始密钥的 SHA-256 为 `c05185a369510ff5df015fbecd4fa8c6bb7e1b556424405beaf8194390392f96`），而不是官方 SS14 的密钥。任何持有对应私钥并能发布目录的人，都可以在无需更新 APK、也没有任何提示的情况下，向所有安装推送引擎代码。引擎本身是受信任的代码，不在沙箱中运行；针对*服务器内容*的验证器和沙箱（`AssemblyTypeChecker`）仍然保持启用。
- **密钥保存在哪里。**APK 密钥库和引擎签名密钥在本地生成，仅以加密形式保存在本仓库和 GitHub 之外（不使用仓库 secrets）。CI 构建用一次性密钥签名的开发产物；维护者在本地验证并签名。仓库中只提交公钥和证书指纹。
- **遵守官方撤销，并且检查失败时拒绝放行。**启动器在启动引擎之前会获取官方引擎清单，拒绝 Space Wizards 标记为 `insecure` 的版本（无论是直接标记还是通过清单中的重定向），即使本分支的目录仍列出它。最近一次有效的副本（连同获取时间）保存在应用私有存储中。如果因任何原因获取失败，只有当已保存的副本不超过 7 天时才会使用它；否则引擎不会启动，启动器会提示无法对照官方撤销列表验证引擎，请联网后重试。目录生成器也拒绝发布被撤销的版本。[详情](docs/updates.md#revocation)。
- **Release 构建。**APK 以 Release 模式构建，不可调试，并使用本分支的密钥库签名（v2/v3）。该密钥是全新的：本分支不信任 CibargStar 用调试密钥签名的构建。
- **更新来源。**应用从 `raw.githubusercontent.com/jknpj/SS14-Android/updates/` 读取目录，并仅通过 HTTPS 从本仓库的 Releases 下载引擎和 APK。由任何其他密钥签名的文件都无法通过签名检查，连接会停止；已安装的引擎会保留。

## 功能

- 原版启动器：官方 hub、账号、收藏和直接连接。
- 游戏客户端运行在独立进程中；保留引擎签名检查和内容沙箱（信任根见上文）。
- 连接前自动下载并更新所需的引擎构建。
- 启动器更新在后台下载，并通过 Android 的确认流程安装；[工作原理](docs/updates.md)。
- 摇杆、双指缩放和相机旋转手势、全屏模式。
- 可选的[聊天、菜单、大厅、角色编辑器、Late Join 和指南的适配](docs/mobile-ui.md)。
- 缩放设置、隐藏摇杆，以及通过 **UI** 按钮打开的 FPS/CPU/内存面板。
- 在运行 299.2.2（实际使用 299.2.7）、299.2.7、300.0.1（实际使用 300.0.4）或 300.0.4 引擎的服务器上，摇杆可以移动（手指按住约 0.6 秒直到它变成金色，然后拖动），**UI** 按钮也可以拖动，显示设置中还有一个重置按钮。参见[安装与操作](docs/zh-CN/install.md)。
- OpenDream（BYOND）游戏：单窗口模式，面板可移动、可最小化；用于 HTML/tgui 页面的 WebView 宿主；仅在点按文本框时才弹出键盘；摇杆模拟方向键。[玩 OpenDream 游戏](docs/zh-CN/opendream.md)。
- 一个 "Share logs"（分享日志）对话框，在生成 zip 之前列出包含的内容：[压缩包里有什么](docs/zh-CN/share-logs.md)。

## 文档

| 任务 | 文档 |
| --- | --- |
| 安装、在手机上检查、收集日志 | [安装](docs/zh-CN/install.md) |
| 玩 OpenDream（BYOND）游戏 | [玩 OpenDream 游戏](docs/zh-CN/opendream.md) |
| 了解日志压缩包的内容 | [分享日志](docs/zh-CN/share-logs.md) |
| 从源码构建 | [Building](docs/building.md)（英文） |
| 了解移植版是如何组成的 | [Architecture](docs/architecture.md)（英文） |
| 运行检查 | [Testing](docs/testing.md)（英文） |
| 发布已签名的版本 | [Releasing](docs/releasing.md)（英文） |
| 参与贡献 | [CONTRIBUTING](CONTRIBUTING.md)（英文） |
| 查看后续任务 | [ROADMAP](ROADMAP.md)（英文） |
| 阅读其他语言版本 | 每页第一行列出了翻译：`README.<lang>.md` 和 `docs/<lang>/`，包括 pt-BR、ru、uk、pl、de、es、zh-CN 和 fr |

英文是权威来源。简体中文文件（`README.zh-CN.md`、`docs/zh-CN/`）必须与其英文原文在同一次改动中更新。

## 许可证

集成代码采用 [MIT](LICENSE) 许可。上游、资源和原生库保留各自的许可证。[改编来源与作者](patches/README.md)。SS14 图标：AftrLite，CC-BY-SA-4.0；[署名](src/SS14.Android/Assets/ss14-icon-attribution.txt)。
