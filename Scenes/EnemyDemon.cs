using Godot;
using System;

public partial class EnemyDemon : Enemy
{
    public override void _Ready()
    {
        // kör basens _Ready() metod
        base._Ready();

        //skriver över värden för EnemyDemon
        Health = 20;
        healthBar.MaxValue = Health;
        healthBar.Value = Health;
        xpAmount = 50;
    }
}
