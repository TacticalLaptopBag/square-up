class_name GameConfig
extends Resource


@export var menu_scn: PackedScene
@export var lobby_scn: PackedScene
@export var game_scn: PackedScene


static func get_config() -> GameConfig:
	return load("res://game_config.tres") as GameConfig
