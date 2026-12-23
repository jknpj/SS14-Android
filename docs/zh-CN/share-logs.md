[English](../share-logs.md) | [Português (Brasil)](../pt-BR/share-logs.md) | [Русский](../ru/share-logs.md) | [Українська](../uk/share-logs.md) | [Polski](../pl/share-logs.md) | [Deutsch](../de/share-logs.md) | [Español](../es/share-logs.md) | 简体中文 | [Français](../fr/share-logs.md)

# 分享日志：压缩包里有什么

在启动器中打开 **Options** 并点按 **"Open log directory"**。在 Android 上，这会打开一个 **"Share logs"**（分享日志）对话框。在你按下 **Share**（分享）之前不会生成任何内容；之后应用会生成一个 zip 压缩包并打开 Android 的分享面板，让你选择发送到哪里。应用本身不会上传任何内容。

**GitHub 上的 issue 是公开的。**在把日志附到 issue 之前，请先阅读本页。

## 压缩包中始终包含的内容

这两组内容始终会被包含，它们会带有服务器地址和你的 SS14 账号名（不含密码）。对话框中的 "What is always included?"（始终包含什么？）按钮说明的也是同样的内容。

| 压缩包中的位置 | 内容 |
| --- | --- |
| `launcher/` | 启动器的日志文件。 |
| `client/client.log`、`client/crash.log` | 游戏进程的日志和崩溃日志（如果存在）。 |

## 由你选择的附加内容

对话框用复选框逐项列出这些内容。**三项默认都是勾选的**；取消勾选你不想分享的项目。对话框使用英语或巴西葡萄牙语，取决于手机的语言。

| 复选框 | 文件 | 包含的内容 |
| --- | --- | --- |
| Crash traces and exit reasons (a trace can hold snippets of memory)（崩溃跟踪和退出原因；跟踪中可能包含内存片段） | `client/exit-info.txt`、`client/exit-trace-N.bin` | Android 记录的应用各进程上次退出的原因（最多 8 条，附带内存数据），以及每个进程的崩溃或 ANR 跟踪，每条跟踪最大约 400 KB。跟踪是二进制转储，**可能包含内存片段**。仅限 Android 11 或更新版本。 |
| This app's phone log (logcat)（此应用的手机日志） | `client/logcat.txt` | 此应用自身 Android 日志的最后 6000 行。Android 不会向应用显示其他应用的日志条目。 |
| Web page log (page addresses, titles, console output)（网页日志：页面地址、标题、控制台输出） | `client/wvhost.log` | 针对 OpenDream 游戏：游戏打开的页面的地址和标题，以及这些页面写入其 JavaScript 控制台的内容。最大约 1 MiB。 |

## 发布之前

- 假定压缩包会写明你玩过的服务器和你的账号。
- 如果你不能接受这些内容被公开，就不要附上它。请在 issue 中说明你可以私下发送。
- 如果你不希望任何内存片段离开你的手机，请取消勾选崩溃跟踪。
- 你可以先在电脑上打开压缩包检查其内容。

[安装与操作](install.md) · [玩 OpenDream 游戏](opendream.md)
