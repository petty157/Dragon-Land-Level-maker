using System.Collections.Generic;
using SocialPoint.Animation;
using UnityEngine;

namespace DS.Common.GUI
{
	[RequireComponent(typeof(UIScrollView))]
	public class UIScrollViewElementTransformModifier : MonoBehaviour
	{
		private UIScrollView _scrollView;

		private bool _isHorizontalMovement;

		public GameObject cellParent;

		public Vector3 TransformCenterPosition = new Vector3(0f, 0f, 0f);

		public float MinOffsetModifierDistance;

		public float MaxOffsetModifierDistance = 300f;

		public Vector3 AbsoluteOffsetModifierMagnitude = new Vector3(100f, 0f);

		public Vector3 BaseAbsoluteOffsetModifierMagnitude = Vector3.zero;

		public Vector3 OffsetModifierMagnitude = Vector3.zero;

		public Vector3 BaseOffsetModifierMagnitude = new Vector3(0f, -100f);

		public float MinScaleModifierDistance;

		public float MaxScaletModifierDistance = 200f;

		public float ScaleModifierMagnitude = 2f;

		public float BaseScaleModifierMagnitude = 1f;

		public EasingCurves.EaseType AbsoluteOffsetEaseType = EasingCurves.EaseType.linear;

		public EasingCurves.EaseType OffsetEaseType = EasingCurves.EaseType.easeOutSine;

		public EasingCurves.EaseType ScaleEaseType = EasingCurves.EaseType.easeOutSine;

		private Dictionary<Transform, Vector3> _startPositions;

		private void Awake()
		{
			_scrollView = GetComponent<UIScrollView>();
			_startPositions = new Dictionary<Transform, Vector3>();
		}

		private void Start()
		{
			if (_scrollView.movement != UIScrollView.Movement.Horizontal && _scrollView.movement != UIScrollView.Movement.Vertical)
			{
				Object.Destroy(this);
			}
			else
			{
				_isHorizontalMovement = _scrollView.movement == UIScrollView.Movement.Horizontal;
			}
		}

		public void ResetStartPositions()
		{
			foreach (Transform item in _scrollView.transform)
			{
				Vector3 value;
				if (_startPositions.TryGetValue(item, out value))
				{
					item.localPosition = value;
				}
			}
			_startPositions.Clear();
		}

		private void LateUpdate()
		{
			foreach (Transform item in cellParent.transform)
			{
				if (!(item.name == "DraggableSurface"))
				{
					Transform transform2 = item;
					if (transform2.GetComponent<UIDragScrollView>() != null)
					{
						transform2 = item.GetChild(0);
					}
					Vector3 value;
					if (!_startPositions.TryGetValue(item, out value))
					{
						_startPositions[item] = item.localPosition;
						value = item.localPosition;
					}
					Vector3 vector = TransformCenterPosition - (value + _scrollView.transform.localPosition);
					float num = ((!_isHorizontalMovement) ? vector.y : vector.x);
					float num2 = ((!(num < 0f)) ? 1f : (-1f));
					float value2 = 1f - Mathf.Clamp(Mathf.Abs(num), MinOffsetModifierDistance, MaxOffsetModifierDistance) / (MaxOffsetModifierDistance - MinOffsetModifierDistance);
					float t = EasingCurves.applyEasingCurve(0f, 1f, value2, OffsetEaseType);
					float t2 = EasingCurves.applyEasingCurve(0f, 1f, value2, AbsoluteOffsetEaseType);
					item.transform.localPosition = value + Vector3.Lerp(BaseAbsoluteOffsetModifierMagnitude, AbsoluteOffsetModifierMagnitude, t2) + num2 * Vector3.Lerp(BaseOffsetModifierMagnitude, OffsetModifierMagnitude, t);
					float value3 = 1f - Mathf.Clamp(Mathf.Abs(num), MinScaleModifierDistance, MaxScaletModifierDistance) / (MaxScaletModifierDistance - MinScaleModifierDistance);
					transform2.localScale = Vector3.one * EasingCurves.applyEasingCurve(BaseScaleModifierMagnitude, ScaleModifierMagnitude, value3, ScaleEaseType);
				}
			}
		}
	}
}
