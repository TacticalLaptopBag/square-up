extends CenterContainer


@export var nameplate_scn: PackedScene
@export var nameplate_parent: Control

@onready var conf := GameConfig.get_config()


func _ready():
	Lobby.player_connected.connect(_on_player_connected)
	Lobby.player_disconnected.connect(_on_player_disconnected)
	Lobby.all_players_loaded.connect(_on_all_players_loaded)
	_update_nameplates()


func _on_player_connected(player_info: PlayerInfo):
	_update_nameplates()


func _on_player_disconnected(player_info: PlayerInfo):
	if player_info.id == Lobby.player_info.id:
		print(conf.menu_scn)
		var err = get_tree().change_scene_to_packed(conf.menu_scn)
		print("error for change scene: "+str(err))
		return
	_update_nameplates()


func _update_nameplates():
	for nameplate in nameplate_parent.get_children():
		nameplate.queue_free()

	for player_info in Lobby.players.values():
		var nameplate := nameplate_scn.instantiate()
		nameplate.label.text = player_info.name
		if player_info.id == multiplayer.get_unique_id():
			nameplate.label.add_theme_color_override("font_color", Color.GREEN)
		nameplate_parent.add_child(nameplate)


func _on_ready_button_toggled(toggled_on: bool) -> void:
	Lobby.player_loaded.rpc_id(1, "ready", toggled_on)


func _on_leave_button_pressed() -> void:
	Lobby.leave_game()


func _on_all_players_loaded(channel: String):
	if channel == "ready":
		Lobby.load_game.rpc(conf.game_scn.resource_path)
