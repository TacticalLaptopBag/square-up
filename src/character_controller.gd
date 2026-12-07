class_name CharacterController
extends CharacterBody2D


signal down_sliding_changed(down_sliding: bool)
signal jumped()

@export var enabled := true:
	set(value):
		enabled = value
		if enabled:
			input_x = 0
			input_jump = false
		set_process(enabled)
		set_physics_process(enabled)

@export var gravity: CharacterGravity
@export var external_force_x_drag := 50.0
@export var external_force_x_air_drag := 10.0

@export var jump_enabled := true
@export var double_jump := false

@export var always_full_jump := false
@export var speed := 1.0
@export var air_speed := 1.0
@export var acceleration := 0.0
@export var deceleration := 0.0

@export var slide_speed = 0.001

var air_jump := false

var _last_x_direction := 1
func last_x_direction() -> int:
	return _last_x_direction

var _last_safe_pos := Vector2.ZERO
func last_safe_pos() -> Vector2:
	return _last_safe_pos
	
var input_jump := false:
	get:
		return input_jump
	set(value):
		if value != input_jump:
			input_jump = value
			if input_jump:
				jump()
var input_down := false
var input_x: float:
	get:
		return input_x
	set(value):
		input_x = clampf(value, -1, 1)
var input_y: float:
	get:
		return input_y
	set(value):
		input_y = clampf(value, -1, 1)
				
var _down_sliding := false
func down_sliding() -> bool:
	return _down_sliding


# State
var _is_jumping := false
func is_jumping() -> bool:
	return _is_jumping

var _is_falling := false
func is_falling () -> bool:
	return _is_falling 

var _is_walking := false
func is_walking () -> bool:
	return _is_walking 

var _is_skidding := false
func is_skidding () -> bool:
	return _is_skidding 

var _is_sliding := false
func is_sliding () -> bool:
	return _is_sliding 

@onready var _jump_buffer_timer: Timer = get_node_or_null("JumpBufferTimer")
@onready var _coyote_timer: Timer = get_node_or_null("CoyoteTimer")
var _cancel_coyote_time := false

var _orig_floor_snap_length := 0.0

var _control_vel := Vector2.ZERO
func control_vel () -> Vector2:
	return _control_vel 

var _gravity_vel := Vector2.ZERO
func gravity_vel () -> Vector2:
	return _gravity_vel 

var _slide_vel := Vector2.ZERO
func slide_vel () -> Vector2:
	return _slide_vel 

var _external_force := Vector2.ZERO
func external_force () -> Vector2:
	return _external_force 


func _ready():
	_orig_floor_snap_length = floor_snap_length


func _physics_process(delta: float):
	if not is_multiplayer_authority():
		return
	
	# Apply gravity
	if _gravity_vel.y >= 0 && is_on_floor():
		_gravity_vel = Vector2.ZERO
	else:
		_gravity_vel = gravity.apply_to_force(delta, self, _gravity_vel)

	# Jump if possible
	if _jump_buffer_timer != null and _jump_buffer_timer.is_stopped() and input_jump:
		jump()
	
	# Apply forces
	velocity = _control_vel + _gravity_vel + _slide_vel + _external_force
	move_and_slide()
	
	# Degrade external force
	if is_on_floor():
		_external_force.x = move_toward(_external_force.x, 0, delta * external_force_x_drag)
	else:
		_external_force.x = move_toward(_external_force.x, 0, delta * external_force_x_air_drag)

	if is_on_wall():
		_slide_vel.x = 0
		_external_force.x = 0
		
	if is_on_floor():
		_slide_vel.y = 0
		_external_force.y = 0
		
	if is_on_ceiling():
		_gravity_vel.y = 0
		
	_is_sliding = not _external_force.is_zero_approx() and is_on_floor()
	
	# TODO: Need to port this better
	if is_on_floor():
		_last_safe_pos = global_position
		
	# Downslide
	var floor_angle := rad_to_deg(get_floor_angle())
	var floor_normal := get_floor_normal()
	var input_agrees = input_x == 0 or sign(input_x) == sign(floor_normal.x)
	
	if not _down_sliding and is_on_floor() and input_down and input_agrees and floor_angle:
		_down_sliding = true
		down_sliding_changed.emit(true)
	elif _down_sliding:
		_down_sliding = input_down and floor_angle > 0 and is_on_floor()
		if not _down_sliding:
			down_sliding_changed.emit(false)
	
	if _down_sliding:
		var rotate_angle = deg_to_rad(90 if floor_normal.x >= 0 else -90)
		var slide_dir := floor_normal.rotated(rotate_angle).normalized()
		# Add _controlVelocity here so that sliding inherits movement
		_slide_vel += slide_dir * floor_angle * slide_speed * delta + _control_vel
		floor_snap_length =  _slide_vel.length()
		_last_x_direction = sign(_slide_vel.x)
		_control_vel = Vector2.ZERO
		return
	elif not _slide_vel.is_zero_approx():
		_slide_vel = _slide_vel.move_toward(Vector2.ZERO, speed * deceleration * delta)
		_last_x_direction = sign(_slide_vel.x)
	
	# Reset floor snap length in case of downsliding
	floor_snap_length = _orig_floor_snap_length

	# Set gravity states
	_is_jumping = velocity.y < 0.0
	_is_falling = not is_on_floor() and velocity.y > 0.0
	
	# Coyote timer
	if (_coyote_timer != null and _coyote_timer.is_stopped()) and not is_on_floor() and not _cancel_coyote_time:
		# If we fell, and it wasn't because we jumped, start the coyote timer
		_coyote_timer.start()
		_cancel_coyote_time = true
	elif is_on_floor() and _cancel_coyote_time:
		# We have landed after a jump
		_cancel_coyote_time = false
		
		
func _process(delta: float):
	if not is_multiplayer_authority():
		return
	
	if _down_sliding:
		return
		
	var curr_speed := speed if is_on_floor() else speed * air_speed
	# TODO: Original code uses Transform.Basis, which doesn't seem to be present for 2D bodies...
	var direction := Vector2(input_x, input_y)
	
	_control_vel = Vector2(
		_get_axis_control(_control_vel.x, direction.x, curr_speed, delta),
		_get_axis_control(_control_vel.y, direction.y, curr_speed, delta),
	)
	
	if is_zero_approx(direction.x):
		_is_skidding = false
	else:
		var is_desired_direction_inverted = direction.x * _control_vel.x < 0.0
		_is_skidding = is_desired_direction_inverted
		_last_x_direction = 1 if input_x >= 0 else -1
		
	_is_walking = abs(_control_vel.x) > 0.0 or abs(_control_vel.y) > 0.0
		

func add_force(force: Vector2):
	_gravity_vel.y += force.y
	force.y = 0
	_external_force += force
	

func zero_velocities():
	_control_vel = Vector2.ZERO
	_gravity_vel = Vector2.ZERO
	_slide_vel = Vector2.ZERO
	_external_force = Vector2.ZERO


func limit_control_velocity():
	_control_vel.x = min(abs(_control_vel.x), speed) * sign(_control_vel.x)


func jump():
	if not is_multiplayer_authority():
		return
	
	if not enabled:
		return
	if not jump_enabled:
		return
	
	if not air_jump and not is_on_floor() and (_coyote_timer == null || _coyote_timer.is_stopped()):
		if _jump_buffer_timer != null:
			_jump_buffer_timer.start()
		return
	
	air_jump = double_jump and is_on_floor()
	
	_cancel_coyote_time = true
	
	_gravity_vel.y = gravity.get_jump_velocity()
	
	jumped.emit()


func _get_axis_control(current_vel: float, direction: float, speed: float, delta: float) -> float:
	if is_zero_approx(direction):
		return move_toward(current_vel, 0, speed * deceleration * delta) if deceleration > 0 else 0
	
	var is_desired_direction_inverted := direction * current_vel < 0.0
	var accel = deceleration if is_desired_direction_inverted else acceleration
	
	var desired_vel := direction * speed
	return move_toward(current_vel, desired_vel, speed * accel * delta) if accel > 0 else desired_vel
