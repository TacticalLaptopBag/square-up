extends Node


@export var menu_scn: PackedScene


# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	Lobby.player_loaded.rpc_id(1)
	Lobby.all_players_loaded.connect(_on_players_loaded)
	Lobby.server_disconnected.connect(_on_server_disconnected)


func _on_players_loaded():
	print("START!")


func _on_server_disconnected():
	get_tree().change_scene_to_packed(menu_scn)
