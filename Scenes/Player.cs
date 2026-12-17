using Godot;
using System;
using System.Security.Cryptography.X509Certificates;

public partial class Player : CharacterBody2D
{
    private string facingDirection = "left";
    bool isAttacking = false;
    public int Damage = 1;
    public int playerHealth = 100;
    public int playerXP = 0;
    public int playerLevel = 1;
    private AnimatedSprite2D animation;
    private AudioStreamPlayer2D walkingSound;
    private Area2D SwordHitbox;
    private ProgressBar playerHealthBar;
    private ProgressBar playerXPBar;
    private Label playerHealthLabel;
    private Label playerXPLabel;
    private Label playerLevelLabel;


    public override void _Ready()
    {
        animation = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        SwordHitbox = GetNode<Area2D>("SwordHitbox");
        walkingSound = GetNode<AudioStreamPlayer2D>("Walkingsound");
        playerHealthBar = GetNode<ProgressBar>("/root/Main Scene/UI/playerHealthBar");
        playerHealthLabel = GetNode<Label>("/root/Main Scene/UI/playerHealthLabel");
        playerXPBar = GetNode<ProgressBar>("/root/Main Scene/UI/playerXPBar");
        playerXPLabel = GetNode<Label>("/root/Main Scene/UI/playerXPLabel");
        playerLevelLabel = GetNode<Label>("/root/Main Scene/UI/playerLevelLabel");


        playerHealthBar.MaxValue = playerHealth;
        playerHealthBar.Value = playerHealth;

        playerHealthLabel.Text = playerHealth.ToString();

        playerXPBar.MaxValue = 100;
        playerXPBar.Value = playerXP;
        playerXPLabel.Text = playerXP.ToString();
        playerLevelLabel.Text = playerLevel.ToString();


        // monitoring är om den ska kolla vad som finns inuti eller ej
        SwordHitbox.Monitoring = false;
        SwordHitbox.BodyEntered += OnSwordHitboxBodyEntered;
    }

    public void GainXP(int xpAmount)
    {
        playerXP += xpAmount;

        if (playerXP >= 100)
        {
            while (playerXP >= 100)
            {
                playerXP -= 100;
                playerLevel++;
                Damage++;

                GD.Print("Player leveled up! New level: " + playerLevel);
                GD.Print("Damage increased by 1!");
            }

            playerLevelLabel.Text = playerLevel.ToString();
        }

        playerXPLabel.Text = playerXP.ToString();
        playerXPBar.Value = playerXP;
    }


    public void OnSwordHitboxBodyEntered(Node2D body)
    {
        if (body is Enemy enemy)
        {
            // litet E eftersom det är en variabel som skapas för Enemy klassen
            enemy.TakeDamage(Damage);
        }
    }


    public override void _PhysicsProcess(double delta)
    {
        if (!IntroVideo.IntroIsPlaying)
        {
            playerHealthBar.Value = playerHealth;
            playerHealthLabel.Text = playerHealth.ToString();

            // hanterar själva rörelserna
            Vector2 direction = Input.GetVector(
            "move_left", "move_right", "move_up", "move_down"
            );

            if (direction != Vector2.Zero)
            {
                if (!walkingSound.Playing)
                {
                    walkingSound.Play();
                }
            }
            else
            {
                walkingSound.Stop();
            }

            // kollar senaste direction
            if (direction.Y < 0 && direction.X < 0)
            {   // upp och vänster
                SwordHitbox.Position = new Vector2(-20, -15);
            }
            else if (direction.Y < 0 && direction.X > 0)
            {   // upp och höger
                SwordHitbox.Position = new Vector2(9, -15);
            }
            else if (direction.Y > 0 && direction.X < 0)
            {   // ner och vänster
                SwordHitbox.Position = new Vector2(-20, 15);
            }
            else if (direction.Y > 0 && direction.X > 0)
            {   // ner och höger
                SwordHitbox.Position = new Vector2(9, 15);
            }
            else if (direction.X < 0)
            {   // vänster
                facingDirection = "left";
                SwordHitbox.Position = new Vector2(-20, 0);
            }
            else if (direction.X > 0)
            {   // höger
                facingDirection = "right";
                SwordHitbox.Position = new Vector2(9, 0);
            }
            else if (direction.Y < 0)
            {   // upp
                facingDirection = "up";
                SwordHitbox.Position = new Vector2(-7, -15);
            }
            else if (direction.Y > 0)
            {   // ner
                facingDirection = "down";
                SwordHitbox.Position = new Vector2(-7, 15);
            }

            Velocity = direction * 75;
            MoveAndSlide();


            // kollar om man attackerar, då avslutar den _PhysicsProcess tills attacken är klar
            // om man inte attackerar så sätter den isAttacking till false och fortsätter _PshysicsProcess funktionen som vanligt
            if (isAttacking)
            {
                if (!animation.IsPlaying())
                {
                    isAttacking = false;
                    SwordHitbox.Monitoring = false;
                }
                return;
            }

            if (Input.IsActionJustPressed("attack"))
            {
                isAttacking = true;
                animation.Play("attack_" + facingDirection);
                SwordHitbox.Monitoring = true;
                return;
            }

            if (direction == Vector2.Zero)
            {
                animation.Play("idle_" + facingDirection);
            }
            else
            {
                animation.Play("run_" + facingDirection);
            }
        }
    }
}
