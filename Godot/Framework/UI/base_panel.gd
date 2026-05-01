class_name BasePanel
extends Control

## UI面板基类 - 所有UI面板继承此类
## 子类重写 show_me() 和 hide_me() 实现自定义显示/隐藏逻辑


func show_me() -> void:
	visible = true


func hide_me() -> void:
	visible = false


func get_control(path: String) -> Control:
	return get_node_or_null(path) as Control
