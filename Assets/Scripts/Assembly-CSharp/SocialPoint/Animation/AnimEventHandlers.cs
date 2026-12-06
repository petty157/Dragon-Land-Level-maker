using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SocialPoint.Animation
{
	public class AnimEventHandlers
	{
		private readonly Dictionary<AnimationClip, List<string>> animDictionary = new Dictionary<AnimationClip, List<string>>();

		private readonly Dictionary<GameObject, List<string>> gameObjectDictionary = new Dictionary<GameObject, List<string>>();

		public bool HasClipEvent(AnimationClip animationClip, string animationString)
		{
			for (int i = 0; i < animDictionary.Count; i++)
			{
				KeyValuePair<AnimationClip, List<string>> keyValuePair = animDictionary.ElementAt(i);
				if (!(keyValuePair.Key == animationClip))
				{
					continue;
				}
				for (int j = 0; j < keyValuePair.Value.Count; j++)
				{
					string text = keyValuePair.Value[j];
					if (text == animationString)
					{
						return true;
					}
				}
			}
			return false;
		}

		public void AddClipEvent(AnimationClip animationClip, string animationString)
		{
			if (!HasClipEvent(animationClip, animationString))
			{
				if (animDictionary.ContainsKey(animationClip))
				{
					List<string> list = animDictionary[animationClip];
					list.Add(animationString);
					animDictionary[animationClip] = list;
				}
				else
				{
					List<string> list2 = new List<string>();
					list2.Add(animationString);
					animDictionary.Add(animationClip, list2);
				}
			}
		}

		public void AddGameObjectEvent(GameObject animObject, string animationString)
		{
			if (gameObjectDictionary.ContainsKey(animObject))
			{
				List<string> list = gameObjectDictionary[animObject];
				if (!list.Contains(animationString))
				{
					list.Add(animationString);
					gameObjectDictionary[animObject] = list;
				}
			}
			else
			{
				List<string> list2 = new List<string>();
				list2.Add(animationString);
				gameObjectDictionary.Add(animObject, list2);
			}
		}

		public List<GameObject> GetGameObjectEvents(string animationString)
		{
			List<GameObject> list = new List<GameObject>();
			for (int i = 0; i < gameObjectDictionary.Count; i++)
			{
				KeyValuePair<GameObject, List<string>> keyValuePair = gameObjectDictionary.ElementAt(i);
				for (int j = 0; j < keyValuePair.Value.Count; j++)
				{
					string text = keyValuePair.Value[j];
					if (text == animationString && !list.Contains(keyValuePair.Key))
					{
						list.Add(keyValuePair.Key);
					}
				}
			}
			return list;
		}
	}
}
