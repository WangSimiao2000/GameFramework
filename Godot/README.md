# Godot 框架使用文档

基于唐老师 Unity 基础小框架课程的 **Godot 4.x 等价实现**。使用 GDScript 编写，利用 Godot 的 AutoLoad 机制实现全局单例。

---

## 目录结构

```
Godot/Framework/
├── Singleton/       单例基类（AutoLoad）
├── EventCenter/     全局事件系统
├── Pool/            对象池管理器
├── Res/             资源管理器
├── Audio/           音频管理器
├── UI/              UI管理器
├── Scene/           场景管理器
├── Input/           输入管理器
├── Timer/           计时器管理器
└── Util/            工具类（TextUtil, MathUtil）
```

---

## 快速开始

### 1. 导入框架

将 `Godot/Framework/` 文件夹拷贝到你的 Godot 项目根目录下。

### 2. 配置 AutoLoad

在 **Project Settings > AutoLoad** 中依次添加以下脚本：

| 名称 | 路径 |
|------|------|
| EventCenter | `res://Framework/EventCenter/event_center.gd` |
| PoolMgr | `res://Framework/Pool/pool_mgr.gd` |
| ResMgr | `res://Framework/Res/res_mgr.gd` |
| AudioMgr | `res://Framework/Audio/audio_mgr.gd` |
| UIMgr | `res://Framework/UI/ui_mgr.gd` |
| SceneMgr | `res://Framework/Scene/scene_mgr.gd` |
| InputMgr | `res://Framework/Input/input_mgr.gd` |
| TimerMgr | `res://Framework/Timer/timer_mgr.gd` |

### 3. 音频总线配置（可选）

AudioMgr 使用了 `BGM` 和 `SFX` 两个音频总线。在 **Project Settings > Audio > Buses** 中添加：
- `BGM` 总线
- `SFX` 总线

如果不配置，默认会使用 `Master` 总线。

---

## 模块详解

### Singleton - 单例模式

Godot 使用 **AutoLoad** 机制天然实现单例：
- 全局唯一实例
- 跨场景持久化（不随场景切换销毁）
- 通过名称全局访问

```gdscript
# 不需要任何特殊代码，AutoLoad 注册后即可全局访问：
EventCenter.add_listener("test", _on_test)
PoolMgr.get_obj("res://scenes/bullet.tscn")
```

> **与 Unity 的区别**：Unity 需要三种不同的单例基类，Godot 只需要把脚本加到 AutoLoad 即可，无需继承特殊基类。

---

### EventCenter - 全局事件系统

基于 `Callable` + 字符串 key 的全局事件总线。

```gdscript
# === 监听事件 ===
EventCenter.add_listener("player_died", _on_player_died)

# === 触发事件（带参数） ===
EventCenter.trigger("player_died", [player_id, killer_name])

# === 触发事件（无参数） ===
EventCenter.trigger("game_paused")

# === 移除监听 ===
EventCenter.remove_listener("player_died", _on_player_died)

# === 清理 ===
EventCenter.clear()                  # 清除所有事件
EventCenter.clear("player_died")     # 清除指定事件


# 回调函数定义
func _on_player_died(player_id: int, killer_name: String) -> void:
    print("玩家 %d 被 %s 击杀" % [player_id, killer_name])
```

**与 Unity 版本的区别**：
- Unity 使用泛型 `EventInfo<T>`，Godot 使用 `Array` 传递任意数量参数
- Godot 的 `Callable` 自带有效性检查（`is_valid()`），对象销毁后不会触发野回调

**注意事项**：
- 场景切换时建议调用 `EventCenter.clear()` 防止已销毁节点的回调残留
- 参数通过 `Array` 传递，回调函数的参数数量需与 `trigger` 传入的数组长度匹配

---

### PoolMgr - 对象池管理器

Node 对象池，支持上限复用。

```gdscript
# === 获取对象 ===
# 从池中取出或实例化新对象，自动加入当前场景
var bullet: Node = PoolMgr.get_obj("res://scenes/bullet.tscn")

# === 回收对象 ===
# 从场景移除，放入池中隐藏
PoolMgr.push_obj(bullet)

# === 清空所有池 ===
PoolMgr.clear_pool()
```

**上限复用机制**：
- 默认每个池上限 `max_per_pool = 50`
- 超出上限时，复用最早被取出的对象（不会无限创建）
- 可修改：`PoolMgr.max_per_pool = 100`

**对象生命周期**：
| 状态 | visible | process | physics_process | 父节点 |
|------|---------|---------|-----------------|--------|
| 活跃 | true | true | true | 当前场景 |
| 回收 | false | false | false | PoolRoot |

---

### ResMgr - 资源管理器

同步/异步加载 + 引用计数。

```gdscript
# === 同步加载 ===
var texture: Resource = ResMgr.load_res("res://textures/icon.png")

# === 异步加载 ===
ResMgr.load_res_async("res://scenes/boss.tscn", func(res: Resource):
    var boss = res.instantiate()
    add_child(boss)
)

# === 卸载资源（引用计数-1，归0时从字典移除） ===
ResMgr.unload_res("res://textures/icon.png")

# === 清空所有缓存 ===
ResMgr.clear()
```

**引用计数规则**：
- 每次 `load_res` / `load_res_async` 引用计数 +1
- `unload_res` 引用计数 -1，归 0 时从缓存字典中移除
- Godot 本身有引用计数 GC，从字典移除后如果无其他引用会自动释放

**异步加载原理**：使用 `ResourceLoader.load_threaded_request()` + 逐帧轮询状态。

---

### AudioMgr - 音频管理器

BGM + SFX 分离管理。

```gdscript
# === BGM ===
AudioMgr.play_bgm("res://audio/bgm/main_theme.ogg")
AudioMgr.stop_bgm()
AudioMgr.pause_bgm()
AudioMgr.resume_bgm()
AudioMgr.set_bgm_volume(0.8)  # 0.0 ~ 1.0 线性值

# === 音效 ===
AudioMgr.play_sfx("res://audio/sfx/explosion.wav")

# 循环音效 + 获取引用
var sfx_player: AudioStreamPlayer = AudioMgr.play_sfx("res://audio/sfx/engine.ogg", true)
# 稍后停止
AudioMgr.stop_sfx(sfx_player)

# 音效音量
AudioMgr.set_sfx_volume(0.6)

# 清除所有音效
AudioMgr.clear_sfx()
```

**特点**：
- 非循环音效播放完毕自动销毁（通过 `finished` 信号）
- 音量使用线性值（0~1），内部转换为 dB
- 使用独立的 `BGM` 和 `SFX` 音频总线

---

### UIMgr - UI 管理器

基于 CanvasLayer 的层级化 UI 管理。

#### 层级结构

UIMgr 初始化时自动创建 4 个层级 Control 节点：

```
UIMgr (CanvasLayer)
├── Bottom    (底层：背景、地图)
├── Middle    (主面板，默认层)
├── Top       (弹窗、确认框)
└── System    (Loading、Toast)
```

#### 面板脚本编写

```gdscript
# my_panel.gd
class_name MyPanel
extends BasePanel

func show_me() -> void:
    visible = true
    # 播放显示动画等

func hide_me() -> void:
    visible = false
    # 播放隐藏动画等

func _ready() -> void:
    # 通过路径获取控件
    var btn := get_control("VBoxContainer/StartButton") as Button
    btn.pressed.connect(_on_start_pressed)

func _on_start_pressed() -> void:
    SceneMgr.load_scene_async("res://scenes/battle.tscn")
```

#### UIMgr 使用

```gdscript
# 显示面板
var panel: Control = UIMgr.show_panel("res://ui/main_menu.tscn", UIMgr.UILayer.MIDDLE)

# 隐藏面板（不销毁）
UIMgr.hide_panel("main_menu")

# 隐藏面板并销毁
UIMgr.hide_panel("main_menu", true)

# 获取已显示的面板引用
var panel: Control = UIMgr.get_panel("main_menu")
if panel:
    panel.update_score(100)

# 清除所有面板
UIMgr.clear_all()
```

**面板命名规则**：`panel_name` 取自场景文件名（不含扩展名）。如 `res://ui/main_menu.tscn` 的 `panel_name` 为 `main_menu`。

---

### SceneMgr - 场景管理器

同步/异步场景切换 + 进度信号。

```gdscript
# === 同步加载 ===
SceneMgr.load_scene("res://scenes/main_menu.tscn")

# === 异步加载（推荐） ===
SceneMgr.load_scene_async("res://scenes/battle.tscn")

# === 监听加载进度 ===
SceneMgr.scene_load_progress.connect(func(progress: float):
    progress_bar.value = progress  # 0.0 ~ 1.0
)

# === 监听加载完成 ===
SceneMgr.scene_loaded.connect(func():
    print("场景加载完成")
)
```

**信号说明**：
| 信号 | 参数 | 说明 |
|------|------|------|
| `scene_load_progress` | `progress: float` | 加载进度 0.0~1.0 |
| `scene_loaded` | 无 | 场景加载完成 |

---

### InputMgr - 输入管理器

基于 Godot InputMap 的事件驱动输入系统。

#### 前置：配置 InputMap

在 **Project Settings > Input Map** 中添加 Action：
- `move_left`、`move_right`、`move_up`、`move_down`（轴向移动）
- 自定义 action（如 `skill_1_action`、`attack_action` 等）

#### 使用

```gdscript
# 启用输入检测
InputMgr.set_enabled(true)

# 绑定 action 到事件名
InputMgr.bind_action("attack", "attack_action", "just_pressed")
InputMgr.bind_action("skill1", "skill_1_action", "just_pressed")
InputMgr.bind_action("sprint", "sprint_action", "pressed")  # 持续按住

# 通过事件中心监听
EventCenter.add_listener("attack", _on_attack)
EventCenter.add_listener("skill1", _on_skill1)

# 监听轴向输入（自动派发）
EventCenter.add_listener("Input_Horizontal", _on_horizontal)
EventCenter.add_listener("Input_Vertical", _on_vertical)

# 解绑
InputMgr.unbind("attack")

# 禁用
InputMgr.set_enabled(false)


# 回调
func _on_attack() -> void:
    player.attack()

func _on_horizontal(value: float) -> void:
    player.velocity.x = value * speed
```

**检测类型**：
| 类型字符串 | 对应 API | 说明 |
|-----------|---------|------|
| `"just_pressed"` | `Input.is_action_just_pressed()` | 按下瞬间触发一次 |
| `"just_released"` | `Input.is_action_just_released()` | 抬起瞬间触发一次 |
| `"pressed"` | `Input.is_action_pressed()` | 按住期间每帧触发 |

**轴向输入**：自动读取 `move_left`/`move_right` 和 `move_up`/`move_down`，通过事件中心派发 `Input_Horizontal` 和 `Input_Vertical`（值范围 -1.0 ~ 1.0）。

---

### TimerMgr - 计时器管理器

支持多个独立计时器，精度约为一帧。

```gdscript
# 创建计时器：5秒后触发，每1秒间隔回调
var timer_id: int = TimerMgr.create_timer(
    5000,            # 总时长(毫秒)
    _on_timeout,     # 完成回调
    1000,            # 间隔时间(毫秒)
    _on_tick          # 间隔回调
)

# 仅完成回调
var timer_id: int = TimerMgr.create_timer(3000, func():
    print("3秒到了！")
)

# 控制
TimerMgr.pause_timer(timer_id)
TimerMgr.resume_timer(timer_id)
TimerMgr.reset_timer(timer_id)    # 重置为初始时间
TimerMgr.remove_timer(timer_id)   # 移除
```

**参数说明**：
```gdscript
func create_timer(
    duration_ms: int,                    # 总时长(毫秒)
    on_complete: Callable,               # 完成回调(必填)
    interval_ms: int = 0,                # 间隔回调时间(0=不需要)
    on_interval: Callable = Callable(),  # 间隔回调
    use_real_time: bool = false          # 是否使用真实时间(暂未区分)
) -> int                                 # 返回计时器ID
```

**注意**：计时器精度取决于帧率。60fps 时精度约 16ms。

---

### Util - 工具类

#### TextUtil - 文本工具

```gdscript
# 字符串分割
var parts: PackedStringArray = TextUtil.split_str("a;b;c", ";")  # ["a", "b", "c"]

# 字符串分割为整数数组
var nums: PackedInt32Array = TextUtil.split_str_to_int("1;2;3", ";")  # [1, 2, 3]

# 数字补零
var s: String = TextUtil.get_num_str(7, 3)  # "007"

# 秒数转时分秒
TextUtil.second_to_hms(3661)               # "1h1m1s"
TextUtil.second_to_hms(3661, true, true)   # "01:01:01"
TextUtil.second_to_colon_format(125)       # "02:05"

# 大数字格式化
TextUtil.big_number_to_string(123456789)  # "1亿2千万"
TextUtil.big_number_to_string(56789)       # "5万6千"
```

#### MathUtil - 数学工具

```gdscript
# XZ平面距离（忽略Y轴，适用于3D俯视角）
var dist: float = MathUtil.get_distance_xz(pos_a, pos_b)

# XZ平面距离判断
var in_range: bool = MathUtil.check_distance_xz(pos_a, pos_b, 10.0)

# XY平面距离（忽略Z轴，适用于2D/侧视角）
var dist: float = MathUtil.get_distance_xy(pos_a, pos_b)

# 扇形范围检测（XZ平面）
# 判断 target 是否在以 origin 为原点、forward 为前方、半径 radius、张角 angle_deg 的扇形内
var in_sector: bool = MathUtil.is_in_sector_xz(
    origin, forward, target, 
    radius,     # 扇形半径
    angle_deg   # 扇形总张角(度)
)

# 判断世界坐标是否在屏幕外
var off_screen: bool = MathUtil.is_world_pos_off_screen(camera, world_pos)
```

---

## 与 Unity 版本的对应关系

| Unity | Godot | 差异说明 |
|-------|-------|---------|
| `BaseManager<T>` | AutoLoad | Godot 不需要反射，AutoLoad 自动单例 |
| `SingletonMono<T>` | AutoLoad | 同上 |
| `SingletonAutoMono<T>` | AutoLoad | 同上 |
| `MonoMgr` | 不需要 | Godot 所有 Node 天然有 `_process` |
| `UnityAction<T>` | `Callable` | Godot 的 Callable 更灵活 |
| `Resources.Load()` | `load()` / `ResourceLoader` | 路径格式不同（`res://` 前缀） |
| `EventTrigger<T>(name, T)` | `trigger(name, Array)` | Godot 用 Array 传多参数 |
| `SceneManager` | `SceneTree` | API 不同但逻辑等价 |
| `AudioSource` | `AudioStreamPlayer` | Godot 用 Bus 替代 Mixer |
| `Canvas` 层级 | `CanvasLayer` | 层级管理方式不同 |
| `InputManager` + `KeyCode` | `InputMap` + Action | Godot 推荐用 Action 抽象 |

---

## 最佳实践

1. **场景切换清理**：切换场景前调用 `EventCenter.clear()` 和 `PoolMgr.clear_pool()`
2. **资源路径**：始终使用 `res://` 前缀的完整路径
3. **面板场景**：面板根节点必须是 Control 类型，脚本继承 `BasePanel`
4. **InputMap 配置**：先在 Project Settings 中定义 Action，再用 `InputMgr.bind_action()` 绑定
5. **音频总线**：建议创建独立的 BGM 和 SFX 总线，方便分别控制音量
6. **对象池回收**：确保回收时对象状态已重置（位置、动画等），避免下次取出时残留上一次状态
