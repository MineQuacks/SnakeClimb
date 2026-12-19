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
	private Line2D _ropeOutline;
	private bool _isGrappling = false;
	private Vector2 _grappleTarget = Vector2.Zero;
	private AnimatedSprite2D _animatedSprite;
	private Node _audio;
	public enum PlayerState
	{
		Idle,
		InAir,
		Charging,
		Jump,
		Grapple,
		FailedGrapple,
		Dead
	}
	private PlayerState _state;

	public override void _Ready()
	{
		_raycast = GetNode<RayCast2D>("RayCast2D");
		_rope = GetNode<Line2D>("Line2D");
		_ropeOutline = GetNode<Line2D>("Line2DOutline");
		_raycast.TargetPosition = new Vector2(HookLength, 0);
		_rope.Visible = false;
		_ropeOutline.Visible = false;
		_raycast.CollideWithAreas = true;
		_jumpVelocity = BaseJumpVelocity;
		AddToGroup("Player");
		HookLength = GetViewport().GetVisibleRect().Size.X+100;
		_animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_state = PlayerState.Idle;
		_audio = GetNode<Node>("Audio");
		GetParent().GetNode<AudioStreamPlayer>("BackgroundMusic").Play();
	}

	public override void _PhysicsProcess(double delta)
	{
		if(_state == PlayerState.Dead)return;
		//GD.Print(_state);
		CheckIfOffScreen();
		UpdateAnimations();
		ManageSounds();
		UpdatePoints();
		_state = PlayerState.Idle;

		if (_grappleTimer <= 0)
		{
			_canGrapple = true;
		}
		else
		{
			_grappleTimer -= (float)delta;
		}
		if(_canGrapple == false){
			_animatedSprite.SelfModulate = new Color(1f, 0.45f, 0.45f);
		}else{
			_animatedSprite.SelfModulate = Colors.White;
		}


		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
			_state = PlayerState.InAir;
		}

		

		// Handle Jump.
		if (Input.IsActionPressed("jump") && IsOnFloor())
		{
			_jumpVelocity -= 5;
			_state = PlayerState.Charging;
		}
		if(Input.IsActionJustReleased("jump") && IsOnFloor())
		{
			velocity.Y = _jumpVelocity;
			_jumpVelocity = BaseJumpVelocity;
			_state = PlayerState.Jump;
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
			_ropeOutline.Points = _rope.Points;

			if (GlobalPosition.DistanceTo(_grappleTarget) < 24.0f || IsOnWall())
			{
				_animatedSprite.RotationDegrees = 0;
				_animatedSprite.Scale = new Vector2(MathF.Abs(_animatedSprite.Scale.X),Mathf.Abs(_animatedSprite.Scale.Y));
				_isGrappling = false;
				_rope.Visible = false;
				_ropeOutline.Visible = false;
				Velocity = Vector2.Zero;
			}
			return;
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	private void TryGrapple(float dir)
	{
		if (!_canGrapple)
		{
			_state = PlayerState.FailedGrapple;
			return;
		}
		_raycast.TargetPosition = new Vector2(HookLength * dir, 0);
		_raycast.ForceRaycastUpdate();
		_canGrapple = false;
		_grappleTimer = GrappleMaxTimer;
		if (_raycast.IsColliding())
		{
			_animatedSprite.RotationDegrees = -90.0f;
			_animatedSprite.Scale = new Vector2(_animatedSprite.Scale.X,_animatedSprite.Scale.Y*-dir);
			_grappleTarget = _raycast.GetCollisionPoint();
			_isGrappling = true;
			_rope.Visible = true;
			_ropeOutline.Visible=true;
			_state=PlayerState.Grapple;
			_canGrapple=true;
			_grappleTimer = 0f;
		}
		else
		{
			_state = PlayerState.FailedGrapple;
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
		_state = PlayerState.Dead;
		Position += new Vector2(0,40);
		_animatedSprite.Play("Death");
		GD.Print("High Score: " + DataSaveManager.Instance.Data.HighScore);
		DeathScreen deathScreen = GetParent<Node>().GetNode<DeathScreen>("DeathScreen");
		deathScreen.SetFinalScore(Points, DataSaveManager.Instance.Data.HighScore);
		deathScreen.Visible=true;
		deathScreen.PlaySound();
		GetNode<Label>("%PointsLabel").Visible = false;
		GetTree().SetDeferred(SceneTree.PropertyName.Paused, true);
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
		float margin = 60.0f;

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

	
	private void ManageSounds()
	{
		AudioStreamPlayer player;
		switch (_state)
		{
			case PlayerState.Charging: 
				player = _audio.GetNode<AudioStreamPlayer>("Charge");
				if(!player.Playing)player.Play();
				break;
			case PlayerState.Jump:
				_audio.GetNode<AudioStreamPlayer>("Charge").Stop();
				_audio.GetNode<AudioStreamPlayer>("Jump").Play(0.2f);
				break;
			case PlayerState.Grapple:
			 	_audio.GetNode<AudioStreamPlayer>("Grapple").Play();
				break;
			case PlayerState.FailedGrapple:
			 	_audio.GetNode<AudioStreamPlayer>("FailedGrapple").Play();
				break;
			default: break;
		}
	
	}
	private void UpdatePoints()
	{
		Label label = GetNode<Label>("%PointsLabel");
		label.Text = Points.ToString();
	}
}
