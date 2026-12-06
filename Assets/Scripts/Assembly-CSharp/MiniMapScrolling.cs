using UnityEngine;

public class MiniMapScrolling : MonoBehaviour
{
	private const float relativeErrorX = 10f;

	private const float relativeErrorY = 5f;

	private const float minScaleZoom = 0.5f;

	private const float maxScaleZoom = 1.5f;

	public GameObject MiniMap;

	public GameObject redPoint;

	private Vector2 maxPositionMapDefault = new Vector2(333f, -222f);

	private Vector2 minPositionMapDefault = new Vector2(-331f, 231f);

	private GameObject _player;

	private Vector2 _maxPositionMap;

	private Vector2 _minPositionMap;

	private Vector2 _maxPositionPlayer = new Vector2(8.09f, 91f);

	private Vector2 _minPositionPlayer = new Vector2(80.76f, 5.8145f);

	private void Start()
	{
		_player = GameObject.FindGameObjectWithTag("Player");
		_maxPositionMap = maxPositionMapDefault;
		_minPositionMap = minPositionMapDefault;
		MiniMap.transform.localScale *= 0.25f;
		_maxPositionMap *= 0.25f;
		_minPositionMap *= 0.25f;
		redPoint.transform.localScale *= 0.25f;
	}

	private void Update()
	{
		Vector3 localPosition = MiniMap.transform.localPosition;
		Vector3 position = _player.transform.position;
		Vector3 eulerAngles = _player.transform.rotation.eulerAngles;
		redPoint.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f - eulerAngles.y + 180f));
		localPosition.y = _minPositionMap.y + (position.z - _minPositionPlayer.y) * (_maxPositionMap.y - _minPositionMap.y) / (_maxPositionPlayer.y - _minPositionPlayer.y);
		localPosition.x = _minPositionMap.x + (position.x - _minPositionPlayer.x) * (_maxPositionMap.x - _minPositionMap.x) / (_maxPositionPlayer.x - _minPositionPlayer.x);
		float a = 5f - 5f * ((localPosition.y - _minPositionMap.y) / (_maxPositionMap.y - _minPositionMap.y));
		localPosition.y += Mathf.Max(a, 0f);
		a = 10f - 10f * ((localPosition.x - _minPositionMap.x) / (_maxPositionMap.x - _minPositionMap.x));
		localPosition.x -= Mathf.Max(a, 0f);
		MiniMap.transform.localPosition = localPosition;
		checkZoom();
	}

	private void checkZoom()
	{
		if (Input.GetKeyDown(KeyCode.Plus))
		{
			MiniMap.transform.localScale *= 2f;
			_maxPositionMap *= 2f;
			_minPositionMap *= 2f;
			redPoint.transform.localScale *= 2f;
		}
		else if (Input.GetKeyDown(KeyCode.Minus))
		{
			MiniMap.transform.localScale /= 2f;
			_maxPositionMap /= 2f;
			_minPositionMap /= 2f;
			redPoint.transform.localScale /= 2f;
		}
		if (Input.touchCount != 2)
		{
			return;
		}
		Touch touch = Input.GetTouch(0);
		Touch touch2 = Input.GetTouch(1);
		Vector2 vector = touch.position - touch.deltaPosition;
		Vector2 vector2 = touch2.position - touch2.deltaPosition;
		float magnitude = (vector - vector2).magnitude;
		float magnitude2 = (touch.position - touch2.position).magnitude;
		float num = magnitude - magnitude2;
		if (touch.position.y / (float)Screen.height > 0.5f && touch2.position.y / (float)Screen.height > 0.5f && touch.position.x / (float)Screen.width < 0.5f && touch2.position.x / (float)Screen.width < 0.5f)
		{
			if (num > 0f && MiniMap.transform.localScale.x < 1.5f)
			{
				applyScale(num);
			}
			else if (num < 0f && MiniMap.transform.localScale.x > 0.5f)
			{
				applyScale(num);
			}
		}
	}

	private void applyScale(float scale)
	{
		scale = ((!(scale > 0f)) ? Mathf.Max(scale, -1.25f) : Mathf.Min(scale, 1.25f));
		if (scale < 0f)
		{
			scale += 0.2f;
			scale = -1f / scale;
		}
		else
		{
			scale -= 0.2f;
		}
		MiniMap.transform.localScale *= scale;
		_maxPositionMap *= scale;
		_minPositionMap *= scale;
		redPoint.transform.localScale *= scale;
		if (MiniMap.transform.localScale.x < 0.5f)
		{
			MiniMap.transform.localScale = 0.5f * Vector3.one;
			_maxPositionMap = maxPositionMapDefault * 0.5f;
			_minPositionMap = minPositionMapDefault * 0.5f;
			redPoint.transform.localScale = 0.5f * Vector3.one;
		}
		else if (MiniMap.transform.localScale.x > 1.5f)
		{
			MiniMap.transform.localScale = 1.5f * Vector3.one;
			_maxPositionMap = maxPositionMapDefault * 1.5f;
			_minPositionMap = minPositionMapDefault * 1.5f;
			redPoint.transform.localScale = 1.5f * Vector3.one;
		}
	}
}
