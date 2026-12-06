using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

public class MultiplayerBoosterChances
{
	private List<Dictionary<NetworkBoosterType, float>> _chances = new List<Dictionary<NetworkBoosterType, float>>();

	public MultiplayerBoosterChances()
	{
		for (int i = 0; i < 4; i++)
		{
			_chances.Add(new Dictionary<NetworkBoosterType, float>());
		}
	}

	public NetworkBoosterType GetBoosterForPosition(int position)
	{
		if (position >= 0 && position < _chances.Count)
		{
			float num = Random.Range(0f, 100f);
			ICollection<NetworkBoosterType> keys = _chances[position].Keys;
			foreach (NetworkBoosterType item in keys)
			{
				float num2 = _chances[position][item];
				if (num <= num2)
				{
					return item;
				}
				num -= _chances[position][item];
			}
		}
		Debug.LogError("Error getting booster type by position : " + position);
		return NetworkBoosterType.MISSILE;
	}

	public void SetRawData(int position, AttrDic rawDict)
	{
		float num = 0f;
		ICollection<string> keys = rawDict.Keys;
		foreach (string item in keys)
		{
			float num2 = rawDict.GetValue(item).ToFloat();
			_chances[position][NetworkPowerUp.GetBoosterByString(item)] = num2;
			num += num2;
		}
		if (num < 100f)
		{
			Debug.LogError("The chances for position " + position + " must have a total chance of 100");
		}
	}
}
