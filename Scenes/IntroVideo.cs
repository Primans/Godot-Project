using Godot;
using System;

public partial class IntroVideo : CanvasLayer
{
	private VideoStreamPlayer video;
	// static används för att det inte skapats ett objekt av klassen, så man kan använda den direkt utan att skapa ett objekt
	public static bool IntroIsPlaying = true;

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
		IntroIsPlaying = false;
		QueueFree();
	}
}