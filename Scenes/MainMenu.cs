using Godot;
using System;

public partial class MainMenu : Node2D
{
	Button playButton;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		playButton = GetNode<Button>("%PlayButton");
		playButton.Pressed += _on_button_pressed;
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void _on_button_pressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/level.tscn");
	}
}
