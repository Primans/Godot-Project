using Godot;
using System;



public partial class Enemy : CharacterBody2D
{
    // laddar in animationerna
    private AnimatedSprite2D animation;
    public int Health = 3;

    public void TakeDamage(int Damage)
    {
        Health -= Damage;

        if (Health > 0)
        {
            animation.Play("hit");
            GD.Print(Name + " took " + Damage + " damage and has " + Health + " health left.");
            return;
        }

        if (Health <= 0)
        {
            GD.Print(Name + " has been killed!");
            Damage++;
            animation.Play("death");
            return;
        }
    }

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
        animation.AnimationFinished += OnAnimationFinished;
        animation.Play("idle");
    }

    
}
