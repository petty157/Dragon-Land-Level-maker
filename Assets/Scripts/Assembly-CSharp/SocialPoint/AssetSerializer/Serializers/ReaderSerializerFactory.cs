using System;
using System.Collections.Generic;
using SocialPoint.AssetSerializer.Utils;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class ReaderSerializerFactory
	{
		private static ReaderSerializerFactory _instance;

		private Dictionary<string, Type> _propertyReaderTypes;

		public static ReaderSerializerFactory Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new ReaderSerializerFactory();
				}
				return _instance;
			}
		}

		private ReaderSerializerFactory()
		{
			_propertyReaderTypes = new Dictionary<string, Type>();
			RegisterReaderType("String", typeof(StringPropertyReader));
			RegisterReaderType("Boolean", typeof(BooleanPropertyReader));
			RegisterReaderType("Enum", typeof(EnumPropertyReader));
			RegisterReaderType("Int32", typeof(Int32PropertyReader));
			RegisterReaderType("Single", typeof(SinglePropertyReader));
			RegisterReaderType("Int64", typeof(Int64PropertyReader));
			RegisterReaderType("UInt64", typeof(UInt64PropertyReader));
			RegisterReaderType("Double", typeof(DoublePropertyReader));
			RegisterReaderType("Decimal", typeof(DecimalPropertyReader));
			RegisterReaderType("SerializableDecimal", typeof(SerializableDecimalPropertyReader));
			RegisterReaderType("Vector2", typeof(Vector2PropertyReader));
			RegisterReaderType("Vector3", typeof(Vector3PropertyReader));
			RegisterReaderType("Vector4", typeof(Vector4PropertyReader));
			RegisterReaderType("Quaternion", typeof(QuaternionPropertyReader));
			RegisterReaderType("Matrix4x4", typeof(Matrix4x4PropertyReader));
			RegisterReaderType("Color", typeof(ColorPropertyReader));
			RegisterReaderType("Color32", typeof(Color32PropertyReader));
			RegisterReaderType("LayerMask", typeof(LayerMaskPropertyReader));
			RegisterReaderType("UnityObjectReference", typeof(UnityObjectReferencePropertyReader));
			RegisterReaderType("List", typeof(ListPropertyReader));
			RegisterReaderType("Array", typeof(ArrayPropertyReader));
			RegisterReaderType("Class", typeof(ClassPropertyReader));
		}

		public void RegisterReaderType(string key, Type value)
		{
			_propertyReaderTypes.Add(key, value);
		}

		private Type GetReaderType(string key)
		{
			if (_propertyReaderTypes.ContainsKey(key))
			{
				return _propertyReaderTypes[key];
			}
			DebugUtils.Log("ReaderSerializerFactory : not registered reader for " + key);
			return null;
		}

		private static Type GetPropertyReaderType(string typeName)
		{
			return Instance.GetReaderType(typeName);
		}

		private static AbstractPropertyReader GetPropertyReaderInstance(string typeName, object[] parameters)
		{
			Type propertyReaderType = GetPropertyReaderType(typeName);
			if (propertyReaderType != null)
			{
				return (AbstractPropertyReader)Activator.CreateInstance(propertyReaderType, parameters);
			}
			return null;
		}

		public static AbstractPropertyReader GetPropertyReader(string propType, JsonData propDef)
		{
			string typeName = TypeUtils.TypeNameToFactoryTypeName(propType);
			object[] parameters = new object[1] { propDef };
			AbstractPropertyReader propertyReaderInstance = GetPropertyReaderInstance(typeName, parameters);
			if (propertyReaderInstance == null)
			{
				typeName = TypeUtils.TypeNameToFactoryTypeName("Class");
				propertyReaderInstance = GetPropertyReaderInstance(typeName, parameters);
			}
			return propertyReaderInstance;
		}

		public static AbstractPropertyReader GetPropertyReader(Type propType, JsonData propDef)
		{
			string representativeType = TypeUtils.GetRepresentativeType(propType);
			object[] parameters = new object[1] { propDef };
			return GetPropertyReaderInstance(representativeType, parameters);
		}
	}
}
