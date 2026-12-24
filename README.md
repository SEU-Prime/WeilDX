# WeilDX

Unity 6000.5.9f1 · 源码快照（非官方维护版）

仓库只包含当前版本的 C# 源码、脚本 GUID、着色器源码和必要的版本信息。没有歌曲、谱面、图像、音视频、字体、预制体、场景、插件二进制、回放或密钥。不是安装包，也无法仅靠仓库启动游戏。

## 当前改动

- 新增可选启动器入口、四页设置导航和资源管理等子页面。保留界面不代表所有选项已实现。下载校验代码只经过本地样本测试，本地样本 ZIP 安装已验证，未验证完整资源包、远端下载或联网登录。
- 1P / 2P 长按分别映射 Select，同区双指映射可在设置开启；投币和刷卡可打开单行 SGWMID 输入框，回车交给 SgwmInput.Submitted，Esc 或点击框外取消。公开版不含登录后端；未接入处理器时提交不会联网，红框表示输入未被接受。

- 双屏等比显示，窗口尺寸改变时刷新触控区域，过滤黑边输入。
- 接入 LuoMi 1.7 触控参数、速度和转向响应、触环显示及双人回放触点层。回放只显示，不向实时触控注入按键。
- 上屏数字缺少引用时重新绑定；游客普通谱面按 101.0000% 减去实际损失显示；结算页单独处理显示。
- 修复等待页蓝底被关闭、单谱面卡片残留切换标签及多种材质纯白问题。

- 修复结算时间轴计数目标、DX 评分差值、分档数字和速度提示布局；增加字体回退和编辑器检查。
- Touch-Hold 与引导线使用透明径向填充，双屏弹窗按相机视口采样背景。需同步替换 ShaderSource 下同名着色器。

### 资源管理与诊断日志

1. 在启动器的「游戏资源管理」中点击「管理」，输入本地 ZIP 绝对路径，或从应用持久化目录的 Downloads 中选择 ZIP。Unity 编辑器中可留空，点「安装 ZIP」选择文件。
2. 使用可信的 1.6 包。支持包根目录或 StreamingAssets/ 下的 A000/、Table/、RomConfig.xml 和可选 SupportConfig.xml。仅安装运行时数据，跳过 Assets/，不能代替工程依赖部署。请预留足够的解压空间。
3. 安装成功后自动启用新版本。点击「刷新」查看版本，选择「原始资源」可切回。安装器检查目录结构，不验证资源来源或完整游戏兼容性。
4. 点击日志「导出」，在 Application.persistentDataPath/Logs 查看本次会话的诊断摘要。仅保留最近 2000 条警告和错误等事件的时间、级别和可识别的方法名，不复制原始日志或登录响应。

## 安装、部署与运行

### 1. 准备环境
使用 Unity Hub 安装 Unity **6000.5.9f1**，按目标平台安装对应 Build Support。Android 还需要 SDK、NDK 和 OpenJDK。使用目标工程原有的 Packages 和 ProjectSettings，确认启用 UI Toolkit、UGUI、TextMeshPro 和兼容的 Unity Timeline，并允许旧版 Input API。

这是增量源码，**不要直接用 Unity Hub 打开克隆的目录**。需要自备有权使用的同版本完整 Unity 工程、配套插件和运行数据。请先关闭 Unity，备份完整工程，或在副本中操作。

### 2. 获取并合并源码
在目标工程之外打开 PowerShell：
```powershell
git clone https://github.com/SEU-Prime/WeilDX.git
cd WeilDX
git log -1 --oneline
```

用目录比较工具将仓库的 `Assets/Scripts`、`Assets/Platform` 和 `Assets/Editor` 增量合并到工程同名目录。已有脚本核对 GUID 后再合并；新脚本连同同名 .meta 一起复制。不要删除工程独有的资源、插件或配置。将 `ShaderSource` 中的同名文件内容替换到工程原着色器中，保留目标 .meta。不要把它们再导入一份。

可选触控面板依赖工程中自备的 `Resources/WeilTouchMenu.uxml`、`AndroidSettingsMenu.uss`、`AndroidSettingsMenuPanelSettings.asset`、主题及字体。缺少菜单或面板时保留简易调试界面。仓库不含这些资源，也不包含服务端或认证凭据。

### 3. 放置运行数据
编辑器依次检查工程上一级、工程根目录、Assets 下的 StreamingAssets。建议只保留一套匹配数据，例如：
```text
Workspace/
  GameProject/
    Assets/Scenes/Startup.unity
    Packages/
    ProjectSettings/
  StreamingAssets/
    A000/
    Table/
    RomConfig.xml
```
这三项是路径检测条件，并非完整数据清单。启动后核对 Console 中的 StreamingRoot，避免旧数据目录被优先选用。

### 4. 编辑器启动
Unity Hub → Add → 选择 GameProject。首次导入等待编译结束，先处理第一条红色编译错误。保存当前场景，再选 **SDGB → Temporary local guest**，这会打开 Startup 场景进入 Play。游客确认页可按 Enter。退出 Play 后用 **SDGB → Restore normal entry** 取消临时游客设置。正式联网依赖未随仓库提供。

**可选启动器**：须自备匹配的 UI 文件与图标，包含 `Assets/Resources/WeilLauncher/Launcher.uxml`、同目录样式、字体和 brightness_medium，另需上述游戏菜单资源、`Resources/Fonts/NotoSansSC-Bold.ttf` 和 `Resources/AndroidSimulationControls`。这些文件不随源码发布。没有它们请直接使用原 Startup 场景。

准备好后，先备份 Build Settings，关闭编辑器，用下方相同的路径变量运行 `& $unity -batchmode -quit -projectPath $project -executeMethod WeilLaunchSetup.Create`，创建启动器场景并加入构建列表。再打开编辑器，选择 **SDGB → Launch WeilDX**，点击 START 进入 Startup。

也可以在关闭同工程的编辑器后用 PowerShell 启动（替换示例路径）：
```powershell
$unity = 'C:/Unity/6000.5.9f1/Editor/Unity.exe'
$project = 'D:/Workspace/GameProject'
& $unity -projectPath $project -executeMethod IntegrationStart.RunGuest -logFile "$project/guest.log"
```

### 5. 部署独立运行版本
在 File → Build Profiles 选择平台，直接启动时检查 Startup 是首个启用场景；启用启动器时按 WeilLauncher、Startup 排列，确认两者均已启用、原工程所需场景齐全且原生插件支持目标架构，再 Build 到工程外的空目录。Windows 优先读取可执行文件旁的 StreamingAssets；Android/iOS 读取应用的 `Application.persistentDataPath/StreamingAssets`，通过有权限的部署工具放入数据后再启动。编辑器游客菜单不包含在独立包里。以上为部署说明，并非手机实测结果。

### 6. 操作和排错
- F8 切换触点；F10 或左上角菜单打开设置。关闭设置后重启检查配置。
- 缺少菜单：检查 UXML、面板和主题依赖。紫色材质：检查 Shader 编译日志、名称及原 GUID。启动无数据：检查目录层级和资源版本。
- 回退时恢复备份的源码、着色器和 .meta，不覆盖个人数据。

## 补充说明

1. 在已有且有权使用的匹配工程副本中合并 Scripts、Platform、Editor 源码，保留已有资源引用。ShaderSource 是文本源码，需替换工程内同名着色器内容并保留原 GUID。资源侧的精灵边界、字体和预制体修订不随源码分发。
2. 由工程提供匹配的依赖、场景、独立运行数据。网络、二维码等私有参数不分发，不要将凭据写入公开仓库。
3. F10 或 SETTINGS 开启设置。Dynamic size 与 Speed / turns 控制动态半径；Show ring 显示外圈；Live areas 显示触区。SAVE / RELOAD 对应 maiconf.ini 的 Input 段。编辑器使用项目根目录，移动端使用 persistentDataPath。
4. Replay last 10 s 可回看近期触区；Latest .luomireplay 读取 persistentDataPath/Replays 中最新文件。

## 验证范围

在配套本地工程中执行 Unity 批处理 WeilRegression.Run，使用双人测试回放，覆盖 68 个触区中心、触环、延迟、回放隔离、选曲卡片和上屏数字。完整回归还需要上述本地触控面板。复测时设置 WEIL_REPLAY_FIXTURE 为兼容的双人测试样本路径。未进行手机真机验证。

触控及回放适配参考 LuoMi 1.7。相关作品与第三方组件的权利归各自权利人所有。
