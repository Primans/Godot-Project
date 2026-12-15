using Godot;
using System;

public partial class IntroVideo : CanvasLayer
{
	private VideoStreamPlayer video;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		video = GetNode<VideoStreamPlayer>("VideoStreamPlayer");

		video.Finished += OnVideoFinished;
		
		video.Play();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	private void OnVideoFinished()
	{
		QueueFree();
	}
}
