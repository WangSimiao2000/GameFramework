extends Node

## 计时器管理器 - 支持多个独立计时器
## 添加到AutoLoad: Project Settings > AutoLoad > timer_mgr.gd (名称: TimerMgr)

var _next_id: int = 0
var _timers: Dictionary = {}  # id -> TimerData


class TimerData:
	var remaining_ms: int
	var max_duration_ms: int
	var interval_ms: int
	var max_interval_ms: int
	var on_complete: Callable
	var on_interval: Callable
	var is_running: bool = true
	var use_real_time: bool = false


func _process(delta: float) -> void:
	var elapsed_ms := int(delta * 1000)
	var to_remove: Array[int] = []

	for id in _timers:
		var t := _timers[id] as TimerData
		if not t.is_running:
			continue

		if t.on_interval.is_valid() and t.interval_ms > 0:
			t.interval_ms -= elapsed_ms
			if t.interval_ms <= 0:
				t.on_interval.call()
				t.interval_ms = t.max_interval_ms

		t.remaining_ms -= elapsed_ms
		if t.remaining_ms <= 0:
			if t.on_complete.is_valid():
				t.on_complete.call()
			to_remove.append(id)

	for id in to_remove:
		_timers.erase(id)


func create_timer(duration_ms: int, on_complete: Callable,
                  interval_ms: int = 0, on_interval: Callable = Callable(),
                  use_real_time: bool = false) -> int:
	_next_id += 1
	var t := TimerData.new()
	t.remaining_ms = duration_ms
	t.max_duration_ms = duration_ms
	t.interval_ms = interval_ms
	t.max_interval_ms = interval_ms
	t.on_complete = on_complete
	t.on_interval = on_interval
	t.is_running = true
	t.use_real_time = use_real_time
	_timers[_next_id] = t
	return _next_id


func remove_timer(id: int) -> void:
	_timers.erase(id)


func pause_timer(id: int) -> void:
	if _timers.has(id):
		(_timers[id] as TimerData).is_running = false


func resume_timer(id: int) -> void:
	if _timers.has(id):
		(_timers[id] as TimerData).is_running = true


func reset_timer(id: int) -> void:
	if _timers.has(id):
		var t := _timers[id] as TimerData
		t.remaining_ms = t.max_duration_ms
		t.interval_ms = t.max_interval_ms
		t.is_running = true
