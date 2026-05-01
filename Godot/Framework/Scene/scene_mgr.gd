class_name SceneMgr
extends Node

## 场景管理器 - 同步/异步场景切换
## 添加到AutoLoad: Project Settings > AutoLoad > scene_mgr.gd (名称: SceneMgr)

signal scene_load_progress(progress: float)
signal scene_loaded()


func load_scene(path: String) -> void:
	get_tree().change_scene_to_file(path)
	scene_loaded.emit()


func load_scene_async(path: String) -> void:
	ResourceLoader.load_threaded_request(path)
	_poll_scene_load(path)


func _poll_scene_load(path: String) -> void:
	while true:
		var progress_array: Array = []
		var status := ResourceLoader.load_threaded_get_status(path, progress_array)

		if status == ResourceLoader.THREAD_LOAD_IN_PROGRESS:
			scene_load_progress.emit(progress_array[0] if progress_array.size() > 0 else 0.0)
			await get_tree().process_frame

		elif status == ResourceLoader.THREAD_LOAD_LOADED:
			scene_load_progress.emit(1.0)
			var packed := ResourceLoader.load_threaded_get(path) as PackedScene
			get_tree().change_scene_to_packed(packed)
			scene_loaded.emit()
			return

		else:
			push_error("[SceneMgr] Failed to load scene: " + path)
			return
