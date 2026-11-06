using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class GameManager : Node
{
	public static GameManager Instance { get; private set; }
	private PackedScene _mainScene = GD.Load<PackedScene>("res://Scenes/Main/Main.tscn");
	private PackedScene _gameScene = GD.Load<PackedScene>("res://Scenes/Game/Game.tscn");
	private PackedScene _simpleChangeScene = GD.Load<PackedScene>("res://Scenes/Changes/SimpleChange.tscn");
	private PackedScene _complexChangeScene = GD.Load<PackedScene>("res://Scenes/Changes/ComplexChange.tscn");
	public PackedScene GameScene { get { return _gameScene; } }
	public PackedScene MainScene { get { return _mainScene; } }
	public PackedScene SimpleChangeScene { get { return _simpleChangeScene; } }
	public PackedScene ComplexChangeScene { get { return _complexChangeScene; } }

	private PackedScene _nextScene;
	private ComplexChange _complexChange;

	public PackedScene NextScene { 
		get { return _nextScene; } 
		set { _nextScene = value; } 
		}

	public override void _Ready()
	{
		Instance = this;
		_complexChange = ComplexChangeScene.Instantiate<ComplexChange>();
		AddChild(_complexChange);
	}

	public void ChangeScene(PackedScene scene)
	{
		Instance.NextScene = scene; 
		_complexChange.PlayAnimation();
	}
	public static void LoadNextScene()
	{
		if (Instance._nextScene != null)
		{
			Instance.GetTree().ChangeSceneToPacked(Instance.NextScene);
		}
	}

	public static void LoadGameScene()
	{
		Instance.ChangeScene(Instance.GameScene); 
	}

	public static void LoadMainScene()
	{
		Instance.ChangeScene(Instance.MainScene); 
	}
}
