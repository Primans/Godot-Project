using Godot;
using System;



public partial class Enemy : CharacterBody2D
{
    // laddar in animationerna
    private AnimatedSprite2D animation;
    // laddar in spelaren
    private Player player;
    public ProgressBar healthBar;
    public AudioStreamPlayer2D hitSound;
    public AudioStreamPlayer2D deathSound;
    public Label healthLabel;
    private bool isDead = false;
    public int Health = 5;
    public int xpAmount = 10;

    public void TakeDamage(int Damage)
    {
        Health -= Damage;
        healthBar.Value -= Damage;
        healthBar.Visible = true;


        // gör att enemy health kan bli minst 0
        Health = Math.Max(Health, 0);

        healthLabel.Text = Health + "/" + healthBar.MaxValue;

        if (Health > 0 && !isDead)
        {
            hitSound.Play();
            animation.Play("hit");
            GD.Print(Name + " took " + Damage + " damage and has " + Health + " health left.");
            return;
        }

        if (Health == 0 && !isDead)
        {
            isDead = true;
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
            player.GainXP(xpAmount);
            QueueFree();
        }
    }

    public override void _Ready()
    {
        animation = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        healthBar = GetNode<ProgressBar>("HealthBar");
        hitSound = GetNode<AudioStreamPlayer2D>("Hitsound");
        deathSound = GetNode<AudioStreamPlayer2D>("Deathsound");
        healthLabel = GetNode<Label>("Healthlabel");
        animation.AnimationFinished += OnAnimationFinished;
        player = GetNode<Player>("/root/Main Scene/Player");

        healthBar.Visible = false;
        healthBar.MaxValue = Health;
        healthBar.Value = Health;

        animation.Play("idle");
    }	
}
