class_name AudioMgr
extends Node

## 音频管理器 - BGM + SFX
## 添加到AutoLoad: Project Settings > AutoLoad > audio_mgr.gd (名称: AudioMgr)

var _bgm_player: AudioStreamPlayer
var _bgm_volume: float = 0.5
var _sfx_players: Array[AudioStreamPlayer] = []
var _sfx_volume: float = 0.5


func _ready() -> void:
	_bgm_player = AudioStreamPlayer.new()
	_bgm_player.bus = "BGM"
	add_child(_bgm_player)


func play_bgm(path: String) -> void:
	var stream := load(path) as AudioStream
	if stream:
		_bgm_player.stream = stream
		_bgm_player.volume_db = linear_to_db(_bgm_volume)
		_bgm_player.play()


func stop_bgm() -> void:
	_bgm_player.stop()


func pause_bgm() -> void:
	_bgm_player.stream_paused = true


func resume_bgm() -> void:
	_bgm_player.stream_paused = false


func set_bgm_volume(v: float) -> void:
	_bgm_volume = v
	_bgm_player.volume_db = linear_to_db(v)


func play_sfx(path: String, loop: bool = false) -> AudioStreamPlayer:
	var stream := load(path) as AudioStream
	if not stream:
		return null

	var player := AudioStreamPlayer.new()
	player.stream = stream
	player.bus = "SFX"
	player.volume_db = linear_to_db(_sfx_volume)
	add_child(player)
	player.play()
	_sfx_players.append(player)

	if not loop:
		player.finished.connect(_on_sfx_finished.bind(player))

	return player


func _on_sfx_finished(player: AudioStreamPlayer) -> void:
	_sfx_players.erase(player)
	player.queue_free()


func stop_sfx(player: AudioStreamPlayer) -> void:
	if player in _sfx_players:
		player.stop()
		_sfx_players.erase(player)
		player.queue_free()


func set_sfx_volume(v: float) -> void:
	_sfx_volume = v
	for p in _sfx_players:
		p.volume_db = linear_to_db(v)


func clear_sfx() -> void:
	for p in _sfx_players:
		p.stop()
		p.queue_free()
	_sfx_players.clear()
