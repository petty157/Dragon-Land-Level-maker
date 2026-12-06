using UnityEngine;

public class TooltipResize : MonoBehaviour
{
	private const float MaxTime = 1f;

	public Camera cam;

	private Vector3 _scale;

	public float ZoomOut = 0.45f;

	private void Start()
	{
		if (cam == null)
		{
			cam = Camera.main;
			ZoomOut = GameData.Instance.GetGlobalSettingsByKey("nodemap_zoom_out", ZoomOut);
		}
		_scale = base.transform.localScale;
	}

	private void Update()
	{
		if ((bool)cam)
		{
			float num = 1f - cam.orthographicSize / ZoomOut;
			base.transform.localScale = _scale - _scale * num;
		}
	}
}
