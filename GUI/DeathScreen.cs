using Godot;
using System;

public partial class DeathScreen : CanvasLayer
{

	Button retryButton;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		retryButton = GetNode<Button>("%RetryButton");
		retryButton.Pressed += _on_button_pressed;
		Visible = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	private void _on_button_pressed()
	{
		GetTree().SetDeferred(SceneTree.PropertyName.Paused, false);
		GetTree().ReloadCurrentScene();
	}
	public void SetFinalScore(int score, int bestScore)
	{
		GetNode<Label>("%FinalScore").Text = "SCORE: " + score.ToString();
		GetNode<Label>("%BestScore").Text = "BEST SCORE: " + bestScore.ToString();
	}
	public void PlaySound()
	{
		GetNode<AudioStreamPlayer>("Splat").Play();
		GetNode<AudioStreamPlayer>("Lose").Play();
	}
}
