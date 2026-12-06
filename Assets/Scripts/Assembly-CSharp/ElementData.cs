public class ElementData
{
	public int IdElement { get; private set; }

	public string Name { get; private set; }

	public string NamePrefabGUI { get; private set; }

	public string NamePrefabGame { get; private set; }

	public ElementData(int id, string name, string namePrefabGUI, string namePrefabGame)
	{
		IdElement = id;
		Name = name;
		NamePrefabGUI = namePrefabGUI;
		NamePrefabGame = namePrefabGame;
	}
}
