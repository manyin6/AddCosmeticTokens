# AddCosmeticTokens

R.E.P.O. BepInEx 插件（GUID `yue.AddCosmeticTokens` **1.0.1**）。给本机 MetaSave 加服饰币（税款代币）。

[![Version](https://img.shields.io/badge/version-1.0.1-blue)](https://github.com/manyin6/AddCosmeticTokens/releases)
[![Game](https://img.shields.io/badge/R.E.P.O.-v0.5.1-orange)](https://store.steampowered.com/app/3241660/REPO/)
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](LICENSE)

## 下载

从 [Releases](https://github.com/manyin6/AddCosmeticTokens/releases/latest) 下载 `AddCosmeticTokens-1.0.1.zip`，把 DLL 放到：

```
BepInEx/plugins/AddCosmeticTokens/
```

改 DLL 后须**完全退出** `REPO.exe` 再拷贝、再启动。从 Steam 打开游戏时，插件必须在 Steam 游戏目录的 `BepInEx/plugins`。

## 操作

游戏不弹系统鼠标。

1. **F8** 开面板
2. **方向键** 选：绿普通 / 蓝罕见 / 紫稀有 / 黄超稀有 / 四种各加 / 关闭
3. **回车** 确认
4. 数字键改数量，Backspace 删，Esc 关

单次最多 200。右下角 HUD 最多画 65 枚，多出的仍可抽。解锁走原版抽奖机，衣柜可穿，联机别人能看见你穿的，收藏只在你本机。

## 构建

```bash
dotnet build AddCosmeticTokens.csproj -c Release
```

自定义游戏目录：

```bash
dotnet build -c Release -p:GameDir="E:\\SteamLibrary\\steamapps\\common\\REPO"
```

本机没有游戏目录时，会改用 NuGet 参考库（BepInEx 源 + `R.E.P.O.GameLibs.Steam` 0.4.4-ngd.0）。公开参考库目前最新为 0.4.4，与目标游戏 v0.5.1 可能不完全一致。

输出：`bin/AddCosmeticTokens.dll`。

## 许可证

MIT License
