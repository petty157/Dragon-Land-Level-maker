public class GoalsData
{
	public int Id { get; private set; }

	public string Text { get; private set; }

	public string SpriteName { get; private set; }

	public GoalsData(int id, string text, string spriteName)
	{
		Id = id;
		SpriteName = ((!(spriteName == "-")) ? spriteName : string.Empty);
		Text = ((!(text == "-")) ? text : string.Empty);
	}
}
