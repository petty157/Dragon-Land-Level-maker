using System;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	public class IPopupCrossPromoController : MonoBehaviour
	{
		protected CrossPromotionManager _cpm;

		public GameObject CellPrefab;

		public GameObject ActivityView;

		protected static int _iphone4Margin = 47;

		protected static int _defaultMargin = 135;

		protected static float _originalPopupWidth = 866f;

		protected static float _originalPopupHeight = 584f;

		protected static float _originalCellWidth = 804f;

		protected static float _originalCellHeight = 296f;

		private Action _closeCallback;

		private long _timeOpened;

		public float CellWidth { get; protected set; }

		public float CellHeight { get; protected set; }

		public float Margin { get; protected set; }

		public virtual void Init(CrossPromotionManager crossPromoManager, Action closeCallback)
		{
			_cpm = crossPromoManager;
			_closeCallback = closeCallback;
			_timeOpened = TimeUtils.Timestamp;
			ActivityView.SetActive(false);
			Vector2 screenSize = GetScreenSize();
			Vector2 popupSize = GetPopupSize();
			float num = 1.5f;
			float num2 = screenSize.x / screenSize.y;
			Margin = ((num != num2) ? _defaultMargin : _iphone4Margin);
			SetSize();
			SetPopupSize();
			if (!CheckIfFits(screenSize.x, screenSize.y, popupSize.x, popupSize.y))
			{
				SetPopupSize();
			}
			CreateCells();
			_cpm.SendPopupImpressedEvent();
		}

		public virtual void SetSize()
		{
			CellWidth = _originalCellWidth - Margin;
			CellHeight = _originalCellWidth / _cpm.Data.aspectRatio;
		}

		public virtual void SetPopupSize()
		{
		}

		public virtual Vector2 GetScreenSize()
		{
			return Vector2.zero;
		}

		public virtual Vector2 GetPopupSize()
		{
			return Vector2.zero;
		}

		public bool CheckIfFits(float screenWidth, float screenHeight, float finalWidth, float finalHeight)
		{
			float num = screenWidth - finalWidth;
			float num2 = screenHeight - finalHeight;
			if (num < 0f || num2 < 0f)
			{
				if (num < num2)
				{
					CellWidth = _originalCellWidth + num - Margin;
					CellHeight = (_originalCellWidth - Margin + num) / _cpm.Data.aspectRatio;
				}
				else
				{
					CellHeight = (_originalCellWidth - Margin) / _cpm.Data.aspectRatio + num2;
					CellWidth = CellHeight * _cpm.Data.aspectRatio;
				}
				return false;
			}
			return true;
		}

		protected virtual void CreateCells()
		{
		}

		public void OnClose()
		{
			_cpm.SendPopupClosedEvent(TimeUtils.Timestamp - _timeOpened);
			if (_closeCallback != null)
			{
				_closeCallback();
			}
			_cpm.DisposePopupTextures();
		}

		public void SetActivityView(bool active)
		{
			ActivityView.SetActive(active);
		}
	}
}
