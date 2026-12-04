class_name DirectGravity
extends GravityBase


func apply(delta: float, body: CharacterBody2D):
	body.Velocity = apply_to_force(delta, body, body.velocity)


func apply_to_force(delta: float, body: CharacterBody2D, force: Vector2, scale: float = 1.0) -> Vector2:
	return force * (magnitude * direction * self.scale * delta * scale)
