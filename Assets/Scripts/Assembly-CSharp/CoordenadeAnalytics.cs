using UnityEngine;

public class CoordenadeAnalytics
{
	private Vector3 _position = Vector3.zero;

	private Vector3 _positionDragon = Vector3.zero;

	private string _key = string.Empty;

	private string _nameLevel = string.Empty;

	private int _numberHits;

	private bool _isByDeath;

	public Vector3 position
	{
		get
		{
			return _position;
		}
	}

	public string Key
	{
		get
		{
			return _key;
		}
	}

	public string NameLevel
	{
		get
		{
			return _nameLevel;
		}
	}

	public int NumberHits
	{
		get
		{
			return _numberHits;
		}
	}

	public bool IsByDeath
	{
		get
		{
			return _isByDeath;
		}
	}

	public Vector3 PositionDragon
	{
		get
		{
			return _positionDragon;
		}
	}

	public CoordenadeAnalytics(Vector3 position, Vector3 positionDragon, string key, string nameLevel, int numberHits, bool isByDeath)
	{
		_position = position;
		_positionDragon = positionDragon;
		_key = key;
		_nameLevel = nameLevel;
		_numberHits = numberHits;
		_isByDeath = isByDeath;
	}

	public void UpdateHits(int hits)
	{
		_numberHits += hits;
	}
}
