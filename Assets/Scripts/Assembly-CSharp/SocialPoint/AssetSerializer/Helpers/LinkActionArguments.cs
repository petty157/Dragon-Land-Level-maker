using System.Reflection;

namespace SocialPoint.AssetSerializer.Helpers
{
	public class LinkActionArguments
	{
		public enum LinkActionType
		{
			LINK_OBJECT_TO_LIST = 1,
			LINK_OBJECT_TO_ARRAY = 2,
			LINK_OBJECT_TO_PROPERTY = 3,
			LINK_OBJECT_TO_FIELD = 4
		}

		public LinkActionType actionType;

		public object instanceObject;

		public int containerPosition;

		public FieldInfo fieldInfo;

		public int refObjectId;
	}
}
