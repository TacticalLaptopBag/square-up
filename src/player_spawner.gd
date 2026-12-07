extends MultiplayerSpawner


@export var player_scn: PackedScene


func _ready():
	add_spawnable_scene(player_scn.resource_path)
	spawned.connect(func(n): print("Spawned: ", n.get_path()))
	despawned.connect(func(n): print("Despawned: ", n.get_path()))
	var player := player_scn.instantiate()
	player.name = str(Lobby.player_info)
	get_node(spawn_path).add_child(player, true)
