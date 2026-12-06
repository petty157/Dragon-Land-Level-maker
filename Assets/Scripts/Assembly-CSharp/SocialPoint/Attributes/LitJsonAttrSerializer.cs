using System;
using System.Collections.Generic;
using System.Text;
using LitJson;

namespace SocialPoint.Attributes
{
	public class LitJsonAttrSerializer : IAttrSerializer
	{
		public bool PrettyPrint;

		private static readonly string NullString = "null";

		private static readonly string kQuoteString = "\"";

		private static readonly string kEscapeString = "\\";

		public void Serialize(Attr attr, JsonWriter writer)
		{
			if (!(attr == null))
			{
				switch (attr.AttrType)
				{
				case AttrType.DICTIONARY:
					SerializeDic((AttrDic)attr, writer);
					break;
				case AttrType.LIST:
					SerializeList((AttrList)attr, writer);
					break;
				case AttrType.VALUE:
					SerializeValue((AttrValue)attr, writer);
					break;
				case AttrType.EMPTY:
					writer.Write(null);
					break;
				default:
					throw new InvalidOperationException("Unsupported attr type.");
				}
			}
		}

		public void SerializeDic(AttrDic attr, JsonWriter writer)
		{
			if (attr == null)
			{
				return;
			}
			writer.WriteObjectStart();
			foreach (KeyValuePair<string, Attr> item in attr)
			{
				writer.WritePropertyName(item.Key);
				Serialize(item.Value, writer);
			}
			writer.WriteObjectEnd();
		}

		public void SerializeList(AttrList attr, JsonWriter writer)
		{
			if (attr == null)
			{
				return;
			}
			writer.WriteArrayStart();
			foreach (Attr item in attr)
			{
				Serialize(item, writer);
			}
			writer.WriteArrayEnd();
		}

		public void SerializeValue(AttrValue attr, JsonWriter writer)
		{
			if (!(attr == (AttrValue)null))
			{
				switch (attr.AttrValueType)
				{
				case AttrValueType.EMPTY:
					writer.Write(null);
					break;
				case AttrValueType.STRING:
					writer.Write(attr.ToString());
					break;
				case AttrValueType.BOOL:
					writer.Write(attr.ToBool());
					break;
				case AttrValueType.INT:
					writer.Write(attr.ToInt());
					break;
				case AttrValueType.LONG:
					writer.Write(attr.ToLong());
					break;
				case AttrValueType.FLOAT:
					writer.Write(attr.ToFloat());
					break;
				case AttrValueType.DOUBLE:
					writer.Write(attr.ToDouble());
					break;
				default:
					throw new InvalidOperationException("Unsupported attr value type.");
				}
			}
		}

		public byte[] Serialize(Attr attr)
		{
			return Encoding.UTF8.GetBytes(SerializeString(attr));
		}

		public string SerializeString(Attr attr)
		{
			if (attr.AttrType == AttrType.VALUE)
			{
				AttrValue attrValue = attr as AttrValue;
				if (attrValue.AttrValueType == AttrValueType.STRING)
				{
					string text = attr.ToString().Replace(kQuoteString, kEscapeString + kQuoteString);
					return kQuoteString + text + kQuoteString;
				}
				return attr.ToString();
			}
			if (attr.AttrType == AttrType.EMPTY)
			{
				return NullString;
			}
			JsonWriter jsonWriter = new JsonWriter();
			jsonWriter.PrettyPrint = PrettyPrint;
			Serialize(attr, jsonWriter);
			return jsonWriter.ToString();
		}
	}
}
