using UnityEngine;

public class SingleBreakableBlock : BreakableBlock
{
	public string ParticlesToSpawn;

	public override void Break()
	{
		if (!_broken)
		{
			_broken = true;
			Object.Destroy(GetComponent<Renderer>());
			Object.Destroy(_collider);
			Object.Destroy(Object.Instantiate(Resources.Load(ParticlesToSpawn), base.transform.position, base.transform.rotation), 5f);
			Object.Destroy(base.gameObject, 2f);
		}
	}
}
