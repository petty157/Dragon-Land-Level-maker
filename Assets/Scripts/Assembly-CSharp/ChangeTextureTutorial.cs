using System.Collections.Generic;
using UnityEngine;

public class ChangeTextureTutorial : MonoBehaviour
{
	public List<GameObject> Textures;

	public float MainImageTime;

	public float TimeBetweenImages;

	public float LastImageTime;

	private int _imageRef;

	private float _timeCounter;

	public void ChangeTextures(List<GameObject> text)
	{
		for (int i = 0; i < Textures.Count; i++)
		{
			Object.Destroy(Textures[i]);
		}
		Textures.Clear();
		for (int j = 0; j < text.Count; j++)
		{
			GameObject item = Object.Instantiate(text[j]);
			Textures.Add(item);
			Textures[j].transform.parent = base.transform;
			Textures[j].transform.localScale = Vector3.one;
			Textures[j].transform.localPosition = Vector3.zero;
			Textures[j].SetActive(false);
		}
		if (Textures.Count > 0)
		{
			Textures[0].SetActive(true);
		}
	}

	public void RemoveScreens()
	{
		for (int i = 0; i < Textures.Count; i++)
		{
			Object.Destroy(Textures[i]);
		}
		Textures.Clear();
	}

	private void ChangeScreenTutorial(int index)
	{
		for (int i = 0; i < Textures.Count; i++)
		{
			Textures[i].SetActive(false);
		}
		Textures[index].SetActive(true);
	}

	private void Update()
	{
		_timeCounter += Time.fixedDeltaTime;
		if (Textures.Count <= 0)
		{
			return;
		}
		if (_imageRef == 0)
		{
			if (_timeCounter > MainImageTime)
			{
				_imageRef = (_imageRef + 1) % Textures.Count;
				_timeCounter = 0f;
				ChangeScreenTutorial(_imageRef);
			}
		}
		else if (_imageRef == Textures.Count - 1)
		{
			if (_timeCounter > LastImageTime)
			{
				_imageRef = (_imageRef + 1) % Textures.Count;
				_timeCounter = 0f;
				ChangeScreenTutorial(_imageRef);
			}
		}
		else if (_timeCounter > TimeBetweenImages)
		{
			_imageRef = (_imageRef + 1) % Textures.Count;
			_timeCounter = 0f;
			ChangeScreenTutorial(_imageRef);
		}
	}
}
