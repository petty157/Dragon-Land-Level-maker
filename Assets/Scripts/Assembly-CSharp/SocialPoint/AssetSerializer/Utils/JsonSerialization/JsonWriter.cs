using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SocialPoint.Attributes;

namespace SocialPoint.AssetSerializer.Utils.JsonSerialization
{
	public class JsonWriter
	{
		private string currentProperty;

		private Stack<Attr> contextStack;

		private Attr root;

		private StringBuilder inst_str_builder;

		private TextWriter writer;

		public JsonWriter(StringBuilder stringBuilder)
		{
			inst_str_builder = stringBuilder;
			writer = new StringWriter(inst_str_builder);
			currentProperty = string.Empty;
			contextStack = new Stack<Attr>();
		}

		public override string ToString()
		{
			if (inst_str_builder == null)
			{
				return string.Empty;
			}
			return inst_str_builder.ToString();
		}

		private bool HasReachedEnd()
		{
			return !JsonData.IsAttrNull(root) && contextStack.Count == 0;
		}

		private void WritoToStringBuilder()
		{
			writer.Write(new LitJsonAttrSerializer().SerializeString(root));
		}

		public void Write(object value)
		{
			if (contextStack.Count == 0)
			{
				throw new Exception("JsonSerializer: 'Write' on empty stack");
			}
			if (value == null)
			{
				if (contextStack.Peek().IsList)
				{
					contextStack.Peek().AsList.Add(new AttrEmpty());
					return;
				}
				if (currentProperty == string.Empty)
				{
					throw new Exception("JsonSerializer: 'Write' in dict without property defined");
				}
				contextStack.Peek().AsDic[currentProperty] = new AttrEmpty();
				currentProperty = string.Empty;
			}
			else if (value is bool)
			{
				WriteBool((bool)value);
			}
			else if (value is double)
			{
				WriteDouble((double)value);
			}
			else if (value is float)
			{
				WriteFloat((float)value);
			}
			else if (value is int)
			{
				WriteInt((int)value);
			}
			else if (value is long)
			{
				WriteLong((long)value);
			}
			else
			{
				if (!(value is string))
				{
					throw new Exception(string.Format("JsonSerializer: 'Write' of unsupported type {0}", value.GetType()));
				}
				WriteString((string)value);
			}
		}

		private void WriteBool(bool boolean)
		{
			if (contextStack.Peek().IsList)
			{
				contextStack.Peek().AsList.AddValue(string.Empty, boolean);
				return;
			}
			if (currentProperty == string.Empty)
			{
				throw new Exception("JsonSerializer: 'Write' in dict without property defined");
			}
			contextStack.Peek().AsDic[currentProperty] = new AttrBool(boolean);
			currentProperty = string.Empty;
		}

		private void WriteDouble(double number)
		{
			if (contextStack.Peek().IsList)
			{
				contextStack.Peek().AsList.AddValue(number);
				return;
			}
			if (currentProperty == string.Empty)
			{
				throw new Exception("JsonSerializer: 'Write' in dict without property defined");
			}
			contextStack.Peek().AsDic[currentProperty] = new AttrDouble(number);
			currentProperty = string.Empty;
		}

		private void WriteFloat(float number)
		{
			double num = double.Parse(number.ToString());
			if (contextStack.Peek().IsList)
			{
				contextStack.Peek().AsList.AddValue(num);
				return;
			}
			if (currentProperty == string.Empty)
			{
				throw new Exception("JsonSerializer: 'Write' in dict without property defined");
			}
			contextStack.Peek().AsDic[currentProperty] = new AttrDouble(num);
			currentProperty = string.Empty;
		}

		private void WriteInt(int number)
		{
			if (contextStack.Peek().IsList)
			{
				contextStack.Peek().AsList.AddValue(number);
				return;
			}
			if (currentProperty == string.Empty)
			{
				throw new Exception("JsonSerializer: 'Write' in dict without property defined");
			}
			contextStack.Peek().AsDic[currentProperty] = new AttrInt(number);
			currentProperty = string.Empty;
		}

		private void WriteLong(long number)
		{
			if (contextStack.Peek().IsList)
			{
				contextStack.Peek().AsList.AddValue(number);
				return;
			}
			if (currentProperty == string.Empty)
			{
				throw new Exception("JsonSerializer: 'Write' in dict without property defined");
			}
			contextStack.Peek().AsDic[currentProperty] = new AttrLong(number);
			currentProperty = string.Empty;
		}

		private void WriteString(string str)
		{
			if (contextStack.Peek().IsList)
			{
				contextStack.Peek().AsList.AddValue(str);
				return;
			}
			if (currentProperty == string.Empty)
			{
				throw new Exception("JsonSerializer: 'Write' in dict without property defined");
			}
			contextStack.Peek().AsDic[currentProperty] = new AttrString(str);
			currentProperty = string.Empty;
		}

		public void WriteArrayStart()
		{
			AttrList attrList = new AttrList();
			if (contextStack.Count == 0)
			{
				if (!JsonData.IsAttrNull(root))
				{
					throw new Exception("JsonSerializer: 'WriteArrayStart' called after serializer end");
				}
				root = attrList;
			}
			else if (contextStack.Peek().IsList)
			{
				contextStack.Peek().AsList.Add(attrList);
			}
			else
			{
				if (currentProperty == string.Empty)
				{
					throw new Exception("JsonSerializer: 'WriteArrayStart' in dict without property defined");
				}
				contextStack.Peek().AsDic[currentProperty] = attrList;
				currentProperty = string.Empty;
			}
			contextStack.Push(attrList);
		}

		public void WriteArrayEnd()
		{
			if (contextStack.Count == 0)
			{
				throw new Exception("JsonSerializer: 'WriteArrayEnd' on empty stack");
			}
			if (contextStack.Peek().IsList)
			{
				contextStack.Pop();
				if (HasReachedEnd())
				{
					WritoToStringBuilder();
				}
				return;
			}
			throw new Exception("JsonSerializer: 'WriteArrayEnd' called on non array definition");
		}

		public void WriteObjectStart()
		{
			AttrDic attrDic = new AttrDic();
			if (contextStack.Count == 0)
			{
				if (!JsonData.IsAttrNull(root))
				{
					throw new Exception("JsonSerializer: 'WriteObjectStart' called after serializer end");
				}
				root = attrDic;
			}
			else if (contextStack.Peek().IsList)
			{
				contextStack.Peek().AsList.Add(attrDic);
			}
			else
			{
				if (currentProperty == string.Empty)
				{
					throw new Exception("JsonSerializer: 'WriteObjectStart' in dict without property defined");
				}
				contextStack.Peek().AsDic[currentProperty] = attrDic;
				currentProperty = string.Empty;
			}
			contextStack.Push(attrDic);
		}

		public void WriteObjectEnd()
		{
			if (contextStack.Count == 0)
			{
				throw new Exception("JsonSerializer: 'WriteObjectEnd' on empty stack");
			}
			if (contextStack.Peek().IsDic)
			{
				contextStack.Pop();
				if (HasReachedEnd())
				{
					WritoToStringBuilder();
				}
				return;
			}
			throw new Exception("JsonSerializer: 'WriteObjectEnd' called on non dict definition");
		}

		public void WritePropertyName(string property_name)
		{
			if (contextStack.Count == 0)
			{
				throw new Exception("JsonSerializer: 'WritePropertyName' on empty stack");
			}
			if (currentProperty != string.Empty)
			{
				throw new Exception("JsonSerializer: 'WritePropertyName' while an already current property is active");
			}
			if (contextStack.Peek().IsDic)
			{
				currentProperty = property_name;
				contextStack.Peek().AsDic[property_name] = null;
				return;
			}
			throw new Exception("JsonSerializer: 'WritePropertyName' called on non dict definition");
		}
	}
}
