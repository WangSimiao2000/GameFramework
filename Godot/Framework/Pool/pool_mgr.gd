extends Node

## 对象池管理器
## 添加到AutoLoad: Project Settings > AutoLoad > pool_mgr.gd (名称: PoolMgr)

var _pool_dic: Dictionary = {}  # name -> Array[Node]
var _used_dic: Dictionary = {}  # name -> Array[Node]
var _pool_root: Node
var max_per_pool: int = 50


func _ready() -> void:
	_pool_root = Node.new()
	_pool_root.name = "PoolRoot"
	add_child(_pool_root)


func get_obj(scene_path: String) -> Node:
	var pool_name := scene_path.get_file().get_basename()

	if _pool_dic.has(pool_name) and _pool_dic[pool_name].size() > 0:
		var obj := _pool_dic[pool_name].pop_back() as Node
		_used_dic[pool_name].append(obj)
		if obj.get_parent() == _pool_root:
			_pool_root.remove_child(obj)
		get_tree().current_scene.add_child(obj)
		if obj is Node2D:
			obj.visible = true
		elif obj is Node3D:
			obj.visible = true
		obj.set_process(true)
		obj.set_physics_process(true)
		return obj

	# 使用数超限时复用最早的
	if _used_dic.has(pool_name) and _used_dic[pool_name].size() >= max_per_pool:
		var obj := _used_dic[pool_name].pop_front() as Node
		_used_dic[pool_name].append(obj)
		return obj

	# 实例化新对象
	var packed_scene := load(scene_path) as PackedScene
	var obj := packed_scene.instantiate()
	get_tree().current_scene.add_child(obj)

	if not _used_dic.has(pool_name):
		_used_dic[pool_name] = []
	_used_dic[pool_name].append(obj)

	return obj


func push_obj(obj: Node) -> void:
	var pool_name := obj.scene_file_path.get_file().get_basename() if obj.scene_file_path != "" else obj.name

	if obj.get_parent():
		obj.get_parent().remove_child(obj)
	_pool_root.add_child(obj)

	if obj is Node2D:
		obj.visible = false
	elif obj is Node3D:
		obj.visible = false
	obj.set_process(false)
	obj.set_physics_process(false)

	if not _pool_dic.has(pool_name):
		_pool_dic[pool_name] = []
	_pool_dic[pool_name].append(obj)

	if _used_dic.has(pool_name):
		_used_dic[pool_name].erase(obj)


func clear_pool() -> void:
	for pool_name in _pool_dic:
		var pool := _pool_dic[pool_name] as Array
		for obj: Node in pool:
			obj.queue_free()
	_pool_dic.clear()
	_used_dic.clear()
