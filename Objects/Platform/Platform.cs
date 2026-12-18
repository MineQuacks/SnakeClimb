using Godot;
using System;
using System.Diagnostics.Tracing;
using System.Security.Cryptography;

public partial class Platform : Node2D
{
	[Export] public Camera2D LevelCamera;
	private Area2D winArea;
	private bool _deathZone =false;


	// FOR PLATFORM SPAWNING
	[Export] public string PlatformScenePath = "res://Objects/Platform/platform.tscn";


	private void _on_body_entered(Node2D body)
	{
		if (body.IsInGroup("Player"))
		{
			
			if(_deathZone == false)
			{
				SlideCameraUp();
				SpawnNextPlatform();
				_deathZone=true;
				(body as Snake).Points++;
				GD.Print("Points: " + (body as Snake).Points);
			}
			else
			{
				(body as Snake).Die();
			}
			//winArea.SetDeferred("monitoring", false);
			
		}
	}
	public override void _Ready()
	{
		winArea = GetNode<Area2D>("WinArea");
		winArea.BodyEntered+=_on_body_entered;
	}

	private void SlideCameraUp()
	{
		Vector2 newPos = this.GlobalPosition;
		newPos.Y -= 300;
		Tween tween = CreateTween();
		tween.SetTrans(Tween.TransitionType.Cubic);
		tween.SetEase(Tween.EaseType.Out);
		tween.TweenProperty(LevelCamera, "global_position", newPos, 0.6f);
	}

	private void SpawnNextPlatform()
	{
		PackedScene platformScene = GD.Load<PackedScene>(PlatformScenePath);
		if (platformScene == null)
		{
			GD.PrintErr($"Could not load platform scene at: {PlatformScenePath}");
			return;
		}
		Platform nextPlatform = platformScene.Instantiate<Platform>();
		nextPlatform.LevelCamera = LevelCamera;
		Vector2 visibleSize = GetViewport().GetVisibleRect().Size;
		float randomX = 0;
		while(Mathf.Abs(randomX)<200) randomX = (float)GD.RandRange(-visibleSize.X/2+200,visibleSize.X/2-200);
		float randomY = (float)GD.RandRange(-visibleSize.Y+250,-100);
		nextPlatform.GlobalPosition = this.GlobalPosition + new Vector2(randomX, randomY);
		//add it to the level
		GetParent().CallDeferred(Node.MethodName.AddChild, nextPlatform);
	}

}
