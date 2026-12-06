# PICO 4 Ultra 头显验收与排障指南

目标：把头显上能做的准备工作全部前置完成，头显到位后 15 分钟内完成验收。

## 一、连线前已完成的事项

- [x] adb（android-platform-tools）已通过 Homebrew 安装在电脑上，`adb devices` 命令可用
- [x] PICO 运行时预制体完整性校验通过（`Resources/Pico/Pvr_UnitySDK.prefab`、`ControllerManager.prefab` 引用的 SDK 脚本全部存在）
- [x] 全部脚本通过编译验证（0 错误）
- [x] 头显 VR 覆盖层已接入（`VrOverlayHud`）：黑场转场、Toast 提示、状态栏在头显内可见
- [x] 所有交互支持"凝视停留自动触发"兜底，不依赖手柄按键
- [x] 构建入口就绪：Unity 菜单 `VRHCI > Build PICO Android APK`，包名 `com.bnu.vrhci.nightvoyage`
- [x] macOS 打包工具链已备好：Unity 2019.4.40f1 + Android Build Support + 配套 SDK/NDK/JDK 组件（安装在 `/Applications/Unity/Hub/Editor/2019.4.40f1`）

> 注：Unity 2019.4 为 Intel 版本，在 Apple Silicon Mac 上经 Rosetta 2 运行；首次启动如提示安装 Rosetta 请同意。打包前需先在 Unity Hub 登录账号激活免费 Personal 许可证（编辑器无许可证无法启动）。

## 二、头显到位后的操作步骤（约 15 分钟）

1. 头显：设置 → 开发者模式 → 打开 **USB 调试**。
2. 用**支持数据传输**的 USB 线连接头显与电脑；戴上头显，在弹出的授权框里选"允许调试"。
3. 电脑终端执行 `adb devices`，应看到设备序列号（状态 device，不是 unauthorized）。
4. 用 Unity 2019.4.40f1（已装 Android Build Support）打开工程，执行菜单 `VRHCI > Build PICO Android APK`，输出在 `Builds/Android/VRHCI_FinalExp.apk`。
5. 装机：`adb install Builds/Android/VRHCI_FinalExp.apk`（或 Unity Build Settings 里选头显直接 Build And Run）。
6. 头显应用库 → 侧载/未知来源分类中找到 "VRHCI Final - Night Voyage" 并启动。

## 三、头显内验收清单（对照讲义第 5 页）

| # | 验收项 | 通过标准 |
| --- | --- | --- |
| 1 | APK 已安装 | 应用库可找到应用条目 |
| 2 | 入口正确 | 启动后看到「万帆齐发」序章船阵 |
| 3 | VR 显示与操作 | 转头视角正常更新；射线随头部转动；凝视展项约 1 秒自动触发 |
| 4 | 交互流程 | 展览馆三展项 → 爆炸拆解 → 海图画线 → 升帆 → 牵星 → 风暴收帆 → 烟花 → 盖章，均可完成 |
| 5 | 可以再次打开 | 退出后从应用库重新启动正常 |
| 6 | 舒适性 | 转场有黑场淡入淡出；无画面撕裂/漂移 |

## 四、常见异常排查

| 现象 | 可能原因 | 处理 |
| --- | --- | --- |
| 启动黑屏/闪退 | 双相机冲突或 SDK 初始化顺序 | 确认日志含 `NIGHT_VOYAGE_PICO_MODE_ACTIVE`；确认桌面相机已禁用；查看 `adb logcat` 中 Unity 崩溃堆栈 |
| 看不到任何 UI 提示 | 覆盖层未挂上 | 确认启动日志有 PICO 模式标记；`VrOverlayHud` 应挂在 EyeCamera 下 |
| 射线不出现 | ControllerManager 未初始化或 Head 未找到 | 检查 `Resources/Pico` 预制体是否完整；查看 logcat 中 PicoRuntimeSession 报错 |
| 手柄按键无响应 | 设备不识别按键码 | 所有交互都可凝视停留触发，先走兜底；再查 `PicoInputBridge` 的 try/catch 是否吞掉异常 |
| 风暴阶段掉帧 | 雨粒子过多 | 把 `NightVoyageBootstrap.BuildRain` 的 `maxParticles` 从 1800 降到 900 |
| 开场船阵掉帧 | 船只数量过多 | 把 `FleetIntroCinematic.BuildFleet` 的 `count` 从 34 降到 20 |
| Entitlement 相关提示 | 平台授权检查 | 按讲义说明，本地教学测试中忽略该提示继续观察 |

## 五、现场演示建议

- 演示前先完整跑一遍流程热身，确认各环节触发正常。
- 2 分钟演示节奏参考设计方案第十节：序章 15s → 展览馆 25s → 工坊 20s → 画线+升帆 20s → 牵星+风暴 20s → 盖章 20s。
- 备份：桌面录屏视频随时可顶替现场翻车。
