extends Control


@export var lobby_ui_scn: PackedScene

@export var host_btn: Button
@export var host_error: Label
@export var port_input: LineEdit

@export var join_btn: Button
@export var join_error: Label
@export var address_input: LineEdit


func _ready():
	host_error.visible = false
	join_error.visible = false
	host_btn.pressed.connect(_on_host_button_pressed)
	join_btn.pressed.connect(_on_join_button_pressed)
	Lobby.server_connected.connect(_on_server_connected)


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
	join_error.visible = false
	join_btn.disabled = true

	var address_split := address_input.text.split(":")
	var address := address_split[0]
	var port := int(address_split[1])
	if port <= 0 or port > 65535:
		join_error.text = "Invalid port!"
		join_error.visible = true
		host_btn.disabled = false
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


func _on_server_connected():
	get_tree().change_scene_to_packed(lobby_ui_scn)
