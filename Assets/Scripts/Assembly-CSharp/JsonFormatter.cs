using System.Collections.Generic;
using System.Text;

public class JsonFormatter
{
	private enum JsonContextType
	{
		Object = 0,
		Array = 1
	}

	private const string Space = " ";

	private const int DefaultIndent = 0;

	private const string Indent = "    ";

	private static readonly string NewLine = "\n";

	private static bool inDoubleString = false;

	private static bool inSingleString = false;

	private static bool inVariableAssignment = false;

	private static char prevChar = '\0';

	private static Stack<JsonContextType> context = new Stack<JsonContextType>();

	private static void BuildIndents(int indents, StringBuilder output)
	{
		for (indents = indents; indents > 0; indents--)
		{
			output.Append("    ");
		}
	}

	private static bool InString()
	{
		return inDoubleString || inSingleString;
	}

	public static string PrettyPrint(string input)
	{
		inDoubleString = false;
		inSingleString = false;
		inVariableAssignment = false;
		prevChar = '\0';
		context.Clear();
		StringBuilder stringBuilder = new StringBuilder(input.Length * 2);
		foreach (char c in input)
		{
			switch (c)
			{
			case '[':
			case '{':
				if (!InString())
				{
					if (inVariableAssignment || (context.Count > 0 && context.Peek() != JsonContextType.Array))
					{
						stringBuilder.Append(NewLine);
						BuildIndents(context.Count, stringBuilder);
					}
					stringBuilder.Append(c);
					context.Push(JsonContextType.Object);
					stringBuilder.Append(NewLine);
					BuildIndents(context.Count, stringBuilder);
				}
				else
				{
					stringBuilder.Append(c);
				}
				break;
			case ']':
			case '}':
				if (!InString())
				{
					stringBuilder.Append(NewLine);
					context.Pop();
					BuildIndents(context.Count, stringBuilder);
					stringBuilder.Append(c);
				}
				else
				{
					stringBuilder.Append(c);
				}
				break;
			case '=':
				stringBuilder.Append(c);
				break;
			case ',':
				stringBuilder.Append(c);
				if (!InString())
				{
					BuildIndents(context.Count, stringBuilder);
					stringBuilder.Append(NewLine);
					BuildIndents(context.Count, stringBuilder);
					inVariableAssignment = false;
				}
				break;
			case '\'':
				if (!inDoubleString && prevChar != '\\')
				{
					inSingleString = !inSingleString;
				}
				stringBuilder.Append(c);
				break;
			case ':':
				if (!InString())
				{
					inVariableAssignment = true;
					stringBuilder.Append(" ");
					stringBuilder.Append(c);
					stringBuilder.Append(" ");
				}
				else
				{
					stringBuilder.Append(c);
				}
				break;
			case '"':
				if (!inSingleString && prevChar != '\\')
				{
					inDoubleString = !inDoubleString;
				}
				stringBuilder.Append(c);
				break;
			case ' ':
				if (InString())
				{
					stringBuilder.Append(c);
				}
				break;
			default:
				stringBuilder.Append(c);
				break;
			}
			prevChar = c;
		}
		return stringBuilder.ToString();
	}
}
