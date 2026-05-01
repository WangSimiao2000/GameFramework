extends CanvasLayer

## UI管理器 - 层级管理 + 面板生命周期
## 添加到AutoLoad: Project Settings > AutoLoad > ui_mgr.gd (名称: UIMgr)
## 需要在场景中创建对应层级节点

enum UILayer { BOTTOM, MIDDLE, TOP, SYSTEM }

var _panel_dic: Dictionary = {}  # panel_name -> Control
var _layers: Dictionary = {}


func _ready() -> void:
	_setup_layers()


func _setup_layers() -> void:
	for layer_name in ["Bottom", "Middle", "Top", "System"]:
		var container := Control.new()
		container.name = layer_name
		container.set_anchors_preset(Control.PRESET_FULL_RECT)
		container.mouse_filter = Control.MOUSE_FILTER_IGNORE
		add_child(container)
	_layers[UILayer.BOTTOM] = get_node("Bottom")
	_layers[UILayer.MIDDLE] = get_node("Middle")
	_layers[UILayer.TOP] = get_node("Top")
	_layers[UILayer.SYSTEM] = get_node("System")


func get_ui_layer(layer: UILayer) -> Control:
	return _layers.get(layer, _layers[UILayer.MIDDLE])


func show_panel(scene_path: String, layer: UILayer = UILayer.MIDDLE) -> Control:
	var panel_name := scene_path.get_file().get_basename()

	if _panel_dic.has(panel_name):
		var panel := _panel_dic[panel_name] as Control
		panel.visible = true
		if panel.has_method("show_me"):
			panel.show_me()
		return panel

	var packed := load(scene_path) as PackedScene
	if not packed:
		push_error("[UIMgr] Cannot load panel: " + scene_path)
		return null

	var panel := packed.instantiate() as Control
	get_ui_layer(layer).add_child(panel)
	_panel_dic[panel_name] = panel

	if panel.has_method("show_me"):
		panel.show_me()

	return panel


func hide_panel(panel_name: String, destroy: bool = false) -> void:
	if not _panel_dic.has(panel_name):
		return

	var panel := _panel_dic[panel_name] as Control
	if panel.has_method("hide_me"):
		panel.hide_me()

	if destroy:
		panel.queue_free()
		_panel_dic.erase(panel_name)
	else:
		panel.visible = false


func get_panel(panel_name: String) -> Control:
	return _panel_dic.get(panel_name, null) as Control


func clear_all() -> void:
	for panel_name in _panel_dic:
		(_panel_dic[panel_name] as Control).queue_free()
	_panel_dic.clear()
