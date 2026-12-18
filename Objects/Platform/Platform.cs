using Godot;
using System;
using System.Diagnostics.Tracing;

public partial class Platform : Node2D
{
	[Export] public Camera2D LevelCamera;
	private Area2D winArea;
	private void _on_body_entered(Node2D body)
	{
		if (body.IsInGroup("Player"))
		{
			GD.Print("Player");
			winArea.SetDeferred("Monitoring", false);
			Tween tween = CreateTween();
			tween.SetTrans(Tween.TransitionType.Cubic);
			tween.SetEase(Tween.EaseType.Out);
			tween.TweenProperty(LevelCamera, "offset:y", -150.0f, 0.6f);
		}
	}
	public override void _Ready()
	{
		winArea = GetNode<Area2D>("WinArea");
		winArea.BodyEntered+=_on_body_entered;
	}

}
