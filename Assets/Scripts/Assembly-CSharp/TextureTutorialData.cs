using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TextureTutorialData
{
	public List<GameObject> texturesToPass = new List<GameObject>();

	public float MainImageTime = 0.75f;

	public float TimeBetweenImages = 0.75f;

	public float LastImageTime = 0.75f;
}
