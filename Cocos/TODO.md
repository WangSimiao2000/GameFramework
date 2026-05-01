# Cocos Creator 框架版本 - 开发计划

## 状态：待实现

Cocos Creator 3.8.x 版本的等价框架实现，使用 TypeScript 编写。

> **注意**：Cocos Dashboard 目前仅支持 Windows 和 macOS，不支持 Linux。需要在 Windows/Mac 上创建 Cocos Creator 项目后再进行开发。

---

## 环境准备

1. 在 Windows 或 macOS 上安装 [Cocos Dashboard](https://www.cocos.com/en/creator-download)
2. 通过 Dashboard 安装 Cocos Creator 3.8.x
3. 在 Dashboard 中新建空项目，选择 2D 或 3D 模板
4. 将项目放置在本仓库的 `Cocos/` 目录下

---

## 模块计划

| 模块 | 文件 | 对应 Unity/Godot | 说明 |
|------|------|-----------------|------|
| **EventCenter** | `EventCenter.ts` | EventCenter | 全局事件系统，字符串 key + 泛型回调 |
| **PoolMgr** | `PoolMgr.ts` | PoolMgr | 节点对象池 + 数据结构池 |
| **ResMgr** | `ResMgr.ts` | ResMgr | 资源加载（引用计数 + 异步） |
| **AudioMgr** | `AudioMgr.ts` | AudioMgr | BGM + SFX 管理 |
| **UIMgr** | `UIMgr.ts` | UIMgr | UI 层级管理 + 面板生命周期 |
| **SceneMgr** | `SceneMgr.ts` | SceneMgr | 场景切换（同步/异步 + 进度） |
| **InputMgr** | `InputMgr.ts` | InputMgr | 输入管理（事件驱动） |
| **TimerMgr** | `TimerMgr.ts` | TimerMgr | 计时器（间隔 + 完成回调） |
| **Util** | `TextUtil.ts` 等 | Util | 工具类 |

---

## 技术要点

- Cocos Creator 使用 **TypeScript** 作为主力脚本语言
- 组件系统基于 `cc.Component`，类似 Unity 的 MonoBehaviour
- 单例模式可通过 `director.getScene()` 持久节点或静态属性实现
- 资源加载使用 `resources.load()` / `assetManager`
- UI 系统基于 `cc.Canvas` + `cc.Widget`
- 场景切换使用 `director.loadScene()`

---

## 目录结构（规划）

```
Cocos/
├── assets/
│   ├── scripts/
│   │   ├── framework/
│   │   │   ├── EventCenter.ts
│   │   │   ├── PoolMgr.ts
│   │   │   ├── ResMgr.ts
│   │   │   ├── AudioMgr.ts
│   │   │   ├── UIMgr.ts
│   │   │   ├── SceneMgr.ts
│   │   │   ├── InputMgr.ts
│   │   │   ├── TimerMgr.ts
│   │   │   └── util/
│   │   │       └── TextUtil.ts
│   │   └── base/
│   │       └── BasePanel.ts
│   └── resources/
│       ├── ui/
│       ├── audio/
│       └── prefabs/
├── settings/
├── tsconfig.json
└── package.json
```
