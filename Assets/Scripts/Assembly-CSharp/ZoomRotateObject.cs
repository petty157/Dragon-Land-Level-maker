using UnityEngine;

public class ZoomRotateObject : MonoBehaviour
{
	private const float kElasticity = 0.9f;

	public float MaxScale = 1.6f;

	public float MinScale = 0.6f;

	public float MaxValue = 0.2f;

	public float VelocityRotation = 120f;

	public float VelocityScale = 0.5f;

	public bool HaveToRotate = true;

	private float _endScale;

	private Vector3 _localScale;

	public Camera cam;

	public bool LockCamera;

	private Vector3 _lastMousePos;
	private bool _isMouseDragging;

	private void Start()
	{
		EnsureCamera();
		_localScale = base.transform.localScale;
		_endScale = _localScale.x;
	}

	private void EnsureCamera()
	{
		if (cam == null)
		{
			cam = Camera.main;
		}
		if (cam == null && UICamera.currentCamera != null)
		{
			cam = UICamera.currentCamera;
		}
		if (cam == null)
		{
			Camera[] cams = Camera.allCameras;
			for (int i = 0; i < cams.Length; i++)
			{
				if (cams[i] != null && cams[i].isActiveAndEnabled)
				{
					cam = cams[i];
					break;
				}
			}
		}
	}

	private void Update()
	{
		if ((bool)TutorialManager.Instance && TutorialManager.Instance.IsTutorialActive())
		{
			return;
		}

		if (HaveToRotate)
		{
			Rotate();
		}

		Zoom();

		base.transform.localScale = Vector3.one * Mathf.Lerp(base.transform.localScale.x, _endScale, 0.9f);
	}

	private bool IsPointerOverBlockingUI(Vector3 screenPos)
	{
		// Don't rotate if clicking on interactive UI buttons (e.g. Upgrade button, back button, close button)
		if (UICamera.hoveredObject != null)
		{
			GameObject ho = UICamera.hoveredObject;
			if (ho.GetComponent<UIButton>() != null || 
			    ho.name.Contains("Button") ||
			    ho.name.Contains("Arrow"))
			{
				return true;
			}
		}

		EnsureCamera();
		if (cam != null)
		{
			Ray ray = cam.ScreenPointToRay(screenPos);
			RaycastHit hitInfo;
			if (Physics.Raycast(ray, out hitInfo) && hitInfo.collider != null)
			{
				if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("GUILevel3"))
				{
					if (hitInfo.collider.gameObject.name.Contains("Cell") || hitInfo.collider.gameObject.name.Contains("Scroll"))
					{
						return true;
					}
				}
			}
		}

		// When LockCamera is set (bottom selector open), dragon is rotated only by dragging above bottom bar
		if (LockCamera && screenPos.y < Screen.height * 0.32f)
		{
			return true;
		}

		return false;
	}

	public bool CheckPositionOnUI(Vector3 position)
	{
		return IsPointerOverBlockingUI(position);
	}

	private void Rotate()
	{
		// Touch handling (Mobile)
		if (Input.touchCount == 1)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase == TouchPhase.Moved && !IsPointerOverBlockingUI(touch.position))
			{
				base.transform.Rotate(Vector3.up, -touch.deltaPosition.x * Time.deltaTime * VelocityRotation, Space.World);
			}
			return;
		}

		// Mouse handling (PC / Editor / Standalone)
		if (Input.GetMouseButtonDown(0))
		{
			if (!IsPointerOverBlockingUI(Input.mousePosition))
			{
				_isMouseDragging = true;
				_lastMousePos = Input.mousePosition;
			}
			else
			{
				_isMouseDragging = false;
			}
		}
		else if (Input.GetMouseButton(0) && _isMouseDragging)
		{
			Vector3 curPos = Input.mousePosition;
			Vector3 delta = curPos - _lastMousePos;
			_lastMousePos = curPos;

			if (Mathf.Abs(delta.x) > 0.01f)
			{
				base.transform.Rotate(Vector3.up, -delta.x * Time.deltaTime * VelocityRotation * 3f, Space.World);
			}
		}
		else if (Input.GetMouseButtonUp(0))
		{
			_isMouseDragging = false;
		}
	}

	private void Zoom()
	{
		// Touch pinch zoom (Mobile)
		if (Input.touchCount == 2)
		{
			Touch touch = Input.GetTouch(0);
			Touch touch2 = Input.GetTouch(1);
			if (touch.phase == TouchPhase.Moved || touch2.phase == TouchPhase.Moved)
			{
				Vector2 vector = touch.position - touch.deltaPosition;
				Vector2 vector2 = touch2.position - touch2.deltaPosition;
				float magnitude = (vector - vector2).magnitude;
				float magnitude2 = (touch.position - touch2.position).magnitude;
				float num = magnitude - magnitude2;
				_endScale += (0f - num) * _localScale.x * Time.deltaTime * VelocityScale;
				_endScale = Mathf.Max(MinScale * _localScale.x, Mathf.Min(MaxScale * _localScale.x, _endScale));
			}
			return;
		}

		// Mouse wheel zoom (PC)
		float scroll = Input.GetAxis("Mouse ScrollWheel");
		if (Mathf.Abs(scroll) > 0.001f && !IsPointerOverBlockingUI(Input.mousePosition))
		{
			_endScale += scroll * _localScale.x * 2.5f;
			_endScale = Mathf.Max(MinScale * _localScale.x, Mathf.Min(MaxScale * _localScale.x, _endScale));
		}
	}
}