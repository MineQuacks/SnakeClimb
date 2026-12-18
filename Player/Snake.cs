using Godot;
using System;
using System.Text.RegularExpressions;

public partial class Snake : CharacterBody2D
{
	[Export] public float BaseJumpVelocity = -400.0f;
	[Export] public float GrappleSpeed = 900.0f;
	[Export] public float HookLength;
	private float _jumpVelocity = 0.0f;
	private RayCast2D _raycast;
	private Line2D _rope;
	private bool _isGrappling = false;
	private Vector2 _grappleTarget = Vector2.Zero;

	public override void _Ready()
	{
		_raycast = GetNode<RayCast2D>("RayCast2D");
		_rope = GetNode<Line2D>("Line2D");
		_raycast.TargetPosition = new Vector2(HookLength, 0);
		_rope.Visible = false;
		_raycast.CollideWithAreas = true;
		_jumpVelocity = BaseJumpVelocity;
		AddToGroup("Player");
		HookLength = GetViewport().GetVisibleRect().Size.X+100;
		Vector2 visibleSize = GetViewport().GetVisibleRect().Size;
		GD.Print(visibleSize);
	}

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

		if (!IsOnFloor() && !_isGrappling)
		{
			if(Input.IsActionJustPressed("grapple_right"))TryGrapple(1.0f);
			if(Input.IsActionJustPressed("grapple_left"))TryGrapple(-1.0f);	
		}
		if (_isGrappling)
		{
			Vector2 direction = (_grappleTarget - GlobalPosition).Normalized();
			Velocity = direction * GrappleSpeed;
			MoveAndSlide();

			_rope.Points = new Vector2[] { Vector2.Zero, ToLocal(_grappleTarget) };

			if (GlobalPosition.DistanceTo(_grappleTarget) < 24.0f || IsOnWall())
			{
				_isGrappling = false;
				_rope.Visible = false;
				Velocity = Vector2.Zero;
			}
			return;
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	private void TryGrapple(float dir)
	{
		_raycast.TargetPosition = new Vector2(HookLength * dir, 0);
		_raycast.ForceRaycastUpdate();
		if (_raycast.IsColliding())
		{
			_grappleTarget = _raycast.GetCollisionPoint();
			_isGrappling = true;
			_rope.Visible = true;
		}
	}
}
