using System;

public class NavigationUIData
{
	private string _nameButton;

	private string _left;

	private string _right;

	private string _up;

	private string _down;

	private bool _generic;

	private string _nameSpecificButton;

	private TypeButtonNavigationEnum _typeButton;

	private bool _firstClick;

	private float _scrollviewOffset;

	private TypeHightLightEnum _typeHighlight;

	private float _scalefactorhighlight;

	private float _rotationArrow;

	public string NameButton
	{
		get
		{
			return _nameButton;
		}
	}

	public string LeftButton
	{
		get
		{
			return _left;
		}
	}

	public string RightButton
	{
		get
		{
			return _right;
		}
	}

	public string UpButton
	{
		get
		{
			return _up;
		}
	}

	public string DownButton
	{
		get
		{
			return _down;
		}
	}

	public bool IsGeneric
	{
		get
		{
			return _generic;
		}
	}

	public string NameSpecificButton
	{
		get
		{
			return _nameSpecificButton;
		}
	}

	public TypeButtonNavigationEnum TypeButton
	{
		get
		{
			return _typeButton;
		}
	}

	public bool FirstClick
	{
		get
		{
			return _firstClick;
		}
	}

	public TypeHightLightEnum TypeHighlight
	{
		get
		{
			return _typeHighlight;
		}
	}

	public float ScrollViewOffset
	{
		get
		{
			return _scrollviewOffset;
		}
	}

	public float ScaleFactorHighlight
	{
		get
		{
			return _scalefactorhighlight;
		}
	}

	public float RotationArrow
	{
		get
		{
			return _rotationArrow;
		}
	}

	public NavigationUIData(string nameButton, string left, string right, string up, string down, bool generic, string name_no_generic_button, string typeButton, bool first_clickable, string type_highlight, float scrollviewOffset, float scalefactorhighlight, float rotationArrow)
	{
		_nameButton = nameButton;
		_left = left;
		_right = right;
		_up = up;
		_down = down;
		_generic = generic;
		_nameSpecificButton = name_no_generic_button;
		_firstClick = first_clickable;
		_scrollviewOffset = scrollviewOffset;
		_scalefactorhighlight = scalefactorhighlight;
		_rotationArrow = rotationArrow;
		try
		{
			if (type_highlight.Length == 0)
			{
				_typeHighlight = TypeHightLightEnum.NO_HIGHLIGHT;
			}
			else
			{
				object obj = Enum.Parse(typeof(TypeHightLightEnum), type_highlight.ToUpper());
				if (obj != null)
				{
					_typeHighlight = (TypeHightLightEnum)(int)obj;
				}
				else
				{
					_typeHighlight = TypeHightLightEnum.NO_HIGHLIGHT;
				}
			}
		}
		catch
		{
		}
		try
		{
			if (typeButton.Length == 0)
			{
				_typeButton = TypeButtonNavigationEnum.NO_BUTTON;
				return;
			}
			object obj3 = Enum.Parse(typeof(TypeButtonNavigationEnum), typeButton.ToUpper());
			if (obj3 != null)
			{
				_typeButton = (TypeButtonNavigationEnum)(int)obj3;
			}
			else
			{
				_typeButton = TypeButtonNavigationEnum.NO_BUTTON;
			}
		}
		catch
		{
		}
	}
}
