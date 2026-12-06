using System;
using UnityEngine;

public class NetworkTournamentElement : MonoBehaviour
{
	public MPCategory[] CategoriesAllowed;

	private void Start()
	{
		if (CategoriesAllowed != null && NetworkGameInfo.Instance != null)
		{
			MPCategory currentCategory = NetworkGameInfo.Instance.Category;
			base.gameObject.SetActive(Array.Exists(CategoriesAllowed, (MPCategory element) => element == currentCategory));
		}
	}
}
