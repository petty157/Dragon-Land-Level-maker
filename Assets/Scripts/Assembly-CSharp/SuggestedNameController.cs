using UnityEngine;

public class SuggestedNameController : MonoBehaviour
{
	public UILabel label;

	private PopUpChangeName _pcn;

	public void Init(string name, PopUpChangeName pcn)
	{
		_pcn = pcn;
		label.SetText(name);
	}

	public void Submit()
	{
		_pcn.DoSubmitName(label.text);
	}
}
