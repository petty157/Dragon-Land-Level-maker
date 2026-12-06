using System.Collections.Generic;
using SocialPoint.ObjectPool;
using UnityEngine;

public class testParticles : MonoBehaviour
{
	public UILabel label;

	public float TimetoShow = 0.5f;

	private int _counter;

	private float _timer;

	private List<ParticleManager.ParticleType> _particles = new List<ParticleManager.ParticleType>();

	private void Start()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.COIN).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.GET_OBJECT_COIN).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.EGG).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ITEM).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.COMBO).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BURNING_ENEMIES).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ENEMY_DIE).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ENEMY_STARS1).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FIREBALL_SHOT).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FIREBALL).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FIREBALL_EXPLOSION).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FRUIT_GUI).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.CANNON_WALL_SHOT).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.CANNON_WALL_BALL).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.SPAWN).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BOOSTERTAKEN).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FLAME).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FLAME_BIG).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.EARTH_SPECIALATTACK).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.METAL_SPECIALATTACK).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PLANT_SPECIALATTACK1).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PLANT_SPECIALATTACK2).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PIRATE).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PHARAOH_SPECIALATTACK).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.LIGHT).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BLIZZARD_SPECIALATTACK).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ICE).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BOUNCING_FIREBALL).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BOUNCING_FIREBALL_EXPLOSION).CreatePool(1);
		_particles.Add(ParticleManager.ParticleType.COIN);
		_particles.Add(ParticleManager.ParticleType.GET_OBJECT_COIN);
		_particles.Add(ParticleManager.ParticleType.EGG);
		_particles.Add(ParticleManager.ParticleType.ITEM);
		_particles.Add(ParticleManager.ParticleType.COMBO);
		_particles.Add(ParticleManager.ParticleType.BURNING_ENEMIES);
		_particles.Add(ParticleManager.ParticleType.ENEMY_DIE);
		_particles.Add(ParticleManager.ParticleType.ENEMY_STARS1);
		_particles.Add(ParticleManager.ParticleType.FIREBALL_SHOT);
		_particles.Add(ParticleManager.ParticleType.FIREBALL);
		_particles.Add(ParticleManager.ParticleType.FIREBALL_EXPLOSION);
		_particles.Add(ParticleManager.ParticleType.FRUIT_GUI);
		_particles.Add(ParticleManager.ParticleType.CANNON_WALL_SHOT);
		_particles.Add(ParticleManager.ParticleType.CANNON_WALL_BALL);
		_particles.Add(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION);
		_particles.Add(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR);
		_particles.Add(ParticleManager.ParticleType.SPAWN);
		_particles.Add(ParticleManager.ParticleType.BOOSTERTAKEN);
		_particles.Add(ParticleManager.ParticleType.FLAME);
		_particles.Add(ParticleManager.ParticleType.FLAME_BIG);
		_particles.Add(ParticleManager.ParticleType.EARTH_SPECIALATTACK);
		_particles.Add(ParticleManager.ParticleType.METAL_SPECIALATTACK);
		_particles.Add(ParticleManager.ParticleType.PLANT_SPECIALATTACK1);
		_particles.Add(ParticleManager.ParticleType.PLANT_SPECIALATTACK2);
		_particles.Add(ParticleManager.ParticleType.PIRATE);
		_particles.Add(ParticleManager.ParticleType.PHARAOH_SPECIALATTACK);
		_particles.Add(ParticleManager.ParticleType.LIGHT);
		_particles.Add(ParticleManager.ParticleType.BLIZZARD_SPECIALATTACK);
		_particles.Add(ParticleManager.ParticleType.ICE);
		_particles.Add(ParticleManager.ParticleType.BOUNCING_FIREBALL);
		_particles.Add(ParticleManager.ParticleType.BOUNCING_FIREBALL_EXPLOSION);
	}

	private void Update()
	{
		if (_counter < _particles.Count - 1)
		{
			_timer += Time.deltaTime;
			if (_timer >= TimetoShow)
			{
				InstantiateParticles();
				_counter++;
				_timer = 0f;
			}
		}
		else
		{
			label.text = string.Empty;
		}
	}

	private void InstantiateParticles()
	{
		if (!ParticleManager.Instance.ParticleDict.ContainsKey(_particles[_counter]))
		{
			return;
		}
		label.text = ParticleManager.Instance.ParticleDict[_particles[_counter]].ToString();
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(_particles[_counter], Vector3.zero, Quaternion.identity);
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!componentsInChildren[i].gameObject.activeSelf)
			{
				continue;
			}
			Material[] materials = componentsInChildren[i].materials;
			for (int j = 0; j < materials.Length; j++)
			{
				if (materials[j].mainTexture == null)
				{
					Debug.LogWarning(label.text + " - (rend) " + componentsInChildren[i].name + " - (mat) " + materials[j].name + " - has no texture");
				}
			}
		}
	}
}
