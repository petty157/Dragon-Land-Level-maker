using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class Matrix4x4PropertyReader : AbstractPropertyReader
	{
		public Matrix4x4PropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			Matrix4x4 matrix4x = default(Matrix4x4);
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					matrix4x[i, j] = float.Parse(value[i * 4 + j].ToString());
				}
			}
			return matrix4x;
		}
	}
}
