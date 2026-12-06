using System;
using SocialPoint.Attributes;
using SocialPoint.Base;

namespace SocialPoint.ServerSync
{
	public interface ICommandQueue : IDisposable
	{
		SyncDelegate AutoSync { set; }

		bool AutoSyncEnabled { set; }

		bool Synced { get; }

		void Start();

		void Stop();

		void Reset();

		void Add(Command cmd, Action<Error, AttrDic> callback);

		void Add(Command cmd, CommandErrorDelegate callback = null);

		int Remove(Packet.FilterDelegate callback = null);

		void Flush(Action callback);

		void Flush(Packet.FinishDelegate callback = null);

		void Send(Action finish = null);
	}
}
