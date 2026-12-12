using Godot;
using System;

public partial class Animal : RigidBody2D
{
    [Export] private Label _label;
    [Export] private AudioStreamPlayer2D _stretchSound;
    [Export] private AudioStreamPlayer2D _launchSound;
    [Export] private AudioStreamPlayer2D _kickSound;

    private bool _isDragging = false;
    private Vector2 _dragStart = Vector2.Zero;
    private Vector2 _start = Vector2.Zero;
    public override void _Ready()
    {
        InputEvent += OnInputEvent;
        _start = Position;
    }

    public override void _PhysicsProcess(double delta)
    {
        UpdateDebug();
    }

    public void UpdateDebug()
    {
        string debug = $"sl: {Sleeping} fr: {Freeze} \n";
        debug += $"dg: {_isDragging} dg_pos: {_dragStart} start_pos: {_start}";
        _label.Text = debug;
    }

    public void StartDragging()
    {
        _isDragging = true;
        _dragStart = GetGlobalMousePosition();
    }

    private void OnInputEvent(Node viewport, InputEvent @event, long shapeIdx)
    {
        if (@event.IsActionPressed("drag"))
        {
            InputEvent -= OnInputEvent;
            StartDragging();
        }
    }
}