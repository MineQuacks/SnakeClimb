using Godot;
using System;

public partial class Snake : CharacterBody2D
{
	public const float Speed = 300.0f;
	public const float BaseJumpVelocity = -400.0f;
	private float _jumpVelocity = 0.0f;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionPressed("jump") && IsOnFloor())
		{
			_jumpVelocity -= 5;
		}
		if(Input.IsActionJustReleased("jump") && IsOnFloor())
		{
			velocity.Y = _jumpVelocity;
			_jumpVelocity = BaseJumpVelocity;
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
