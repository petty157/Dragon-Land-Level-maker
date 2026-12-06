using System.Collections.Generic;
using UnityEngine;

public class SocialPictureReferenceDownload
{
	private Dictionary<string, Texture> _dicTextures = new Dictionary<string, Texture>();

	public void SetTexture(string id, Texture aText)
	{
		if (_dicTextures.ContainsKey(id))
		{
			_dicTextures[id] = aText;
		}
		else
		{
			_dicTextures.Add(id, aText);
		}
	}

	public Texture GetTexture(string id)
	{
		if (_dicTextures.ContainsKey(id))
		{
			return _dicTextures[id];
		}
		return null;
	}

	public bool IsStored(string id)
	{
		return _dicTextures.ContainsKey(id);
	}

	public void ClearTextures()
	{
		foreach (KeyValuePair<string, Texture> dicTexture in _dicTextures)
		{
			Object.Destroy(dicTexture.Value);
		}
		_dicTextures.Clear();
	}
}
