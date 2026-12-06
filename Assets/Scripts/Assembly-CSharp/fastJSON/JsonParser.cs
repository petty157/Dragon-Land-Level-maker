using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace fastJSON
{
	internal class JsonParser
	{
		public enum Token
		{
			None = -1,
			Curly_Open = 0,
			Curly_Close = 1,
			Squared_Open = 2,
			Squared_Close = 3,
			Colon = 4,
			Comma = 5,
			String = 6,
			Number = 7,
			True = 8,
			False = 9,
			Null = 10
		}

		private readonly string json;

		private readonly StringBuilder s = new StringBuilder();

		public Token lookAheadToken = Token.None;

		private int index;

		public Token CurrentToken { get; protected set; }

		public object CurrentValue { get; protected set; }

		internal JsonParser(string json)
		{
			this.json = json;
		}

		public object Decode()
		{
			return ParseValue();
		}

		private Dictionary<string, object> ParseObject()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			ConsumeToken();
			while (true)
			{
				switch (LookAhead())
				{
				case Token.Comma:
					ConsumeToken();
					continue;
				case Token.Curly_Close:
					ConsumeToken();
					return dictionary;
				}
				string key = ParseString();
				if (NextToken() != Token.Colon)
				{
					throw new Exception("Expected colon at index " + index);
				}
				object value = ParseValue();
				dictionary[key] = value;
			}
		}

		private List<object> ParseArray()
		{
			List<object> list = new List<object>();
			ConsumeToken();
			while (true)
			{
				switch (LookAhead())
				{
				case Token.Comma:
					ConsumeToken();
					break;
				case Token.Squared_Close:
					ConsumeToken();
					return list;
				default:
					list.Add(ParseValue());
					break;
				}
			}
		}

		private object ParseValue()
		{
			switch (LookAhead())
			{
			case Token.Number:
				return ParseNumber();
			case Token.String:
				return ParseString();
			case Token.Curly_Open:
				return ParseObject();
			case Token.Squared_Open:
				return ParseArray();
			case Token.True:
				ConsumeToken();
				return true;
			case Token.False:
				ConsumeToken();
				return false;
			case Token.Null:
				ConsumeToken();
				return null;
			default:
				throw new Exception("Unrecognized token at index" + index);
			}
		}

		private string ParseString()
		{
			ConsumeToken();
			s.Length = 0;
			int num = -1;
			while (index < json.Length)
			{
				switch (json[index++])
				{
				case '"':
					if (num != -1)
					{
						if (s.Length == 0)
						{
							return json.Substring(num, index - num - 1);
						}
						s.Append(json, num, index - num - 1);
					}
					return s.ToString();
				default:
					if (num == -1)
					{
						num = index - 1;
					}
					continue;
				case '\\':
					break;
				}
				if (index == json.Length)
				{
					break;
				}
				if (num != -1)
				{
					s.Append(json, num, index - num - 1);
					num = -1;
				}
				switch (json[index++])
				{
				case '"':
					s.Append('"');
					break;
				case '\\':
					s.Append('\\');
					break;
				case '/':
					s.Append('/');
					break;
				case 'b':
					s.Append('\b');
					break;
				case 'f':
					s.Append('\f');
					break;
				case 'n':
					s.Append('\n');
					break;
				case 'r':
					s.Append('\r');
					break;
				case 't':
					s.Append('\t');
					break;
				case 'u':
				{
					int num2 = json.Length - index;
					if (num2 >= 4)
					{
						uint num3 = ParseUnicode(json[index], json[index + 1], json[index + 2], json[index + 3]);
						s.Append((char)num3);
						index += 4;
					}
					break;
				}
				}
			}
			throw new Exception("Unexpectedly reached end of string");
		}

		private uint ParseSingleChar(char c1, uint multipliyer)
		{
			uint result = 0u;
			if (c1 >= '0' && c1 <= '9')
			{
				result = (uint)(c1 - 48) * multipliyer;
			}
			else if (c1 >= 'A' && c1 <= 'F')
			{
				result = (uint)(c1 - 65 + 10) * multipliyer;
			}
			else if (c1 >= 'a' && c1 <= 'f')
			{
				result = (uint)(c1 - 97 + 10) * multipliyer;
			}
			return result;
		}

		private uint ParseUnicode(char c1, char c2, char c3, char c4)
		{
			uint num = ParseSingleChar(c1, 4096u);
			uint num2 = ParseSingleChar(c2, 256u);
			uint num3 = ParseSingleChar(c3, 16u);
			uint num4 = ParseSingleChar(c4, 1u);
			return num + num2 + num3 + num4;
		}

		private long CreateLong(string s)
		{
			long num = 0L;
			bool flag = false;
			foreach (char c in s)
			{
				switch (c)
				{
				case '-':
					flag = true;
					break;
				case '+':
					flag = false;
					break;
				default:
					num *= 10;
					num += c - 48;
					break;
				}
			}
			return (!flag) ? num : (-num);
		}

		private object ParseNumber()
		{
			ConsumeToken();
			int num = index - 1;
			bool flag = false;
			while (index != json.Length)
			{
				char c = json[index];
				if ((c >= '0' && c <= '9') || c == '.' || c == '-' || c == '+' || c == 'e' || c == 'E')
				{
					if (c == '.' || c == 'e' || c == 'E')
					{
						flag = true;
					}
					if (++index == json.Length)
					{
						break;
					}
					continue;
				}
				break;
			}
			if (flag)
			{
				string text = json.Substring(num, index - num);
				return double.Parse(text, NumberFormatInfo.InvariantInfo);
			}
			long num2;
			return JSON.CreateLong(out num2, json, num, index - num);
		}

		public Token LookAhead()
		{
			if (lookAheadToken != Token.None)
			{
				return lookAheadToken;
			}
			return lookAheadToken = NextTokenCore();
		}

		private void ConsumeToken()
		{
			lookAheadToken = Token.None;
		}

		private Token NextToken()
		{
			Token result = ((lookAheadToken == Token.None) ? NextTokenCore() : lookAheadToken);
			lookAheadToken = Token.None;
			return result;
		}

		private Token NextTokenCore()
		{
			for (; index < json.Length; index++)
			{
				switch (json[index])
				{
				case '\0':
				case '\t':
				case '\n':
				case '\r':
				case ' ':
					continue;
				}
				break;
			}
			if (index == json.Length)
			{
				return Token.None;
			}
			char c = json[index];
			index++;
			switch (c)
			{
			case '{':
				return Token.Curly_Open;
			case '}':
				return Token.Curly_Close;
			case '[':
				return Token.Squared_Open;
			case ']':
				return Token.Squared_Close;
			case ',':
				return Token.Comma;
			case '"':
				return Token.String;
			case '+':
			case '-':
			case '.':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				return Token.Number;
			case ':':
				return Token.Colon;
			case 'F':
			case 'f':
				if (json.Length - index >= 4 && json[index] == 'a' && json[index + 1] == 'l' && json[index + 2] == 's' && json[index + 3] == 'e')
				{
					index += 4;
					return Token.False;
				}
				break;
			case 'T':
			case 't':
				if (json.Length - index >= 3 && json[index] == 'r' && json[index + 1] == 'u' && json[index + 2] == 'e')
				{
					index += 3;
					return Token.True;
				}
				break;
			case 'n':
				if (json.Length - index >= 3 && json[index] == 'u' && json[index + 1] == 'l' && json[index + 2] == 'l')
				{
					index += 3;
					return Token.Null;
				}
				break;
			}
			throw new Exception("Could not find token at index " + --index);
		}

		public bool Read()
		{
			Token token = (CurrentToken = NextTokenCore());
			lookAheadToken = token;
			if (CurrentToken == Token.None)
			{
				CurrentValue = null;
				return false;
			}
			switch (CurrentToken)
			{
			case Token.Curly_Open:
			case Token.Curly_Close:
			case Token.Squared_Open:
			case Token.Squared_Close:
			case Token.Colon:
			case Token.Comma:
				CurrentValue = null;
				ConsumeToken();
				break;
			case Token.String:
			case Token.Number:
			case Token.True:
			case Token.False:
			case Token.Null:
				CurrentValue = ParseValue();
				break;
			}
			return true;
		}
	}
}
