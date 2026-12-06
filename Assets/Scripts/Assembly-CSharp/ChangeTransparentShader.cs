using System.Collections.Generic;
using UnityEngine;

public class ChangeTransparentShader : MonoBehaviour
{
	private struct typeMaterial
	{
		public GameObject mesh;

		public string nameMaterial;

		public Color color;
	}

	private List<typeMaterial> transparentShader = new List<typeMaterial>();

	public void findRecursiveChilds(Transform parent, bool isDragon, Shader shader)
	{
		Renderer component = parent.gameObject.GetComponent<Renderer>();
		if ((bool)component)
		{
			Material[] materials = component.materials;
			Material[] array = materials;
			typeMaterial item = default(typeMaterial);
			foreach (Material material in array)
			{
				bool flag = material.shader.name.Contains("Unlit");
				if (!flag && !material.shader.name.Contains("Diffuse"))
				{
					continue;
				}
				if (!isDragon)
				{
					item.mesh = parent.gameObject;
					item.nameMaterial = material.shader.name;
					item.color = Color.black;
					if (!flag)
					{
						item.color = material.color;
					}
					transparentShader.Add(item);
				}
				material.shader = shader;
				float num = ((!isDragon) ? 0.3f : Mathf.Abs(Mathf.Sin(Time.time * 20f)));
				Color color = new Color(1f, 1f, 1f, num);
				if (isDragon)
				{
					color = new Color(1f, 1f, num, 1f);
				}
				material.SetColor("_Color", color);
			}
		}
		foreach (Transform item2 in parent)
		{
			findRecursiveChilds(item2, isDragon, shader);
		}
	}
}
