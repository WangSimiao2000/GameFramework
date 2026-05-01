class_name MathUtil
extends RefCounted

## 数学工具类 - 距离判断、扇形范围检测


static func get_distance_xz(a: Vector3, b: Vector3) -> float:
	var a2 := Vector3(a.x, 0, a.z)
	var b2 := Vector3(b.x, 0, b.z)
	return a2.distance_to(b2)


static func check_distance_xz(a: Vector3, b: Vector3, max_dist: float) -> bool:
	return get_distance_xz(a, b) <= max_dist


static func get_distance_xy(a: Vector3, b: Vector3) -> float:
	var a2 := Vector3(a.x, a.y, 0)
	var b2 := Vector3(b.x, b.y, 0)
	return a2.distance_to(b2)


static func check_distance_xy(a: Vector3, b: Vector3, max_dist: float) -> bool:
	return get_distance_xy(a, b) <= max_dist


static func is_in_sector_xz(origin: Vector3, forward: Vector3, target: Vector3,
                             radius: float, angle_deg: float) -> bool:
	var o := Vector3(origin.x, 0, origin.z)
	var f := Vector3(forward.x, 0, forward.z).normalized()
	var t := Vector3(target.x, 0, target.z)

	if o.distance_to(t) > radius:
		return false
	var dir := (t - o).normalized()
	var angle := rad_to_deg(f.angle_to(dir))
	return angle <= angle_deg / 2.0


static func is_world_pos_off_screen(camera: Camera3D, pos: Vector3) -> bool:
	if not camera:
		return true
	var screen_pos := camera.unproject_position(pos)
	var viewport_size := camera.get_viewport().get_visible_rect().size
	return screen_pos.x < 0 or screen_pos.x > viewport_size.x or \
	       screen_pos.y < 0 or screen_pos.y > viewport_size.y
