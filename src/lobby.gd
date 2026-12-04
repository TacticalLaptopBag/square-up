extends Node

signal player_connected(player_info: PlayerInfo)
signal player_disconnected(player_info: PlayerInfo)
signal server_connected()
signal server_disconnected()
signal all_players_loaded()


@export var game_scn: PackedScene
@export var max_connections := 2


var players: Dictionary[int, PlayerInfo] = {}
var players_loaded := 0
var player_info := PlayerInfo.new(1, "Player")


func _ready():
	multiplayer.peer_connected.connect(_on_player_connected)
	multiplayer.peer_disconnected.connect(_on_player_disconnected)
	multiplayer.connected_to_server.connect(_on_connected_ok)
	multiplayer.connection_failed.connect(_on_connected_fail)
	multiplayer.server_disconnected.connect(_on_server_disconnected)


func join_game(address: String, join_port: int) -> Error:
	var peer = ENetMultiplayerPeer.new()
	var error = peer.create_client(address, join_port)
	if error:
		return error
	multiplayer.multiplayer_peer = peer
	return Error.OK


func create_game(port: int) -> Error:
	var peer = ENetMultiplayerPeer.new()
	var error = peer.create_server(port, max_connections)
	if error:
		return error
	multiplayer.multiplayer_peer = peer

	players[player_info.id] = player_info
	player_connected.emit(player_info)

	print("created game on port "+str(port))
	return Error.OK


func leave_game():
	multiplayer.multiplayer_peer = OfflineMultiplayerPeer.new()
	players.clear()


@rpc("call_local", "reliable")
func load_game():
	get_tree().change_scene_to_packed(game_scn)


@rpc("any_peer", "call_local", "reliable")
func player_loaded():
	if not multiplayer.is_server():
		return

	players_loaded += 1
	if players_loaded == players.size():
		all_players_loaded.emit()
		players_loaded = 0


# When we connect, we should immediately send player info
func _on_player_connected(id: int):
	player_info.id = id
	print("player connected: "+str(player_info))
	_register_player.rpc_id(id, player_info.to_dict())


@rpc("any_peer", "reliable")
func _register_player(player_info_dict: Dictionary[String, Variant]):
	var player_id := multiplayer.get_remote_sender_id()
	var player_info := PlayerInfo.from_dict(player_id, player_info_dict)
	players[player_id] = player_info


func _on_player_disconnected(id: int):
	print("player disconnected: "+str(player_info))
	var player_info: PlayerInfo = players.get(id)
	players.erase(id)
	player_disconnected.emit(player_info)


func _on_connected_ok():
	print("server connected")
	var peer_id := multiplayer.get_unique_id()
	player_info.id = peer_id
	players[peer_id] = player_info
	player_connected.emit(player_info)
	server_connected.emit()


func _on_connected_fail():
	print("connection failed")
	leave_game()


func _on_server_disconnected():
	print("server disconnected")
	leave_game()
	server_disconnected.emit()
