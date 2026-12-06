using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Utils;

namespace SocialPoint.ServerSync
{
	public class Packet : IEnumerable, IEnumerable<PackedCommand>
	{
		public delegate bool FilterDelegate(PackedCommand item);

		public delegate void FinishDelegate(Error err);

		public const int NoId = -1;

		private static readonly string CommandsKey = "commands";

		private static readonly string IdKey = "pid";

		private static readonly string TimestampKey = "ts";

		private readonly IList<PackedCommand> _commands = new List<PackedCommand>();

		public int Id = -1;

		public long Timestamp;

		public FinishDelegate Finished;

		public int Count
		{
			get
			{
				return _commands.Count;
			}
		}

		public bool HasId
		{
			get
			{
				return Id != -1;
			}
		}

		public bool Atomic
		{
			get
			{
				foreach (PackedCommand command in _commands)
				{
					if (!command.Command.Atomic)
					{
						return false;
					}
				}
				return true;
			}
		}

		public Packet()
		{
			Timestamp = TimeUtils.Timestamp;
		}

		public Packet(Attr data)
		{
			FromAttr(data);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public IEnumerator<PackedCommand> GetEnumerator()
		{
			return _commands.GetEnumerator();
		}

		public bool Remove(PackedCommand pcmd)
		{
			return _commands.Remove(pcmd);
		}

		public int Remove(FilterDelegate dlg)
		{
			int num = 0;
			if (dlg != null)
			{
				for (int num2 = _commands.Count - 1; num2 >= 0; num2--)
				{
					PackedCommand item = _commands[num2];
					if (dlg(item))
					{
						num++;
						_commands.RemoveAt(num2);
					}
				}
			}
			return num;
		}

		public void FromAttr(Attr data)
		{
			AttrDic asDic = data.AsDic;
			Id = asDic.GetValue(IdKey).ToInt();
			Timestamp = asDic.GetValue(TimestampKey).ToLong();
			if (!asDic.ContainsKey(CommandsKey))
			{
				return;
			}
			AttrList asList = asDic.Get(CommandsKey).AsList;
			foreach (Attr item in asList)
			{
				Add(new Command(item));
			}
		}

		public Attr ToAttr()
		{
			AttrDic attrDic = new AttrDic();
			AttrList attrList = new AttrList();
			foreach (PackedCommand command2 in _commands)
			{
				Command command = command2.Command;
				if (command != null)
				{
					attrList.Add(command.ToAttr());
				}
			}
			attrDic.Set(CommandsKey, attrList);
			attrDic.SetValue(IdKey, Id);
			attrDic.SetValue(TimestampKey, Timestamp);
			return attrDic;
		}

		public Attr ToRequestAttr()
		{
			AttrDic attrDic = new AttrDic();
			if (_commands.Count > 0)
			{
				AttrList attrList = new AttrList();
				foreach (PackedCommand command2 in _commands)
				{
					Command command = command2.Command;
					if (command != null)
					{
						attrList.Add(command.ToRequestAttr());
					}
				}
				attrDic.Set(CommandsKey, attrList);
			}
			attrDic.SetValue(IdKey, Id);
			attrDic.SetValue(TimestampKey, Timestamp);
			return attrDic;
		}

		public bool Add(Command cmd, CommandErrorDelegate callback = null)
		{
			if (cmd.Unique)
			{
				for (int num = _commands.Count - 1; num >= 0; num--)
				{
					PackedCommand packedCommand = _commands[num];
					if (packedCommand.Command.Name == cmd.Name)
					{
						if (packedCommand.Command.Timestamp > cmd.Timestamp)
						{
							return false;
						}
						if (packedCommand.Finished != null)
						{
							callback = (CommandErrorDelegate)Delegate.Combine(callback, packedCommand.Finished);
						}
						_commands.RemoveAt(num);
					}
				}
			}
			PackedCommand item = new PackedCommand(cmd, callback);
			_commands.Add(item);
			return true;
		}

		public PackedCommand GetCommand(string id)
		{
			foreach (PackedCommand command in _commands)
			{
				if (command.Command.Id == id)
				{
					return command;
				}
			}
			return null;
		}
	}
}
