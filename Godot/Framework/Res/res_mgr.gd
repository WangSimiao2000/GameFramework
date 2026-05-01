extends Node

## 资源管理器 - 同步/异步加载 + 引用计数
## 添加到AutoLoad: Project Settings > AutoLoad > res_mgr.gd (名称: ResMgr)

var _res_dic: Dictionary = {}  # path -> { "resource": Resource, "ref_count": int }


func load_res(path: String) -> Resource:
	if _res_dic.has(path):
		var entry := _res_dic[path] as Dictionary
		entry["ref_count"] += 1
		return entry["resource"] as Resource

	var res := load(path)
	if res:
		_res_dic[path] = { "resource": res, "ref_count": 1 }
	return res


func load_res_async(path: String, callback: Callable) -> void:
	if _res_dic.has(path):
		var entry := _res_dic[path] as Dictionary
		entry["ref_count"] += 1
		callback.call(entry["resource"])
		return

	ResourceLoader.load_threaded_request(path)
	_res_dic[path] = { "resource": null, "ref_count": 1 }
	_start_async_poll(path, callback)


func _start_async_poll(path: String, callback: Callable) -> void:
	while true:
		var status := ResourceLoader.load_threaded_get_status(path)
		if status == ResourceLoader.THREAD_LOAD_LOADED:
			var res := ResourceLoader.load_threaded_get(path)
			var entry := _res_dic[path] as Dictionary
			entry["resource"] = res
			callback.call(res)
			return
		elif status == ResourceLoader.THREAD_LOAD_FAILED:
			push_error("[ResMgr] Failed to load: " + path)
			_res_dic.erase(path)
			return
		await get_tree().process_frame


func unload_res(path: String) -> void:
	if not _res_dic.has(path):
		return
	var entry := _res_dic[path] as Dictionary
	entry["ref_count"] -= 1
	if entry["ref_count"] <= 0:
		_res_dic.erase(path)


func clear() -> void:
	_res_dic.clear()
