using System;
using System.Reflection;
using SocialPoint.AssetSerializer.Exceptions;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Utils
{
	public class TypeUtils
	{
		public static string LIST_COMPLETE_TYPE_NAME = "System.Collections.Generic.List`1";

		private static string WRITER_TMPL = "SocialPoint.AssetSerializer.Serializers.{{TYPE_NAME}}PropertyWriter";

		private static string READER_TMPL = "SocialPoint.AssetSerializer.Serializers.{{TYPE_NAME}}PropertyReader";

		public static string GetSerializedType(Type itemType)
		{
			if (itemType.IsGenericType && GetCompleteTypeName(itemType) == LIST_COMPLETE_TYPE_NAME)
			{
				Type itemType2 = itemType.GetGenericArguments()[0];
				string serializedType = GetSerializedType(itemType2);
				return LIST_COMPLETE_TYPE_NAME + "[[" + serializedType + "]]";
			}
			if (itemType.IsArray)
			{
				Type elementType = itemType.GetElementType();
				string serializedType2 = GetSerializedType(elementType);
				string[] array = ParseTypeAndAssembly(serializedType2);
				if (array.Length == 2)
				{
					return string.Join(", ", new string[2]
					{
						array[0] + "[]",
						array[1]
					});
				}
				return array[0] + "[]";
			}
			if (itemType.IsClass || itemType.IsEnum || itemType.Assembly.GetName().Name != "mscorlib")
			{
				string completeTypeName = GetCompleteTypeName(itemType);
				string name = itemType.Assembly.GetName().Name;
				return string.Join(", ", new string[2] { completeTypeName, name });
			}
			return GetCompleteTypeName(itemType);
		}

		public static string GetCompleteTypeName(Type itemType)
		{
			string text;
			if (itemType.IsEnum)
			{
				text = itemType.FullName;
			}
			else
			{
				text = itemType.Name;
				if (itemType.DeclaringType != null)
				{
					string name = itemType.DeclaringType.Name;
					text = string.Join("+", new string[2] { name, text });
				}
				string text2 = itemType.Namespace;
				if (text2 != null && text2 != string.Empty)
				{
					text = string.Join(".", new string[2] { text2, text });
				}
			}
			return text;
		}

		public static string GetRepresentativeType(Type itemType)
		{
			string empty = string.Empty;
			if (itemType.IsArray)
			{
				return "Array";
			}
			if (itemType.IsEnum)
			{
				return "Enum";
			}
			if (itemType.IsClass && itemType.FullName.StartsWith("System.Collections.Generic.List"))
			{
				return "List";
			}
			if (itemType.IsClass && (itemType == typeof(UnityEngine.Object) || itemType.IsSubclassOf(typeof(UnityEngine.Object))))
			{
				return "UnityObjectReference";
			}
			if (itemType.IsClass && FindTypeRWInPropperAssembly(itemType))
			{
				return TypeNameToFactoryTypeName(itemType.Name);
			}
			if (itemType.IsClass && !itemType.IsGenericType)
			{
				return "Class";
			}
			if (FindTypeRWInPropperAssembly(itemType))
			{
				return TypeNameToFactoryTypeName(itemType.Name);
			}
			throw new SerializationTypeNotSupportedException(itemType, string.Empty);
		}

		public static string[] ParseTypeAndAssembly(string typeName)
		{
			int num = typeName.LastIndexOf(", ");
			if (num != -1)
			{
				string text = typeName.Substring(0, num);
				string text2 = typeName.Substring(num + 2);
				if (!text2.Contains("]"))
				{
					return new string[2] { text, text2 };
				}
				return new string[1] { typeName };
			}
			return new string[1] { typeName };
		}

		public static string TypeNameToFactoryTypeName(string typeName)
		{
			return char.ToUpper(typeName[0]) + typeName.Substring(1);
		}

		public static bool FindTypeRWInPropperAssembly(Type itemType)
		{
			string newValue = TypeNameToFactoryTypeName(itemType.Name);
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			if (executingAssembly.GetName().Name.EndsWith("-Editor"))
			{
				string name = WRITER_TMPL.Replace("{{TYPE_NAME}}", newValue);
				if (executingAssembly.GetType(name) == null)
				{
					return false;
				}
			}
			else
			{
				string name2 = READER_TMPL.Replace("{{TYPE_NAME}}", newValue);
				if (executingAssembly.GetType(name2) == null)
				{
					return false;
				}
			}
			return true;
		}

		public static bool CompareToNull(object instance, bool exceptOnMissing = false)
		{
			if (instance is UnityEngine.Object)
			{
				try
				{
					string name = (instance as UnityEngine.Object).name;
				}
				catch (Exception ex)
				{
					if (ex is UnassignedReferenceException || ex is NullReferenceException)
					{
						return true;
					}
					if (ex is MissingReferenceException && exceptOnMissing)
					{
						throw new SerializationMissingReferenceException(string.Empty);
					}
				}
				return false;
			}
			return object.Equals(instance, null);
		}
	}
}
