extends Control


@export var host_btn: Button
@export var host_error: Label
@export var port_input: LineEdit

@export var join_btn: Button
@export var join_error: Label
@export var address_input: LineEdit

@export var username_input: LineEdit
@export var username_error: Label

@onready var conf := GameConfig.get_config()


var _connecting := false


func _ready():
	host_error.visible = false
	join_error.visible = false
	username_error.visible = false
	username_input.text = Lobby.player_info.name

	host_btn.pressed.connect(_on_host_button_pressed)
	join_btn.pressed.connect(_on_join_button_pressed)
	Lobby.player_connected.connect(_on_player_connected)
	username_input.text_changed.connect(_on_username_text_changed)


func _on_host_button_pressed() -> void:
	host_error.visible = false
	host_btn.disabled = true

	var port := int(port_input.text)
	if port <= 0 or port > 65535:
		host_error.visible = true
		host_error.text = "Invalid port!"
		host_btn.disabled = false
		return

	var err: Error = Lobby.create_game(port)
	if err != Error.OK:
		host_error.visible = true
		if err == Error.ERR_ALREADY_IN_USE:
			host_error.text = "Already connected or connecting!"
		elif err == Error.ERR_CANT_CREATE:
			host_error.text = "Failed to initialize server."
		else:
			host_error.text = "Unknown error " + str(err)
	host_btn.disabled = false



func _on_join_button_pressed() -> void:
	_connecting = true
	join_error.visible = false
	join_btn.disabled = true
	username_input.editable = false

	var address_split := address_input.text.split(":")
	var address := address_split[0]
	var port := int(address_split[1])
	if port <= 0 or port > 65535:
		join_error.text = "Invalid port!"
		join_error.visible = true
		host_btn.disabled = false
		username_input.editable = true
		_connecting = false
		return

	var err: Error = Lobby.join_game(address, port)
	if err != Error.OK:
		join_error.visible = true
		if err == Error.ERR_ALREADY_IN_USE:
			join_error.text = "Already connected or connecting!"
		elif err == Error.ERR_CANT_CREATE:
			join_error.text = "Failed to initialize client."
		else:
			join_error.text = "Unknown error " + str(err)
	host_btn.disabled = false
	username_input.editable = true
	_connecting = false


func _on_player_connected(player_info: PlayerInfo):
	get_tree().change_scene_to_packed(conf.lobby_scn)


func _on_username_text_changed(username: String):
	if _connecting: return
	var valid := username.length() > 0
	host_btn.disabled = not valid
	join_btn.disabled = not valid
	username_error.visible = not valid
	if not valid:
		return

	Lobby.player_info.name = username
