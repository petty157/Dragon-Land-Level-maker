using System;

public class SkinsDragon
{
	public const int DefaultDragonSkinId = 0;

	private int _dragonID;

	private int _skinID;

	private int _skinUnique;

	private CostDragon _cost;

	private DragonBonusEffects _bonusType;

	private float _bonus;

	private string _prefab;

	private string _shader;

	private string _secondaryTexture;

	private string _texture;

	private string _thumb;

	private string _name;

	private DragonTier _tier;

	private float _overBright;

	private float _reflectionAmount;

	private string _secondaryShader;

	private bool _inStore;

	public int DragonID
	{
		get
		{
			return _dragonID;
		}
	}

	public int SkinID
	{
		get
		{
			return _skinID;
		}
	}

	public int SkinUniqueID
	{
		get
		{
			return _skinUnique;
		}
	}

	public CostDragon Cost
	{
		get
		{
			return _cost;
		}
	}

	public DragonBonusEffects BonusType
	{
		get
		{
			return _bonusType;
		}
	}

	public float Bonus
	{
		get
		{
			return _bonus;
		}
	}

	public string Prefab
	{
		get
		{
			return _prefab;
		}
	}

	public string Texture
	{
		get
		{
			return _texture;
		}
	}

	public string Shader
	{
		get
		{
			return _shader;
		}
	}

	public string SecondaryTexture
	{
		get
		{
			return _secondaryTexture;
		}
	}

	public string SecondaryShader
	{
		get
		{
			return _secondaryShader;
		}
	}

	public string Thumb
	{
		get
		{
			return _thumb;
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
	}

	public DragonTier Tier
	{
		get
		{
			return _tier;
		}
	}

	public float OverBright
	{
		get
		{
			return _overBright;
		}
	}

	public float ReflectionAmount
	{
		get
		{
			return _reflectionAmount;
		}
	}

	public bool InStore
	{
		get
		{
			return _inStore;
		}
	}

	public SkinsDragon(int idDragon, int idSkin, CostDragon costD, string type, float bonus, string prefab, string texture, string shader, string secondaryTexture, string thumb, string name, int skinUnique, int tier, float overBright, float reflectionAmount, string secondaryShader, bool inStore)
	{
		_dragonID = idDragon;
		_skinID = idSkin;
		_cost = costD;
		_bonusType = (DragonBonusEffects)(int)Enum.Parse(typeof(DragonBonusEffects), type.ToUpper());
		_bonus = bonus;
		_prefab = prefab;
		_texture = texture;
		_shader = shader;
		_secondaryTexture = secondaryTexture;
		_thumb = thumb;
		_name = name;
		_skinUnique = skinUnique;
		_tier = (DragonTier)tier;
		_overBright = overBright;
		_reflectionAmount = reflectionAmount;
		_secondaryShader = secondaryShader;
		_inStore = inStore;
	}

	public float GetSkinBonus()
	{
		return Bonus * 100f;
	}
}
