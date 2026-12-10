using Godot;
using System;

public partial class EnemyBat : Enemy
{
    // hela koden ärver från Enemy.cs så man inte behöver skriva om allt igen
    public override void _Ready()
    {
        // kör basens _Ready() metod
        base._Ready();
        Health = 2;
    }
}