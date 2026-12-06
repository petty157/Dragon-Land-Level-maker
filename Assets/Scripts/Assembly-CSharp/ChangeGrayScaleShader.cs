using UnityEngine;

public class ChangeGrayScaleShader : MonoBehaviour
{
	private Material _mat;

	private int _idDragon;

	public Material mat
	{
		get
		{
			return _mat;
		}
		set
		{
			_mat = value;
		}
	}

	private void Start()
	{
		Material material = base.transform.GetMaterial();
		Material material2 = Object.Instantiate(Resources.Load("greyScale")) as Material;
		material2.mainTexture = material.mainTexture;
		base.transform.changeMaterial(material2);
		Animator componentAnimator = PrototypeHelper.getComponentAnimator(base.transform);
		Object.Destroy(componentAnimator.GetComponent<CreatureBlink>());
		componentAnimator.SetTrigger("StaticState");
	}

	public void ReloadShaderColor()
	{
		base.transform.changeMaterial(_mat);
		Animator componentAnimator = PrototypeHelper.getComponentAnimator(base.transform);
		componentAnimator.gameObject.AddComponent<CreatureBlink>();
		Object.Destroy(this);
	}
}
