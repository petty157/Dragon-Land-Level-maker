using UnityEngine;

public class ScreenResolution
{
	public enum deviceSize
	{
		UNKNOWN = 0,
		MOBILE = 1,
		TABLET_MINI = 2,
		TABLET = 3
	}

	private const float kMaxSizeForMobile = 3.8f;

	private const float kMaxSizeForTabletMini = 5f;

	private const float kAspectRatioBaseMobile = 1.5f;

	private const float kAspectRatioBaseTablet = 1.3f;

	private const float kAspectRatioPanoramic = 1.6f;

	private const float kWidthResolutionDefault = 1334f;

	private const float kHeightResolutionDefault = 750f;

	private float _screenResolutionWidth;

	private float _screenResolutionHeight;

	private float _screenResolutionDefaultWidth;

	private float _screenResolutionDefaultHeight;

	private float _screenDPI;

	private float _aspectRatio;

	private static ScreenResolution _screenResolution;

	public static ScreenResolution Instance
	{
		get
		{
			if (_screenResolution == null)
			{
				_screenResolution = new ScreenResolution();
			}
			return _screenResolution;
		}
	}

	public float DeviceHeight
	{
		get
		{
			return _screenResolutionHeight / _screenDPI;
		}
	}

	public deviceSize DeviceSize
	{
		get
		{
			if (IsMobile)
			{
				return deviceSize.MOBILE;
			}
			if (IsTabletMini)
			{
				return deviceSize.TABLET_MINI;
			}
			if (IsTablet)
			{
				return deviceSize.TABLET;
			}
			return deviceSize.UNKNOWN;
		}
	}

	public bool IsMobile
	{
		get
		{
			return DeviceHeight < 3.8f;
		}
	}

	public bool IsTabletMini
	{
		get
		{
			return DeviceHeight >= 3.8f && DeviceHeight < 5f;
		}
	}

	public bool IsTablet
	{
		get
		{
			return DeviceHeight >= 5f;
		}
	}

	public bool IsDifferentThanMobile
	{
		get
		{
			return DeviceHeight >= 3.8f;
		}
	}

	public bool IsAspectRatioBaseMobile
	{
		get
		{
			return _aspectRatio >= 1.5f;
		}
	}

	public bool IsAspectRatioBaseTablet
	{
		get
		{
			return _aspectRatio < 1.5f;
		}
	}

	public bool IsAspectRatioPanoramic
	{
		get
		{
			return _aspectRatio >= 1.6f;
		}
	}

	public bool IsLowResolution
	{
		get
		{
			return !RenderData.CheckIfHD();
		}
	}

	public float AspectRatio
	{
		get
		{
			return _aspectRatio;
		}
	}

	public float GetScreenResolutionDefaultWidth
	{
		get
		{
			return _screenResolutionDefaultWidth;
		}
	}

	public float GetScreenResolutionDefaultHeight
	{
		get
		{
			return _screenResolutionDefaultHeight;
		}
	}

	public int GetScreenResolutionWidth
	{
		get
		{
			return (int)_screenResolutionWidth;
		}
	}

	public int GetScreenResolutionHeight
	{
		get
		{
			return (int)_screenResolutionHeight;
		}
	}

	public float GetScreenDPI
	{
		get
		{
			return _screenDPI;
		}
	}

	private ScreenResolution()
	{
		_screenResolutionWidth = Screen.width;
		_screenResolutionHeight = Screen.height;
		_screenDPI = Screen.dpi;
		_screenResolutionDefaultWidth = 1334f;
		_screenResolutionDefaultHeight = 750f;
		_aspectRatio = Mathf.Round(_screenResolutionWidth / _screenResolutionHeight * 10f) / 10f;
	}

	public float GetFactorToMoveInScreenHeight()
	{
		return _screenResolutionDefaultHeight / _screenResolutionHeight;
	}

	public float GetFactorToMoveInScreenWidth()
	{
		return _screenResolutionDefaultWidth / _screenResolutionWidth;
	}
}
