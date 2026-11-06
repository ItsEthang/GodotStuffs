using Godot;
using System;

public partial class ComplexChange : CanvasLayer
{
    [Export] private AnimationPlayer _animation;

    public void PlayAnimation ()
    {
        _animation.Play("flash");
    }

    public void SwitchScene()
    {
        GameManager.LoadNextScene();
    }
}
