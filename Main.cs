using Godot;
using Godot.Collections;

public partial class Main : Node2D
{
	[Export]
	public BoxContainer List;
	[Export]
	public Button button;
	private Array JsonArray;
	private readonly PackedScene QUESIOTN =
		ResourceLoader.Load<PackedScene>("res://question.tscn");
	private readonly PackedScene OPTION =
		ResourceLoader.Load<PackedScene>("res://option.tscn");

	private RandomNumberGenerator random = new RandomNumberGenerator();

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		button.Pressed += test;
		FileAccess file = FileAccess.Open("res://questions.json", FileAccess.ModeFlags.Read);
		string text = file.GetAsText();
		JsonArray = Json.ParseString(text).AsGodotArray();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void test()
	{
		int MyRandomNumber = random.RandiRange(0, JsonArray.Count);

		Dictionary MyQuestion = JsonArray[MyRandomNumber].AsGodotDictionary();
		Label _questionIns = (Label)QUESIOTN.Instantiate();
		Array options = MyQuestion["answers"].AsGodotArray();
		_questionIns.Text = (string)MyQuestion["question"];
		remove_all_children(List);
		List.AddChild(_questionIns);
		foreach (var option in options)
		{
			Label _answerIns = (Label)OPTION.Instantiate();
			_answerIns.Text = (string)option;
			List.AddChild(_answerIns);
		}
	}	

	private void remove_all_children(Node node) {
		foreach (var child in node.GetChildren())
		{
			child.QueueFree();
		}
	}
}
