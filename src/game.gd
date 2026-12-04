extends Node


@export var menu_scn: PackedScene


# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	Lobby.player_loaded.rpc_id(1, "game_load", true)
	Lobby.all_players_loaded.connect(_on_players_loaded)
	Lobby.server_disconnected.connect(_on_server_disconnected)


func _on_players_loaded(channel: String):
	print("All players ready on channel "+channel)
	_start.rpc(Time.get_unix_time_from_system() + 3)


@rpc("authority", "call_local", "reliable")
func _start(timestamp: float):
	var now := Time.get_unix_time_from_system()
	get_tree().create_timer(timestamp - now).timeout.connect(func(): print(str(Lobby.player_info)+": GO!"))


func _on_server_disconnected():
	get_tree().change_scene_to_packed(menu_scn)
