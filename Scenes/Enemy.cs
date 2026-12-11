using Godot;
using System;



public partial class Enemy : CharacterBody2D
{
	// laddar in animationerna
	private AnimatedSprite2D animation;
	public ProgressBar healthBar;
	public AudioStreamPlayer2D hitSound;
	public AudioStreamPlayer2D deathSound;
	public int Health = 5;

	public void TakeDamage(int Damage)
	{
		Health -= Damage;
		healthBar.Value -= Damage;

		if (Health > 0)
		{
			hitSound.Play();
			GD.Print(Name + " took " + Damage + " damage and has " + Health + " health left.");
			return;
		}

		if (Health == 0)
		{
			deathSound.Play();
			GD.Print(Name + " has been killed!");
			animation.Play("death");
			return;
		}
	}

	// gör att enemyn tas bort efter animationen spelats klart
	public void OnAnimationFinished()
	{
		if (animation.Animation == "hit")
		{
			animation.Play("idle");
		}
		else if (animation.Animation == "death")
		{
			QueueFree();
		}
	}

	public override void _Ready()
	{
		animation = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		healthBar = GetNode<ProgressBar>("HealthBar");
		hitSound = GetNode<AudioStreamPlayer2D>("Hitsound");
		deathSound = GetNode<AudioStreamPlayer2D>("Deathsound");
		animation.AnimationFinished += OnAnimationFinished;
		healthBar.MaxValue = Health;
		healthBar.Value = Health;
		animation.Play("idle");
	}

	
}
