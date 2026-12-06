using System.Collections.Generic;

public class DialogsLevelBossesData
{
	private List<DialogBoss> DialogsBoss = new List<DialogBoss>();

	public int IdLevel { get; private set; }

	public string NameBoss { get; private set; }

	public float ScaleFactor { get; private set; }

	public int CountDialogsBoss
	{
		get
		{
			return DialogsBoss.Count;
		}
	}

	public DialogsLevelBossesData(int id, string nameBoss, float scaleFactor)
	{
		IdLevel = id;
		NameBoss = nameBoss;
		ScaleFactor = scaleFactor;
	}

	public void AddDialog(string speakerS, string text)
	{
		DialogsBoss.Add(new DialogBoss(speakerS, text));
	}

	public DialogBoss GetDialogBoss(int id)
	{
		if (id >= DialogsBoss.Count)
		{
			return null;
		}
		return DialogsBoss[id];
	}
}
