# AddCosmeticTokens

R.E.P.O. BepInEx 插件（GUID `yue.AddCosmeticTokens` **1.0.1**）。给本机 MetaSave 加服饰币（税款代币）。

## 操作

游戏不弹系统鼠标。

1. **F8** 开面板
2. **方向键** 选：绿普通 / 蓝罕见 / 紫稀有 / 黄超稀有 / 四种各加 / 关闭
3. **回车** 确认
4. 数字键改数量，Backspace 删，Esc 关

单次最多 200。右下角 HUD 最多画 65 枚，多出的仍可抽。解锁走原版抽奖机，衣柜可穿，联机别人能看见你穿的，收藏只在你本机。

## 编译 / 安装

```
dotnet build D:\作业\AddCosmeticTokens\AddCosmeticTokens.csproj -c Release
```

拷 `bin\AddCosmeticTokens.dll` 到：

- `D:\steamnb\steamapps\common\REPO\BepInEx\plugins\AddCosmeticTokens\`
- `%APPDATA%\com.kesomannen.gale\repo\profiles\共享\BepInEx\plugins\AddCosmeticTokens\`

改 DLL 须**完全退出** `REPO.exe`。悦从 Steam 开游戏，用 Steam 这份。net48，引用游戏目录 BepInEx core 与 `REPO_Data\Managed`。
