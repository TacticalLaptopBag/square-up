extends Node

# Autoload named Lobby

# These signals can be connected to by a UI lobby scene or the game scene.
signal player_connected(player_info: PlayerInfo)
signal player_disconnected(player_info: PlayerInfo)
signal server_disconnected
signal all_players_loaded(channel: String)

const MAX_CONNECTIONS = 2

# This will contain player info for every player,
# with the keys being each player's unique IDs.
var players: Dictionary[int, PlayerInfo] = {}

# This is the local player info. This should be modified locally
# before the connection is made. It will be passed to every other peer.
# For example, the value of "name" can be set to something the player
# entered in a UI scene.
var player_info := PlayerInfo.new(1, "Player")

#                                      Array[int]
var players_loaded: Dictionary[String, Array] = {}



func _ready():
	# TODO: Persist username
	player_info.name = ArgsParser.get_args().get("username", player_info.name)

	multiplayer.peer_connected.connect(_on_player_connected)
	multiplayer.peer_disconnected.connect(_on_player_disconnected)
	multiplayer.connected_to_server.connect(_on_connected_ok)
	multiplayer.connection_failed.connect(_on_connected_fail)
	multiplayer.server_disconnected.connect(_on_server_disconnected)


func join_game(address: String, port: int) -> Error:
	var peer = ENetMultiplayerPeer.new()
	var error = peer.create_client(address, port)
	if error:
		return error
	multiplayer.multiplayer_peer = peer
	return Error.OK


func create_game(port: int) -> Error:
	var peer = ENetMultiplayerPeer.new()
	var error = peer.create_server(port, MAX_CONNECTIONS)
	if error:
		return error
	multiplayer.multiplayer_peer = peer

	player_info.id = 1
	players[1] = player_info
	player_connected.emit(player_info)
	return Error.OK


func leave_game():
	print("Disconnecting peer...")
	multiplayer.multiplayer_peer = OfflineMultiplayerPeer.new()
	for info in players.values():
		if info.id == player_info.id:
			continue
		player_disconnected.emit(info)
	player_disconnected.emit(player_info)
	players.clear()


# When the server decides to start the game from a UI scene,
# do Lobby.load_game.rpc(filepath)
@rpc("call_local", "reliable")
func load_game(game_scene_path):
	get_tree().change_scene_to_file(game_scene_path)


# Every peer will call this when they have loaded the game scene.
@rpc("any_peer", "call_local", "reliable")
func player_loaded(channel: String, loaded: bool):
	var remote_id := multiplayer.get_remote_sender_id()

	if multiplayer.is_server():
		if channel not in players_loaded:
			players_loaded[channel] = []
		if loaded and players_loaded[channel].find(remote_id) != -1:
			return
		if not loaded and players_loaded[channel].find(remote_id) == -1:
			return

		if loaded:
			var arr := players_loaded[channel]
			arr.append(remote_id)
			players_loaded[channel] = arr
			print(str(players[remote_id])+" is ready on channel "+channel)
		else:
			var idx := players_loaded[channel].find(remote_id)
			players_loaded[channel].remove_at(idx)
			print(str(players[remote_id])+" is no longer ready on channel "+channel)

		if players_loaded[channel].size() == players.size():
			all_players_loaded.emit(channel)
			players_loaded[channel].clear()
			print("All players ready on channel "+channel)


# When a peer connects, send them my player info.
# This allows transfer of all desired data for each player, not only the unique ID.
func _on_player_connected(id):
	print("Lobby: player connected: ID "+str(id))
	player_info.id = multiplayer.get_unique_id()
	_register_player.rpc_id(id, player_info.to_dict())


@rpc("any_peer", "reliable")
func _register_player(player_info_dict: Dictionary[String, Variant]):
	var new_player_id = multiplayer.get_remote_sender_id()
	var new_player_info := PlayerInfo.from_dict(new_player_id, player_info_dict)
	print("Lobby: registering player: "+str(new_player_info))

	players[new_player_id] = new_player_info
	player_connected.emit(new_player_info)


func _on_player_disconnected(id):
	var old_player_info := players[id]
	print("Lobby: player disconnected: "+str(old_player_info))
	players.erase(id)
	player_disconnected.emit(old_player_info)


func _on_connected_ok():
	print("Lobby: connected to server")
	var peer_id := multiplayer.get_unique_id()
	player_info.id = peer_id
	players[peer_id] = player_info
	player_connected.emit(player_info)


func _on_connected_fail():
	print("Lobby: connection failed")
	leave_game()


func _on_server_disconnected():
	print("Lobby: server disconnected")
	leave_game()
	server_disconnected.emit()
