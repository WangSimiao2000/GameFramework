extends Node

## 全局事件中心 - 观察者模式
## 添加到AutoLoad: Project Settings > AutoLoad > event_center.gd (名称: EventCenter)

var _event_dic: Dictionary = {}


func add_listener(event_name: String, callback: Callable) -> void:
	if not _event_dic.has(event_name):
		_event_dic[event_name] = []
	_event_dic[event_name].append(callback)


func remove_listener(event_name: String, callback: Callable) -> void:
	if _event_dic.has(event_name):
		_event_dic[event_name].erase(callback)


func trigger(event_name: String, args: Array = []) -> void:
	if not _event_dic.has(event_name):
		return
	var listeners := _event_dic[event_name] as Array
	for callback: Callable in listeners:
		if callback.is_valid():
			callback.callv(args)


func clear(event_name: String = "") -> void:
	if event_name == "":
		_event_dic.clear()
	elif _event_dic.has(event_name):
		_event_dic.erase(event_name)
