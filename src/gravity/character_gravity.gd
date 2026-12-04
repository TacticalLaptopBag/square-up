class_name CharacterGravity
extends GravityBase


@export var jump_height := 5.0
@export var jump_time_to_peak := 1.0
@export var jump_time_to_descent := 0.8
@export var cancel_jump_factor := 2.0

var is_jumping := 0


func get_fall_gravity() -> float:
	return (2.0 * jump_height / (jump_time_to_descent * jump_time_to_descent)) * scale


func get_jump_gravity() -> float:
	return (2.0 * jump_height / (jump_time_to_peak * jump_time_to_peak)) * scale
	
	
func get_jump_velocity() -> float:
	return (-2.0 * jump_height / jump_time_to_peak) / scale


func apply(delta: float, body: CharacterBody2D):
	body.velocity = apply_to_force(delta, body, body.velocity)


func apply_to_force(delta: float, body: CharacterBody2D, force: Vector2, scale: float = 1.0):
	var gravity_force: float
	if force.y < 0:
		if is_jumping == 0 and body != null && body is CharacterController:
			gravity_force = get_jump_gravity() if body.always_full_jump || body.input_jump else get_fall_gravity() * cancel_jump_factor
		else:
			gravity_force = get_jump_gravity() if is_jumping >= 0 else get_fall_gravity() * cancel_jump_factor
	else:
		gravity_force = get_fall_gravity()
	
	gravity_force *= delta
	
	var applied_gravity := force
	applied_gravity.y += gravity_force * scale
	return applied_gravity
