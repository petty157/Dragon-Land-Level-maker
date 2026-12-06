public static class NavigationDataHelper
{
	public static bool IsScrollButton(TypeButtonNavigationEnum type)
	{
		return type == TypeButtonNavigationEnum.SCROLL;
	}

	public static bool IsNodeButton(TypeButtonNavigationEnum type)
	{
		return type == TypeButtonNavigationEnum.NODE;
	}

	public static bool IsStaticButton(TypeButtonNavigationEnum type)
	{
		return type == TypeButtonNavigationEnum.STATIC;
	}
}
