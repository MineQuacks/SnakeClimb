using Godot;
using Microsoft.VisualBasic;
using System;
using System.Text.RegularExpressions;

public partial class Snake : CharacterBody2D
{
	public int Points = 0;
	[Export] public float BaseJumpVelocity = -400.0f;
	[Export] public float GrappleSpeed = 900.0f;
	[Export] public float HookLength;
	[Export] public float GrappleMaxTimer = 1.0f;
	private float _grappleTimer = 0f;
	private bool _canGrapple=true;
	private float _jumpVelocity = 0.0f;
	private RayCast2D _raycast;
	private Line2D _rope;
	private bool _isGrappling = false;
	private Vector2 _grappleTarget = Vector2.Zero;
	private AnimatedSprite2D _animatedSprite;
	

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
		_animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
	}

	public override void _PhysicsProcess(double delta)
	{

		CheckIfOffScreen();

		UpdateAnimations();

		if (_grappleTimer <= 0)
		{
			_canGrapple = true;
		}
		else
		{
			_grappleTimer -= (float)delta;
		}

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

		if (_canGrapple && !IsOnFloor() && !_isGrappling)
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
				_animatedSprite.RotationDegrees = 0;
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
		_canGrapple = false;
		_grappleTimer = GrappleMaxTimer;
		if (_raycast.IsColliding())
		{
			_animatedSprite.RotationDegrees = dir * 90.0f;
			_grappleTarget = _raycast.GetCollisionPoint();
			_isGrappling = true;
			_rope.Visible = true;
		}
	}

	public void Die()
	{
		GD.Print("died!!!");
		if(Points > DataSaveManager.Instance.Data.HighScore)
		{
			DataSaveManager.Instance.Data.HighScore = Points;
			DataSaveManager.Instance.SaveGame();
		}
		GD.Print("High Score: " + DataSaveManager.Instance.Data.HighScore);
		GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);
	}

	private void CheckIfOffScreen()
	{
		Camera2D camera = GetViewport().GetCamera2D();
		if(camera==null)return;
		Vector2 halfSize = (GetViewport().GetVisibleRect().Size / camera.Zoom) / 2.0f;
		Vector2 center = camera.GetScreenCenterPosition();

		float bottomEdge = center.Y + halfSize.Y;
		float topEdge = center.Y - halfSize.Y;
		float leftEdge = center.X - halfSize.X;
		float rightEdge = center.X + halfSize.X;

		//buffer
		float margin = 50.0f;

		if (GlobalPosition.Y > bottomEdge + margin ||
			GlobalPosition.X < leftEdge - margin ||
			GlobalPosition.X > rightEdge + margin ||
			GlobalPosition.Y < topEdge - margin)
		{
			Die();
		}
	}
	private void UpdateAnimations()
	{

		if(!IsOnFloor())_animatedSprite.Play("Jumping");
		else if (Input.IsActionPressed("jump") && IsOnFloor()) _animatedSprite.Play("Charging");
		else _animatedSprite.Play("Idle");

	}
}
