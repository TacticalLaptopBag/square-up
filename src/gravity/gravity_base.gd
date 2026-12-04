class_name GravityBase
extends Resource


@export var scale := 1.0


static var magnitude = NAN:
	get:
		if is_nan(magnitude):
			magnitude = ProjectSettings.get_setting("physics/2d/default_gravity", 9.8)
		return magnitude
		
static var direction := Vector2.ZERO:
	get:
		if direction == Vector2.ZERO:
			direction = ProjectSettings.get_setting("physics/2d/default_gravity_vector", Vector2.DOWN)
		return direction


func apply(delta: float, body: CharacterBody2D):
	assert(false, "apply must be overridden!")
	
	
func apply_to_force(delta: float, body: CharacterBody2D, force: Vector2, scale: float = 1.0) -> Vector2:
	assert(false, "apply_to_force must be overridden!")
	return Vector2.ZERO
