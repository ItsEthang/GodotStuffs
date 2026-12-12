using Godot;
using System;

public partial class Animal : RigidBody2D
{
    [Export] private Label _label;
    [Export] private AudioStreamPlayer2D _stretchSound;
    [Export] private AudioStreamPlayer2D _launchSound;
    [Export] private AudioStreamPlayer2D _kickSound;

    public override void _Ready()
    {
        base._Ready();
    }

    public override void _PhysicsProcess(double delta)
    {
        UpdateDebug();
    }

        public void UpdateDebug()
    {
        _label.Text = $"sl: {Sleeping} fr: {Freeze}";
    }
}