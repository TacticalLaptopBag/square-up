@tool
extends Control


func _ready() -> void:
	update_size()


func _process(_delta: float) -> void:
	update_size()
	
	
func update_size():
	position = Vector2.ZERO
	size.x = ProjectSettings.get("display/window/size/viewport_width")
	size.y = ProjectSettings.get("display/window/size/viewport_height")
