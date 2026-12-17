using Godot;
using System;

public partial class EnemyBat : Enemy
{
    // hela koden ärver från Enemy.cs så man inte behöver skriva om allt igen
    public override void _Ready()
    {
        // kör basens _Ready() metod
        base._Ready();

        //skriver över värden för EnemyBat
        Health = 2;
        healthBar.MaxValue = Health;
        healthBar.Value = Health;

        xpAmount = 5;

    }
}