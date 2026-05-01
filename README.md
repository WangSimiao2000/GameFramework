# 游戏通用框架 (Game Framework)

基于**唐老师**的 [Unity基础小框架课程](https://www.yxtown.com/goods/show/32?targetId=49&preview=0) 提炼的**通用游戏框架**，提供 Unity 和 Godot 两个版本。

> 原始框架设计与教学来自唐老师，本仓库在其基础上进行了重构精简，并新增了 Godot 等价实现。

---

## 架构总览

```
┌─────────────────────────────────────────────────┐
│                  游戏业务层                       │
├─────────────────────────────────────────────────┤
│  UI管理  │  场景管理  │  音频管理  │  输入管理   │
├─────────────────────────────────────────────────┤
│   资源管理  │  对象池  │  计时器  │  事件中心    │
├─────────────────────────────────────────────────┤
│     单例基类  │  Mono生命周期  │  工具类        │
└─────────────────────────────────────────────────┘
```

## 模块说明

| 模块 | 功能 | Unity | Godot |
|------|------|-------|-------|
| **Singleton** | 单例模式基类(3种) | `BaseManager<T>`, `SingletonMono<T>`, `SingletonAutoMono<T>` | AutoLoad 机制 |
| **MonoMgr** | 为非Mono类提供Update/协程 | `MonoMgr` | Godot不需要(所有Node均有_process) |
| **EventCenter** | 全局事件系统(观察者模式) | 泛型委托 + 字符串key | Callable + 字符串key |
| **PoolMgr** | 对象池(GameObject + 数据结构) | Stack/Queue + 上限复用 | Array + 上限复用 |
| **ResMgr** | 资源加载(引用计数+异步) | Resources API | ResourceLoader |
| **AudioMgr** | BGM + 音效(池化) | AudioSource + 对象池 | AudioStreamPlayer |
| **UIMgr** | UI层级管理 + 面板生命周期 | Canvas层级(Bottom/Middle/Top/System) | CanvasLayer层级 |
| **SceneMgr** | 场景切换(同步/异步+进度) | SceneManager | SceneTree + ResourceLoader |
| **InputMgr** | 输入管理(可改键+事件驱动) | Input + EventCenter派发 | InputMap + EventCenter派发 |
| **TimerMgr** | 计时器(间隔回调+完成回调) | 协程轮询 | _process 轮询 |
| **Util** | 文本/数学/加密工具 | 静态类 | 静态函数(class_name) |

---

## Unity 版本使用指南

### 目录结构
```
Unity/Framework/
├── Singleton/       BaseManager.cs, SingletonMono.cs, SingletonAutoMono.cs
├── Mono/            MonoMgr.cs
├── EventCenter/     EventCenter.cs
├── Pool/            PoolMgr.cs, PoolObj.cs
├── Res/             ResMgr.cs
├── Audio/           AudioMgr.cs
├── UI/              UIMgr.cs, BasePanel.cs
├── Scene/           SceneMgr.cs
├── Input/           InputMgr.cs
├── Timer/           TimerMgr.cs
└── Util/            TextUtil.cs
```

### 快速开始
```csharp
// 事件系统
EventCenter.Instance.AddEventListener<int>("PlayerDied", OnPlayerDied);
EventCenter.Instance.EventTrigger("PlayerDied", playerID);

// 对象池
GameObject bullet = PoolMgr.Instance.GetObj("Prefabs/Bullet");
PoolMgr.Instance.PushObj(bullet);

// UI
UIMgr.Instance.ShowPanel<MainMenuPanel>(E_UILayer.Middle);
UIMgr.Instance.HidePanel<MainMenuPanel>(isDestroy: false);

// 音频
AudioMgr.Instance.PlayBGM("Audio/BGM/MainTheme");
AudioMgr.Instance.PlaySFX("Audio/SFX/Explosion");

// 场景
SceneMgr.Instance.LoadSceneAsync("BattleScene", () => Debug.Log("Loaded!"));

// 输入
InputMgr.Instance.BindKey("Skill1", KeyCode.Q, InputInfo.E_InputType.Down);
InputMgr.Instance.SetEnabled(true);
EventCenter.Instance.AddEventListener("Skill1", OnSkill1);

// 计时器
int id = TimerMgr.Instance.CreateTimer(false, 5000, OnTimeout, 1000, OnTick);
TimerMgr.Instance.PauseTimer(id);
```

### UI面板约定
1. `Resources/UI/` 下放 UICamera、Canvas(含Bottom/Middle/Top/System子节点)、EventSystem 预制体
2. 面板预制体命名与类名一致，放在 `Resources/UI/` 下
3. 面板脚本继承 `BasePanel`，实现 `ShowMe()` 和 `HideMe()`

---

## Godot 版本使用指南

### 目录结构
```
Godot/Framework/
├── Singleton/       singleton.gd
├── EventCenter/     event_center.gd
├── Pool/            pool_mgr.gd
├── Res/             res_mgr.gd
├── Audio/           audio_mgr.gd
├── UI/              ui_mgr.gd, base_panel.gd
├── Scene/           scene_mgr.gd
├── Input/           input_mgr.gd
├── Timer/           timer_mgr.gd
└── Util/            text_util.gd, math_util.gd
```

### AutoLoad 配置
在 Project Settings > AutoLoad 中添加:
| 名称 | 路径 |
|------|------|
| EventCenter | res://Framework/EventCenter/event_center.gd |
| PoolMgr | res://Framework/Pool/pool_mgr.gd |
| ResMgr | res://Framework/Res/res_mgr.gd |
| AudioMgr | res://Framework/Audio/audio_mgr.gd |
| UIMgr | res://Framework/UI/ui_mgr.gd |
| SceneMgr | res://Framework/Scene/scene_mgr.gd |
| InputMgr | res://Framework/Input/input_mgr.gd |
| TimerMgr | res://Framework/Timer/timer_mgr.gd |

### 快速开始
```gdscript
# 事件系统
EventCenter.add_listener("player_died", _on_player_died)
EventCenter.trigger("player_died", [player_id])

# 对象池
var bullet = PoolMgr.get_obj("res://scenes/bullet.tscn")
PoolMgr.push_obj(bullet)

# UI
var panel = UIMgr.show_panel("res://ui/main_menu.tscn", UIMgr.UILayer.MIDDLE)
UIMgr.hide_panel("main_menu", true)  # destroy

# 音频
AudioMgr.play_bgm("res://audio/bgm/main_theme.ogg")
AudioMgr.play_sfx("res://audio/sfx/explosion.wav")

# 场景
SceneMgr.scene_load_progress.connect(_on_progress)
SceneMgr.load_scene_async("res://scenes/battle.tscn")

# 输入 (需先在 Project Settings > Input Map 中定义 action)
InputMgr.bind_action("skill1", "skill_1_action", "just_pressed")
InputMgr.set_enabled(true)
EventCenter.add_listener("skill1", _on_skill1)

# 计时器
var id = TimerMgr.create_timer(5000, _on_timeout, 1000, _on_tick)
TimerMgr.pause_timer(id)
```

### UI面板约定
1. 面板场景继承 `base_panel.gd`
2. 实现 `show_me()` 和 `hide_me()` 方法
3. 面板场景文件名即为 panel_name

---

## 设计原则

1. **低耦合**: 模块间通过事件中心通信，不直接引用
2. **单例全局访问**: 管理器通过单例访问，减少依赖注入复杂度
3. **池化优先**: GameObject/音效均通过对象池管理，减少GC
4. **异步友好**: 资源加载、场景切换均提供异步+回调模式
5. **引用计数**: 资源管理器追踪引用，避免重复加载和内存泄漏
6. **可改键**: 输入系统支持运行时重新绑定按键

---

## 致谢

本框架基于**唐老师**的 Unity 基础小框架课程设计，原课程链接：

🔗 [https://www.yxtown.com/goods/show/32?targetId=49&preview=0](https://www.yxtown.com/goods/show/32?targetId=49&preview=0)

附带的 `Unity基础小框架.xmind` 为原课程的思维导图总结。
