using UnityEngine;

public class GUILifeChange : MonoBehaviour
{
	public UILabel _label;

	private float _deltaVertical = 1f;

	private Vector3 _initialPos;

	private float _fallingTime = 1.5f;

	private float _animTime = 2.5f;

	private float _time;

	public bool LookAtCamera = true;

	public void Init(int damage, float deltaVertical, bool good, bool stayMoreTime = false)
	{
		if (!stayMoreTime)
		{
			_animTime = _fallingTime;
		}
		_label.SetText(damage.ToString());
		_deltaVertical = deltaVertical;
		SetColors(good);
	}

	private void Start()
	{
		_initialPos = base.transform.localPosition;
	}

	private void Update()
	{
		_time += Time.deltaTime;
		base.transform.localPosition = Vector3.Lerp(_initialPos, _initialPos + Vector3.up * _deltaVertical, Mathf.Sqrt(_time / _fallingTime));
		if (_time > _animTime / 2f)
		{
			_label.alpha = Mathf.Lerp(1f, 0f, (_time - _animTime / 3f) / (_animTime / 3f));
		}
		if (_label.alpha <= 0f)
		{
			_label.gameObject.SetActive(false);
		}
		if (LookAtCamera)
		{
			base.transform.LookAt(Camera.main.transform.position);
		}
		if (_time > _animTime)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void SetColors(bool good)
	{
		if (good)
		{
			_label.gradientTop = Color.green;
			_label.gradientBottom = new Color(0f, 1f, 0.5f);
		}
		else
		{
			_label.gradientTop = Color.red;
			_label.gradientBottom = new Color(1f, 0.5f, 0f);
		}
	}
}
