using Godot;
using System;
using System.Threading.Tasks;

public partial class SimpleChange : Control
{
	// Called when the node enters the scene tree for the first time.
	public override async void _Ready()
	{
		await ToSignal(GetTree().CreateTimer(1.5), Timer.SignalName.Timeout);
		GameManager.LoadNextScene();
	}

}
