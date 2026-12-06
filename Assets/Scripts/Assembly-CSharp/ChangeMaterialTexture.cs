using UnityEngine;

public class ChangeMaterialTexture : MonoBehaviour
{
	public Material MyMaterial;

	public Texture2D NewTexture;

	private void Start()
	{
		Material material = Object.Instantiate(MyMaterial);
		material.mainTexture = NewTexture;
		MeshRenderer component = GetComponent<MeshRenderer>();
		Material[] materials = component.materials;
		Material[] array = new Material[materials.Length];
		for (int i = 0; i < materials.Length; i++)
		{
			if (materials[i].name.Contains(MyMaterial.name))
			{
				array[i] = material;
			}
			else
			{
				array[i] = component.materials[i];
			}
		}
		component.materials = array;
	}
}
