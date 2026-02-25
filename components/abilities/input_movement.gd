extends CharacterBody3D


const SPEED = 5.0
const JUMP_VELOCITY = 4.5

var anim
var last_wish_dir = 0.0
var wish_dir

func _ready() -> void:
	anim = $"visuals/character-1/AnimationPlayer"

func _physics_process(delta: float) -> void:
	# Add the gravity.
	if not is_on_floor():
		velocity += get_gravity() * delta

	# Handle jump.
	if Input.is_action_just_pressed("ui_accept") and is_on_floor():
		velocity.y = JUMP_VELOCITY
	print(velocity.x, velocity.z)
	
	var mesh = $"visuals/character-1/rig/Skeleton3D"

	# Get the input direction and handle the movement/deceleration.
	# As good practice, you should replace UI actions with custom gameplay actions.
	var input_dir := Input.get_vector("move_left", "move_right", "move_up", "move_down")
	var direction := (transform.basis * Vector3(input_dir.x, 0, input_dir.y)).normalized()
	if direction:
		velocity.x = direction.x * SPEED
		velocity.z = direction.z * SPEED
		anim.play("walk-0")
		wish_dir = Vector2(velocity.z, velocity.x).angle()
		last_wish_dir = wish_dir
	else:
		anim.play("idle-0")
		velocity.x = move_toward(velocity.x, 0, SPEED)
		velocity.z = move_toward(velocity.z, 0, SPEED)

	
	
	mesh.rotation.z = last_wish_dir


	move_and_slide()
