using Godot;
using PurrNet.Cheetah;

public partial class Mover : SimulatedCharacterBody2D
{
	[Export] public float Speed = 128f;
	[Export] public float JumpVelocity = -512;
	
	public bool IsGrounded;

	[Simulate]
	void Move()
	{
		var vel = Velocity;
		if (!IsOnFloor())
		{
			vel += GetGravity() * Match.DeltaTime;
		}

		var input = Input.GetAxis("move_left", "move_right");
		vel.X = input * Speed * Match.DeltaTime;
		if (IsGrounded && Input.IsActionJustPressed("jump"))
		{
			vel.Y = JumpVelocity;
		}

		Velocity = vel;
		MoveAndSlide();
		IsGrounded = IsOnFloor();
	}
}
