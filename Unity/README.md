# Unity 框架使用文档

基于唐老师 Unity 基础小框架课程的重构精简版本。适用于中小型 Unity 项目快速搭建。

---

## 目录结构

```
Unity/Framework/
├── Singleton/       单例基类（3种模式）
├── Mono/            公共Mono管理器
├── EventCenter/     全局事件系统
├── Pool/            对象池管理器
├── Res/             资源管理器
├── Audio/           音频管理器
├── UI/              UI管理器
├── Scene/           场景管理器
├── Input/           输入管理器
├── Timer/           计时器管理器
└── Util/            工具类
```

---

## 快速开始

### 1. 导入框架

将 `Unity/Framework/` 文件夹拷贝到你的 Unity 项目的 `Assets/Scripts/` 下即可。无需额外配置。

### 2. 资源目录约定

框架假设以下 `Resources/` 目录结构：

```
Resources/
├── UI/
│   ├── UICamera.prefab       (UI专用相机)
│   ├── Canvas.prefab         (含 Bottom/Middle/Top/System 子节点)
│   ├── EventSystem.prefab
│   └── [面板名].prefab       (各UI面板)
├── Sound/
│   └── SfxSource.prefab      (音效播放器预制体,需含AudioSource组件)
└── [其他预制体]/
```

---

## 模块详解

### Singleton - 单例模式（3种）

| 类 | 适用场景 | 使用方式 |
|----|---------|---------|
| `BaseManager<T>` | 纯逻辑管理器，不需要 MonoBehaviour | 继承 + 私有构造函数 |
| `SingletonMono<T>` | 需要手动挂载到场景中的单例 | 继承 + 手动挂载到 GameObject |
| `SingletonAutoMono<T>` | 需要 Coroutine 能力的管理器 | 继承，自动创建 GameObject |

#### BaseManager - 非 Mono 单例

```csharp
// 定义
public class GameDataMgr : BaseManager<GameDataMgr>
{
    private GameDataMgr() { }  // 必须：私有构造函数
    
    public int score;
}

// 使用
GameDataMgr.Instance.score += 100;
```

**原理**：通过反射调用私有构造函数，保证外部无法 `new`。线程安全（双重锁检查）。

#### SingletonMono - 手动挂载单例

```csharp
// 定义
public class GameController : SingletonMono<GameController>
{
    protected override void Awake()
    {
        base.Awake();  // 必须调用 base
        // 初始化逻辑
    }
}

// 使用（需要先手动挂载到场景对象上）
GameController.Instance.DoSomething();
```

**特点**：场景切换不销毁（DontDestroyOnLoad）。重复挂载时自动销毁多余实例。

#### SingletonAutoMono - 自动创建单例

```csharp
// 定义（MonoMgr 就是用这种方式）
public class MonoMgr : SingletonAutoMono<MonoMgr>
{
    // 首次访问 Instance 时自动创建 GameObject
}

// 使用
MonoMgr.Instance.StartCoroutine(MyCoroutine());
```

**特点**：无需手动挂载，首次访问时自动创建。适合需要协程的管理器。

---

### MonoMgr - 公共 Mono 管理器

为非 MonoBehaviour 类提供 Update/FixedUpdate/LateUpdate 回调和协程能力。

```csharp
// 注册帧更新回调
MonoMgr.Instance.AddUpdateListener(MyUpdate);
MonoMgr.Instance.AddFixedUpdateListener(MyFixedUpdate);
MonoMgr.Instance.AddLateUpdateListener(MyLateUpdate);

// 移除回调
MonoMgr.Instance.RemoveUpdateListener(MyUpdate);

// 开启协程
Coroutine co = MonoMgr.Instance.StartCoroutine(MyCoroutine());
MonoMgr.Instance.StopCoroutine(co);
```

**典型场景**：`InputMgr`、`AudioMgr`、`TimerMgr` 等非 Mono 单例需要每帧检测时使用。

---

### EventCenter - 全局事件系统

基于观察者模式的全局事件总线，支持泛型参数和无参事件。

```csharp
// === 带参数事件 ===

// 监听
EventCenter.Instance.AddEventListener<int>("PlayerDied", OnPlayerDied);

// 触发
EventCenter.Instance.EventTrigger("PlayerDied", playerID);

// 移除
EventCenter.Instance.RemoveEventListener<int>("PlayerDied", OnPlayerDied);

// 回调定义
private void OnPlayerDied(int id) { /* ... */ }


// === 无参事件 ===

EventCenter.Instance.AddEventListener("GamePaused", OnGamePaused);
EventCenter.Instance.EventTrigger("GamePaused");
EventCenter.Instance.RemoveEventListener("GamePaused", OnGamePaused);


// === 清理 ===
EventCenter.Instance.Clear();              // 清除所有事件
EventCenter.Instance.Clear("PlayerDied");  // 清除指定事件
```

**注意事项**：
- 泛型类型必须严格匹配。`AddEventListener<int>` 对应 `EventTrigger<int>`
- 场景切换时建议调用 `Clear()` 防止野引用
- 同一个方法不要重复监听（会触发多次）

---

### PoolMgr - 对象池管理器

支持两种池：**GameObject 池**（预制体）和**数据结构池**（纯 C# 对象）。

#### GameObject 池

```csharp
// 获取对象（从池中取或新实例化）
GameObject bullet = PoolMgr.Instance.GetObj("Prefabs/Bullet");

// 回收对象（放回池中）
PoolMgr.Instance.PushObj(bullet);

// 清空所有池
PoolMgr.Instance.ClearPool();
```

**上限复用机制**：
- 预制体上可挂载 `PoolObj` 组件设置 `maxNum`（默认50）
- 超出上限时不会创建新对象，而是复用最早被取出的对象
- 这样保证内存不会无限增长

**层级整理**：
- `PoolMgr.isOpenLayout = true`（默认）时，回收的对象会统一放在 `Pool/[名称]/` 层级下
- 设为 `false` 可关闭层级整理以微量提升性能

#### 数据结构池

```csharp
// 实现 IPoolObject 接口
public class BulletData : IPoolObject
{
    public int damage;
    public Vector3 direction;
    
    public void ResetInfo()
    {
        damage = 0;
        direction = Vector3.zero;
    }
}

// 获取
BulletData data = PoolMgr.Instance.GetObj<BulletData>();

// 回收（自动调用 ResetInfo）
PoolMgr.Instance.PushObj(data);

// 命名空间隔离
BulletData data = PoolMgr.Instance.GetObj<BulletData>("EnemyBullets");
```

---

### ResMgr - 资源管理器

封装 `Resources.Load`，增加**引用计数**防止重复加载和内存泄漏。

```csharp
// 同步加载（引用计数+1）
GameObject prefab = ResMgr.Instance.Load<GameObject>("Prefabs/Player");
AudioClip clip = ResMgr.Instance.Load<AudioClip>("Audio/BGM/Main");

// 异步加载（引用计数+1，加载完成后回调）
ResMgr.Instance.LoadAsync<GameObject>("Prefabs/Boss", (prefab) =>
{
    GameObject boss = Instantiate(prefab);
});

// 卸载引用（引用计数-1）
ResMgr.Instance.UnloadAsset<GameObject>("Prefabs/Player");

// 强制卸载（引用计数-1，归0时从内存释放）
ResMgr.Instance.UnloadAsset<GameObject>("Prefabs/Player", true);

// 清空所有缓存 + 卸载未使用资源
ResMgr.Instance.ClearDic(() => Debug.Log("资源清理完成"));
```

**引用计数规则**：
- 每次 `Load` / `LoadAsync` 引用计数 +1
- `UnloadAsset` 引用计数 -1
- 只有引用计数归 0 且 `isDel=true` 时才真正从内存卸载

---

### AudioMgr - 音频管理器

BGM + SFX 分离管理，SFX 使用对象池。

```csharp
// === BGM ===
AudioMgr.Instance.PlayBGM("Audio/BGM/MainTheme");
AudioMgr.Instance.StopBGM();
AudioMgr.Instance.PauseBGM();
AudioMgr.Instance.SetBGMVolume(0.8f);  // 0~1

// === 音效 ===
AudioMgr.Instance.PlaySFX("Audio/SFX/Explosion");

// 循环音效 + 获取引用
AudioMgr.Instance.PlaySFX("Audio/SFX/Engine", true, (source) =>
{
    // source 可用于后续停止
    AudioMgr.Instance.StopSFX(source);
});

// 音效音量
AudioMgr.Instance.SetSFXVolume(0.6f);

// 暂停/恢复所有音效
AudioMgr.Instance.PauseOrResumeSFX(false);  // 暂停
AudioMgr.Instance.PauseOrResumeSFX(true);   // 恢复

// 清除所有音效
AudioMgr.Instance.ClearSFX();
```

**依赖**：
- 需要 `Resources/Sound/SfxSource.prefab`（含 AudioSource 组件）
- SFX 使用 `PoolMgr` 做对象池管理，播放完毕自动回收

---

### UIMgr - UI 管理器

层级化 UI 管理 + 面板生命周期控制。

#### 前置准备

在 `Resources/UI/` 下准备：
1. `UICamera.prefab` - UI 专用相机
2. `Canvas.prefab` - Canvas，包含 4 个子节点：`Bottom`、`Middle`、`Top`、`System`
3. `EventSystem.prefab` - Unity EventSystem
4. 各面板预制体，命名与类名一致（如 `MainMenuPanel.prefab`）

#### 面板脚本编写

```csharp
public class MainMenuPanel : BasePanel
{
    // BasePanel 的 Awake 自动收集所有 UI 控件
    // 通过控件 GameObject 名称访问（自动跳过默认命名如 "Image"、"Text (TMP)" 等）

    public override void ShowMe()
    {
        // 面板显示时的逻辑（动画等）
    }

    public override void HideMe()
    {
        // 面板隐藏时的逻辑
    }

    // 自动绑定的按钮点击回调（按 GameObject 名称匹配）
    protected override void OnClickBtn(string btnName)
    {
        switch (btnName)
        {
            case "BtnStart":
                SceneMgr.Instance.LoadSceneAsync("GameScene");
                break;
            case "BtnSettings":
                UIMgr.Instance.ShowPanel<SettingsPanel>(E_UILayer.Top);
                break;
        }
    }

    // 自动绑定的 Slider 回调
    protected override void OnSliderValueChange(string sliderName, float value)
    {
        if (sliderName == "VolumeSlider")
            AudioMgr.Instance.SetBGMVolume(value);
    }

    // 手动获取控件
    private void SomeMethod()
    {
        var text = GetControl<Text>("ScoreText");
        text.text = "100";
    }
}
```

#### UIMgr 使用

```csharp
// 显示面板（异步加载，回调可选）
UIMgr.Instance.ShowPanel<MainMenuPanel>(E_UILayer.Middle);

// 显示面板并获取引用
UIMgr.Instance.ShowPanel<MainMenuPanel>(E_UILayer.Middle, (panel) =>
{
    panel.SetScore(100);
});

// 隐藏面板（不销毁，仅 SetActive(false)）
UIMgr.Instance.HidePanel<MainMenuPanel>();

// 隐藏面板并销毁
UIMgr.Instance.HidePanel<MainMenuPanel>(true);

// 获取已显示的面板引用
UIMgr.Instance.GetPanel<MainMenuPanel>((panel) =>
{
    panel.UpdateUI();
});

// 添加自定义事件监听（拖拽等）
UIMgr.AddCustomEventListener(someButton, EventTriggerType.Drag, (data) =>
{
    // 处理拖拽
});
```

**层级说明**：
| 层级 | 用途 |
|------|------|
| `E_UILayer.Bottom` | 底层UI（如背景、地图） |
| `E_UILayer.Middle` | 主要面板（默认层） |
| `E_UILayer.Top` | 弹窗、确认框 |
| `E_UILayer.System` | 系统级（如 Loading、Toast） |

---

### SceneMgr - 场景管理器

```csharp
// 同步加载
SceneMgr.Instance.LoadScene("MainMenu", () => Debug.Log("加载完成"));

// 异步加载（推荐）
SceneMgr.Instance.LoadSceneAsync("BattleScene", () =>
{
    Debug.Log("场景加载完成");
});

// 监听加载进度（通过事件中心）
EventCenter.Instance.AddEventListener<float>("SceneLoadProgress", (progress) =>
{
    loadingBar.value = progress;  // 0.0 ~ 1.0
});
```

---

### InputMgr - 输入管理器

事件驱动的输入系统，支持运行时改键。

```csharp
// 启用输入检测
InputMgr.Instance.SetEnabled(true);

// 绑定键盘按键
InputMgr.Instance.BindKey("Attack", KeyCode.J, InputInfo.E_InputType.Down);
InputMgr.Instance.BindKey("Jump", KeyCode.Space, InputInfo.E_InputType.Down);
InputMgr.Instance.BindKey("Skill1", KeyCode.Q, InputInfo.E_InputType.Down);

// 绑定鼠标
InputMgr.Instance.BindMouse("Fire", 0, InputInfo.E_InputType.Down);      // 左键按下
InputMgr.Instance.BindMouse("AimHold", 1, InputInfo.E_InputType.Always); // 右键持续

// 通过事件中心监听输入
EventCenter.Instance.AddEventListener("Attack", OnAttack);
EventCenter.Instance.AddEventListener("Jump", OnJump);

// 监听轴向输入（自动派发）
EventCenter.Instance.AddEventListener<float>("Input_Horizontal", OnHorizontal);
EventCenter.Instance.AddEventListener<float>("Input_Vertical", OnVertical);

// 解绑
InputMgr.Instance.Unbind("Attack");

// 禁用输入
InputMgr.Instance.SetEnabled(false);
```

**输入类型**：
| 类型 | 说明 |
|------|------|
| `E_InputType.Down` | 按下瞬间触发一次 |
| `E_InputType.Up` | 抬起瞬间触发一次 |
| `E_InputType.Always` | 按住期间每帧触发 |

---

### TimerMgr - 计时器管理器

支持多个独立计时器，可暂停/恢复/重置。

```csharp
// 创建计时器：5秒后触发，每1秒间隔回调
int timerId = TimerMgr.Instance.CreateTimer(
    isRealTime: false,       // false=受TimeScale影响, true=不受
    durationMs: 5000,        // 总时长5秒
    onComplete: OnTimeout,   // 完成回调
    intervalMs: 1000,        // 每1秒触发一次间隔回调
    onInterval: OnTick       // 间隔回调
);

// 仅完成回调（无间隔回调）
int timerId = TimerMgr.Instance.CreateTimer(false, 3000, () =>
{
    Debug.Log("3秒到了！");
});

// 控制计时器
TimerMgr.Instance.PauseTimer(timerId);
TimerMgr.Instance.ResumeTimer(timerId);
TimerMgr.Instance.ResetTimer(timerId);   // 重置为初始时间
TimerMgr.Instance.RemoveTimer(timerId);  // 移除
```

**注意**：计时器精度约为 100ms（内部以 0.1s 为轮询间隔）。

---

### Util - 工具类

```csharp
// 文本工具
string result = TextUtil.SplitAndJoin("hello_world", '_', '-');  // "hello-world"
```

---

## 最佳实践

1. **场景切换清理**：切换场景前调用 `EventCenter.Instance.Clear()` 和 `PoolMgr.Instance.ClearPool()`
2. **UI 面板命名**：预制体名必须与脚本类名完全一致
3. **资源路径**：所有路径相对于 `Resources/` 目录，不含扩展名
4. **内存管理**：大型资源用完后调用 `ResMgr.Instance.UnloadAsset<T>(path, true)` 释放
5. **输入管理**：暂停菜单时调用 `InputMgr.Instance.SetEnabled(false)` 禁用游戏输入
