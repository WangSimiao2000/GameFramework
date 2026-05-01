class_name InputMgr
extends Node

## 输入管理器 - 可配置按键绑定 + 事件驱动
## 添加到AutoLoad: Project Settings > AutoLoad > input_mgr.gd (名称: InputMgr)
## 依赖: EventCenter AutoLoad

var _bindings: Dictionary = {}  # event_name -> { "action": String, "type": String }
var _enabled: bool = false


func set_enabled(enabled: bool) -> void:
	_enabled = enabled
	set_process(enabled)


func bind_action(event_name: String, action: String, type: String = "just_pressed") -> void:
	_bindings[event_name] = { "action": action, "type": type }


func unbind(event_name: String) -> void:
	_bindings.erase(event_name)


func _process(_delta: float) -> void:
	if not _enabled:
		return

	for event_name in _bindings:
		var binding: Dictionary = _bindings[event_name]
		var action: String = binding["action"]
		var type: String = binding["type"]
		var triggered := false

		match type:
			"just_pressed":
				triggered = Input.is_action_just_pressed(action)
			"just_released":
				triggered = Input.is_action_just_released(action)
			"pressed":
				triggered = Input.is_action_pressed(action)

		if triggered:
			EventCenter.trigger(event_name)

	# 轴向输入
	var h := Input.get_axis("move_left", "move_right")
	var v := Input.get_axis("move_up", "move_down")
	if h != 0.0:
		EventCenter.trigger("Input_Horizontal", [h])
	if v != 0.0:
		EventCenter.trigger("Input_Vertical", [v])
