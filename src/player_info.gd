class_name PlayerInfo
extends Resource


@export var id: int
@export var name: String


func _init(arg_id: int, arg_name: String) -> void:
	id = arg_id
	name = arg_name


func to_dict() -> Dictionary[String, Variant]:
	return {
		"name": name,
	}


static func from_dict(id: int, dict: Dictionary[String, Variant]) -> PlayerInfo:
	return PlayerInfo.new(
		id,
		dict["name"]
	)


func _to_string():
	return "%s (%d)" % [name, id]
