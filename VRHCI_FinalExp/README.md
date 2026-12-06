# VRHCI Final - 云帆万里：海上丝路夜航

《虚拟现实与人机交互》综合项目原型。玩家站在宝船甲板上，通过世界空间射线 UI 启航，抓取舵轮调整航向，在风暴中收帆，最后抵达古里港并读取逐字生成的航海日志。

## 打开方式

1. 在 Unity Hub 中选择“添加”或“打开项目”。
2. 选择本目录 `D:\UnityProjects\VRHCI_FinalExp`。
3. 使用 Unity `2019.4.40f1c1` 打开。
4. 打开场景 `Assets/Scenes/NightVoyage.unity`。
5. 点击 Play。

工程使用运行时自举，不需要手工拖拽组件或安装额外资源包。首次打开需要导入 PICO SDK，耗时约一到两分钟。

## 演示操作

| 操作 | 效果 |
| --- | --- |
| 鼠标左键 / 停留约 1 秒 | 选择世界空间按钮 |
| 鼠标右键拖动 | 转头观察 |
| 鼠标左键按住舵轮并左右拖动 | 转动舵轮 |
| A / D 或左右方向键 | 键盘掌舵 |
| F | 风暴阶段收帆 |
| F1 | 快速进入风暴 |
| F2 | 快速推进到入港 |
| R | 重新开始 |
| C | 将视角回正 |
| Enter | 在标题界面直接启航 |

标题界面还有“风暴演示”入口，适合现场 2 分钟展示时快速进入高潮。

Android 头显模式下的输入映射：

| PICO 操作 | 效果 |
| --- | --- |
| 头部朝向 | 移动中心射线 |
| 扳机键或触摸板按键 | 选择按钮、收帆索 |
| APP/握持键加触摸板左右方向 | 转动舵轮 |
| 射线停留 | 按钮自动选择 |
| 舵轮震动 | 转向反馈 |

## 已实现功能

- 世界空间 VR 风格菜单、停留选择进度条、射线准星和悬停反馈。
- 程序化宝船、船帆、旗帜、绳索、灯笼、舵轮和收帆索。
- 动态海面 Shader、月亮、星点、远岛、礁石、航标和港口灯塔。
- 船舶航向控制、近景与船首视角切换。
- 风暴状态机、雾效、光照变化、降雨、闪电、警报与失败保护。
- 航海日志逐字动画、任务状态、罗盘和操作提示。

## 扩展体验（ExperienceDirector 编排，启动后自动播放）

在原有「启航 → 风暴 → 收帆 → 入港 → 日志」流程之上，新增完整的前置体验链与高光亮点，全部沿用运行时自举、无需手工摆场景：

- 序章「万帆齐发」：约 30 艘程序化宝船船阵从海面驶过，鼓点渐强，标题逐字浮现；可点击跳过（`Assets/Scripts/Expansion/FleetIntroCinematic.cs`）。
- 第一幕「港口展览馆」：宝船 / 郑和 / 龙骨三个悬浮展项，射线停留选择 + 逐字讲解（文案来自课程资料）；「龙骨」隐藏船身露出发光龙骨梁；「郑和」带视角转场到郑和雕像前并返回（`ExhibitionHall.cs`）。
- 第二幕「宝船结构工坊」：展示船爆炸视图拆解为船体、甲板、龙骨、前后桅帆、船舵六部件，各带信息牌；停留或点击部件即吸附归位，全部复原后触发闪光收束（`WorkshopExplodedView.cs`）。
- 「海图台手绘航线」：按住扳机 / 鼠标左键在倾斜海图上亲手绘制泉州到古里的航线，触碰红色礁区会判定重画；被采纳的航线转为横向偏移剖面写入 `SeaLane`，夜航时船按你画的路线走（`RouteChart.cs`）。
- 「挥手升帆」启航仪式：桌面端按住空格或按住左键向上拖动升帆，头显端按住扳机配合触摸板上滑升帆；主帆随进度实时升起，完成播放号子与人群声（`SailHoistCeremony.cs`）。
- 「过洋牵星」：夜航中段出现脉冲北辰星，凝视约 3 秒完成纬度测量，牵星板读数实时收敛并触发航向校准奖励（`StarNavigationEvent.cs`）。
- 「入港烟花」：抵达古里港时触发 9 发彩色烟花粒子爆发与光晕（`HarborFireworks.cs`）。
- 「航海日志盖章」：结算时「重新启航」先锁定，需停留选中印章盖下「大明宝船·印」后才解锁，带震动反馈（`VoyageLogStamp.cs`）。

辅助代码：`ExpansionFactory.cs`（UI / 材质 / 按钮工厂）、`ExpansionAudio.cs`（程序化鼓点、盖印、人群、烟花、升帆音效）。
对原有代码仅有 4 处小补丁：`VoyageManager`（新增 OnStormBegin / OnArrival / OnComplete 事件与 RestartButton 属性）、`SeaLane`（新增 SetRouteProfile 航线剖面）、`VoyageAudio`（新增 PlayCustom）、`NightVoyageBootstrap`（启动末尾创建 ExperienceDirector）。

桌面调试快捷键补充：F3 跳过序章或郑和像巡览，F4 跳过当前前置幕（展览馆 / 结构工坊 / 海图台 / 升帆仪式）；其余沿用下表。
- 程序化海浪、风声、雷声、钟声、UI 音效和教程背景音乐。
- Windows 一键构建菜单：`VRHCI > Build Windows Demo`。

## 主要代码

| 路径 | 用途 |
| --- | --- |
| `Assets/Scripts/Core/NightVoyageBootstrap.cs` | 运行时创建场景、宝船、海面、UI 和音频 |
| `Assets/Scripts/Core/VoyageManager.cs` | 航行状态机、风暴、入港和重置流程 |
| `Assets/Scripts/Interaction/WorldPointer.cs` | VR 风格中心射线与准星 |
| `Assets/Scripts/Interaction/HelmWheel.cs` | 舵轮抓取和航向 |
| `Assets/Scripts/Interaction/SailLever.cs` | 风暴收帆交互 |
| `Assets/Scripts/Environment/WeatherDirector.cs` | 风暴、雨、闪电和环境变化 |
| `Assets/Scripts/UI/HudController.cs` | 桌面 HUD、提示、警报和淡入淡出 |
| `Assets/Shaders/Ocean.shader` | 动态海面 |
| `Assets/Shaders/Rain.shader` | 风暴雨线 |

## PICO 接入状态

工程已经包含原课程资源包中的 `PicoMobileSDK`、Android 插件和运行时可加载的 PICO 相机/手柄预制体，并用 Unity 2019 编译通过。Android 构建启动时会自动创建 `Pvr_UnitySDK` 与 `ControllerManager`，关闭桌面相机，并把头部朝向、触发键、APP/握持键、触摸板和 Neo2 震动接入现有交互。

当前机器没有安装 Android Build Support，也没有连接 PICO 头显，因此头显路径已经写入工程但尚未完成设备实测。安装 Android 模块后，可以执行 `VRHCI > Build PICO Android APK`；如果 APK 在设备上启动异常，优先检查 SDK 版本、相机初始化顺序和手柄 Manager 是否存在。

## 构建

在 Unity 菜单执行：

`VRHCI > Build Windows Demo`

输出位于：

`Builds/VRHCI_FinalExp.exe`

本次交付中的 Windows 构建已实际启动，并自动通过“启航 → 风暴 → 收帆 → 入港 → 日志”冒烟流程。

PICO APK 构建入口为：

`VRHCI > Build PICO Android APK`
