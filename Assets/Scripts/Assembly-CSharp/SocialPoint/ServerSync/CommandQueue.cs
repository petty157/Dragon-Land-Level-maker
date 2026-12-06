using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Network;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.ServerSync
{
	public class CommandQueue : IDisposable, ICommandQueue
	{
		public delegate string StringDelegate();

		public delegate void RequestSetupDelegate(HttpRequest req, string Uri);

		public delegate void GeneralErrorDelegate(CommandQueueErrorType type, Error err);

		public delegate void ResponseDelegate(HttpResponse resp);

		public delegate void ResponseAttrDelegate(AttrDic resp);

		public delegate void TrackEventDelegate(string eventName, AttrDic data = null, CommandErrorDelegate del = null);

		private const string Uri = "packet";

		private const string AttrKeyPackets = "packets";

		private const string AttrKeyCommands = "commands";

		private const string AttrKeyAcks = "acks";

		private const string ErrorEventName = "errors.sync";

		private const string AttrKeyEventError = "error";

		private const string AttrKeyEventSync = "sync";

		private const string AttrKeyEventErrorType = "error_type";

		private const string AttrKeyEventErrorMessage = "error_desc";

		private const string AttrKeyEventErrorHttpCode = "error_code";

		private const string SyncChangeEventName = "sync.change";

		private const string AttrKeyGame = "game";

		private const string AttrKeySynced = "synced";

		private const string HttpParamSessionId = "session_id";

		private const int MinServerErrorStatusCode = 500;

		private const int SessionLostErrorStatusCode = 482;

		private const int FutureTimeStatusCode = 472;

		private const int StartPacketId = 1;

		public const bool DefaultIgnoreResponses = false;

		public const int DefaultSendInterval = 20;

		public const int DefaultMaxOutOfSyncInterval = 0;

		public const float DefaultTimeout = 60f;

		public const float DefaultBackoffMultiplier = 1.1f;

		public const bool DefaultPingEnabled = true;

		private IAppEvents _appEvents;

		private int _lastAutoSyncDataHash;

		private SyncDelegate _autoSync;

		private bool _autoSyncEnabled = true;

		public TrackEventDelegate TrackEvent;

		public RequestSetupDelegate RequestSetup;

		public bool IgnoreResponses;

		public int SendInterval = 20;

		public int MaxOutOfSyncInterval;

		public float Timeout = 60f;

		public float BackoffMultiplier = 1.1f;

		public bool PingEnabled = true;

		private IHttpClient _httpClient;

		private MonoBehaviour _behaviour;

		private Packet _sendingPacket;

		private Packet _currentPacket;

		private List<Packet> _sentPackets;

		private List<string> _pendingAcks;

		private List<string> _sendingAcks;

		private bool _sending;

		private bool _synced;

		private bool _currentPacketFlushed;

		private long _syncTimestamp;

		private Coroutine _updateCoroutine;

		private int _lastPacketId;

		private long _lastSendTimestamp;

		private float _currentTimeout;

		private float _currentSendInterval;

		private IHttpConnection _httpConn;

		private Action _sendFinish;

		private long _goToBackgroundTS;

		private bool _pendingSend;

		public DateTime CurrentTime
		{
			get
			{
				return TimeUtils.Now;
			}
		}

		public long CurrentTimestamp
		{
			get
			{
				return TimeUtils.Timestamp;
			}
		}

		public bool Synced
		{
			get
			{
				return _synced;
			}
		}

		public DateTime SyncTime
		{
			get
			{
				return TimeUtils.GetTime(SyncTimestamp);
			}
		}

		public long SyncTimestamp
		{
			get
			{
				return _syncTimestamp;
			}
		}

		public IAppEvents AppEvents
		{
			get
			{
				return _appEvents;
			}
			set
			{
				if (_appEvents != null)
				{
					DisconnectAppEvents(_appEvents);
				}
				_appEvents = value;
				if (_appEvents != null)
				{
					ConnectAppEvents(_appEvents);
				}
			}
		}

		public SyncDelegate AutoSync
		{
			set
			{
				_autoSync = value;
			}
		}

		public bool AutoSyncEnabled
		{
			set
			{
				_autoSyncEnabled = value;
			}
		}

		[Obsolete("Use CommandError event instead")]
		public event CommandErrorDelegate CommandErrorEvent
		{
			add
			{
				this.CommandError = (CommandErrorDelegate)Delegate.Combine(this.CommandError, value);
			}
			remove
			{
				this.CommandError = (CommandErrorDelegate)Delegate.Remove(this.CommandError, value);
			}
		}

		[Obsolete("Use SyncChange event instead")]
		public event Action ConnectionEvent
		{
			add
			{
				this.SyncChange = (Action)Delegate.Combine(this.SyncChange, value);
			}
			remove
			{
				this.SyncChange = (Action)Delegate.Remove(this.SyncChange, value);
			}
		}

		[Obsolete("Use GeneralError event instead")]
		public event GeneralErrorDelegate ErrorEvent
		{
			add
			{
				this.GeneralError = (GeneralErrorDelegate)Delegate.Combine(this.GeneralError, value);
			}
			remove
			{
				this.GeneralError = (GeneralErrorDelegate)Delegate.Remove(this.GeneralError, value);
			}
		}

		public event Action SyncChange = delegate
		{
		};

		public event GeneralErrorDelegate GeneralError = delegate
		{
		};

		public event CommandErrorDelegate CommandError = delegate
		{
		};

		public event ResponseDelegate ResponseReceive = delegate
		{
		};

		public event ResponseAttrDelegate ResponseAttrReceive = delegate
		{
		};

		public CommandQueue(MonoBehaviour behaviour, IHttpClient client)
		{
			TimeUtils.OffsetChanged += OnTimeOffsetChanged;
			_behaviour = behaviour;
			_httpClient = client;
			_synced = true;
			Reset();
		}

		private void ConnectAppEvents(IAppEvents appEvents)
		{
			appEvents.RegisterWillGoBackground(-25, OnAppWillGoBackground);
			appEvents.RegisterGameWasLoaded(-1000, OnGameWasLoaded);
			appEvents.WasOnBackground += OnWasOnBackground;
		}

		private void DisconnectAppEvents(IAppEvents appEvents)
		{
			appEvents.UnregisterWillGoBackground(OnAppWillGoBackground);
			appEvents.UnregisterGameWasLoaded(OnGameWasLoaded);
			appEvents.WasOnBackground -= OnWasOnBackground;
		}

		private void OnGameWasLoaded()
		{
			bool synced = _synced;
			if (_updateCoroutine == null)
			{
				Start();
			}
			CheckChangeSync(synced);
		}

		private void OnAppWillGoBackground()
		{
			_goToBackgroundTS = TimeUtils.Timestamp;
			if (_updateCoroutine != null)
			{
				SendUpdate();
			}
		}

		private void OnWasOnBackground()
		{
			if (_goToBackgroundTS > TimeUtils.Timestamp)
			{
				RaiseClockChangeError();
			}
		}

		public void Reset()
		{
			_lastPacketId = 1;
			_currentPacket = null;
			_sendingPacket = null;
			_currentPacketFlushed = false;
			_sending = false;
			_sentPackets = new List<Packet>();
			_pendingAcks = new List<string>();
			_sendingAcks = new List<string>();
			if (_httpConn != null)
			{
				_httpConn.RemoveEvent();
			}
		}

		private void SetStartValues()
		{
			_lastSendTimestamp = CurrentTimestamp - SendInterval;
			_currentTimeout = Timeout;
			_currentSendInterval = SendInterval;
			_syncTimestamp = CurrentTimestamp;
			_synced = true;
		}

		public void SetConfigValues(int sendInterval, float timeOut)
		{
			SendInterval = sendInterval;
			_currentSendInterval = sendInterval;
			Timeout = timeOut;
			_currentTimeout = timeOut;
		}

		private void OnTimeOffsetChanged(TimeSpan diff)
		{
			long num = (long)diff.TotalSeconds;
			_lastSendTimestamp += num;
			_syncTimestamp += num;
		}

		public void Add(Command cmd, Action<Error, AttrDic> callback)
		{
			Add(cmd, delegate(Command acmd, Error error, Attr resp)
			{
				if (callback != null)
				{
					callback(error, resp.AsDic);
				}
			});
		}

		public void Add(Command cmd, CommandErrorDelegate callback = null)
		{
			if (_currentPacket == null)
			{
				_currentPacket = new Packet();
			}
			if (!_currentPacket.Add(cmd, callback))
			{
				RaiseClockChangeError();
			}
		}

		public int Remove(Packet.FilterDelegate callback = null)
		{
			int result = 0;
			if (_currentPacket != null)
			{
				result = _currentPacket.Remove(callback);
			}
			return result;
		}

		public void Flush(Action callback)
		{
			Flush((Packet.FinishDelegate)delegate
			{
				if (callback != null)
				{
					callback();
				}
			});
		}

		public void Flush(Packet.FinishDelegate callback = null)
		{
			if (_currentPacket == null)
			{
				_currentPacket = new Packet();
			}
			_currentPacketFlushed = true;
			if (callback != null)
			{
				Packet currentPacket = _currentPacket;
				currentPacket.Finished = (Packet.FinishDelegate)Delegate.Combine(currentPacket.Finished, callback);
			}
		}

		public void Start()
		{
			SetStartValues();
			if (RequestSetup == null)
			{
				throw new MissingComponentException("Request setup callback not assigned.");
			}
			if (_updateCoroutine == null)
			{
				_updateCoroutine = _behaviour.StartCoroutine(UpdateCoroutine());
			}
		}

		public void Stop()
		{
			if (_updateCoroutine != null)
			{
				_behaviour.StopCoroutine(_updateCoroutine);
				_updateCoroutine = null;
			}
		}

		public void Dispose()
		{
			Stop();
			Reset();
			_autoSync = null;
			TrackEvent = null;
			if (_appEvents != null)
			{
				DisconnectAppEvents(_appEvents);
			}
		}

		private IEnumerator UpdateCoroutine()
		{
			while (true)
			{
				Update();
				yield return true;
			}
		}

		private void Update()
		{
			if (_lastSendTimestamp + (long)_currentSendInterval < CurrentTimestamp)
			{
				SendUpdate();
			}
		}

		public void Send(Action finish = null)
		{
			if (_sending)
			{
				_pendingSend = true;
				_sendFinish = (Action)Delegate.Combine(_sendFinish, finish);
				return;
			}
			_sending = true;
			if (_sendingPacket != null)
			{
				DoSend(_sendingPacket, delegate
				{
					if (_sendingPacket == null)
					{
						SendCurrent(finish);
					}
					else
					{
						if (finish != null)
						{
							finish();
						}
						AfterSend();
					}
				});
			}
			else
			{
				SendCurrent(finish);
			}
		}

		private void SendCurrent(Action finish = null)
		{
			Packet packet = PrepareNextPacket(false);
			DoSend(packet, delegate
			{
				if (finish != null)
				{
					finish();
				}
				AfterSend();
			});
		}

		private void AfterSend()
		{
			_sending = false;
			if (_pendingSend)
			{
				_pendingSend = false;
				Action sendFinish = _sendFinish;
				_sendFinish = null;
				Send(sendFinish);
			}
		}

		private Packet PrepareNextPacket(bool withPing)
		{
			if (_sendingPacket != null)
			{
				return _sendingPacket;
			}
			if (_currentPacket != null && (_currentPacketFlushed || _currentPacket.Atomic))
			{
				_sendingPacket = _currentPacket;
				_currentPacketFlushed = false;
				_currentPacket = null;
				return _sendingPacket;
			}
			if (withPing && PingEnabled)
			{
				_sendingPacket = new Packet();
				return _sendingPacket;
			}
			return null;
		}

		private void SendUpdate()
		{
			if (_autoSyncEnabled && _autoSync != null)
			{
				Attr attr = null;
				try
				{
					attr = _autoSync();
				}
				catch (Exception e)
				{
					CatchException(e);
				}
				if (attr != null)
				{
					int hashCode = attr.GetHashCode();
					if (hashCode != _lastAutoSyncDataHash)
					{
						_lastAutoSyncDataHash = hashCode;
						Add(new SyncCommand(attr));
					}
					Flush();
				}
			}
			if (!_sending)
			{
				_sending = true;
				Packet packet = PrepareNextPacket(true);
				DoSend(packet, AfterSend);
			}
		}

		private void BeforePacketSent(Packet packet)
		{
			if (!packet.HasId)
			{
				packet.Id = _lastPacketId;
				_lastPacketId++;
			}
		}

		private void AfterPacketSent(Packet packet, bool success)
		{
			if (success)
			{
				if (_sendingPacket == packet)
				{
					_sendingPacket = null;
				}
				_sentPackets.Add(packet);
			}
			ApplyBackoff(success);
		}

		private void DoSend(Packet packet, Action finish)
		{
			if (packet == null)
			{
				if (finish != null)
				{
					finish();
				}
				return;
			}
			BeforePacketSent(packet);
			Attr attr = packet.ToRequestAttr();
			if (_pendingAcks.Count > 0)
			{
				AttrDic asDic = attr.AsDic;
				if (asDic != null)
				{
					AttrList attrList = new AttrList();
					_sendingAcks = new List<string>(_pendingAcks);
					foreach (string sendingAck in _sendingAcks)
					{
						attrList.AddValue(sendingAck);
					}
					asDic.Set("acks", attrList);
				}
			}
			HttpRequest httpRequest = new HttpRequest();
			httpRequest.Body = new JsonAttrSerializer().Serialize(attr);
			httpRequest.AddHeader("Content-Type", "application/json");
			httpRequest.AddHeader("Accept", "application/json");
			httpRequest.AcceptCompressed = true;
			httpRequest.CompressBody = true;
			httpRequest.Priority = HttpRequestPriority.High;
			if (Math.Abs(httpRequest.Timeout) < Mathf.Epsilon)
			{
				httpRequest.Timeout = _currentTimeout;
			}
			if (RequestSetup != null)
			{
				try
				{
					RequestSetup(httpRequest, "packet");
				}
				catch (Exception e)
				{
					CatchException(e);
				}
			}
			if (!httpRequest.HasParam("session_id"))
			{
				if (finish != null)
				{
					finish();
				}
				return;
			}
			_lastSendTimestamp = CurrentTimestamp;
			_httpConn = _httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				ProcessResponse(resp, packet);
				if (finish != null)
				{
					finish();
				}
			});
		}

		private void ProcessResponse(HttpResponse resp, Packet packet)
		{
			this.ResponseReceive(resp);
			if (IgnoreResponses)
			{
				AfterPacketSent(packet, true);
				foreach (PackedCommand item in packet)
				{
					if (item.Finished != null)
					{
						try
						{
							item.Finished(item.Command, null, null);
						}
						catch (Exception e)
						{
							CatchException(e);
						}
					}
				}
				if (packet.Finished != null)
				{
					packet.Finished(null);
				}
				foreach (string sendingAck in _sendingAcks)
				{
					_pendingAcks.Remove(sendingAck);
				}
				_sendingAcks.Clear();
				return;
			}
			bool flag = CheckSync(resp);
			AfterPacketSent(packet, flag);
			if (flag)
			{
				AttrDic attrDic = ParseResponse(resp);
				if (attrDic != null)
				{
					ValidateResponse(attrDic);
				}
			}
		}

		private void ApplyBackoff(bool success)
		{
			if (success)
			{
				long num = CurrentTimestamp - _lastSendTimestamp;
				_currentTimeout = Mathf.Max(num, Timeout);
			}
			else
			{
				_currentTimeout *= BackoffMultiplier;
			}
		}

		private void NotifyError(CommandQueueErrorType type, Error err, int httpCode = 0)
		{
			if (err.Code == 0)
			{
				err.Code = (int)type;
			}
			if (TrackEvent != null)
			{
				AttrDic attrDic = new AttrDic();
				AttrDic attrDic2 = new AttrDic();
				attrDic.Set("error", attrDic2);
				AttrDic attrDic3 = new AttrDic();
				attrDic2.Set("sync", attrDic3);
				attrDic3.SetValue("error_type", (int)type);
				attrDic3.SetValue("error_desc", err.Msg);
				attrDic3.SetValue("error_code", httpCode);
				TrackEvent("errors.sync", attrDic);
			}
			if (this.GeneralError != null)
			{
				this.GeneralError(type, err);
			}
		}

		private void NotifySyncChange()
		{
			if (TrackEvent != null)
			{
				AttrDic attrDic = new AttrDic();
				AttrDic attrDic2 = new AttrDic();
				attrDic.Set("game", attrDic2);
				attrDic2.SetValue("synced", _synced);
				TrackEvent("sync.change", attrDic);
			}
			this.SyncChange();
		}

		private bool CheckSync(HttpResponse resp)
		{
			bool synced = _synced;
			_synced = !resp.HasConnectionError && resp.StatusCode < 500;
			CheckChangeSync(synced);
			if (!_synced && MaxOutOfSyncInterval > 0 && _syncTimestamp + MaxOutOfSyncInterval < CurrentTimestamp)
			{
				NotifyError(CommandQueueErrorType.OutOfSync, new Error("Too much time passed without sync."));
			}
			return _synced;
		}

		private void CheckChangeSync(bool value)
		{
			if (value != _synced)
			{
				_syncTimestamp = CurrentTimestamp;
				NotifySyncChange();
			}
		}

		private AttrDic ParseResponse(HttpResponse resp)
		{
			AttrDic attrDic = null;
			string msg = "Could not parse json response.";
			try
			{
				attrDic = new JsonAttrParser().Parse(resp.Body).AsDic;
			}
			catch (Exception ex)
			{
				msg = ex.ToString();
			}
			if (resp.HasError)
			{
				switch (resp.StatusCode)
				{
				case 482:
					NotifyError(CommandQueueErrorType.SessionLost, resp.Error, resp.StatusCode);
					break;
				case 472:
					NotifyError(CommandQueueErrorType.ClockChange, resp.Error, resp.StatusCode);
					break;
				default:
					NotifyError(CommandQueueErrorType.HttpResponse, resp.Error, resp.StatusCode);
					break;
				}
				return null;
			}
			if (attrDic == null)
			{
				NotifyError(CommandQueueErrorType.InvalidJson, new Error(msg));
			}
			return attrDic;
		}

		private Packet GetSentPacket(string sid)
		{
			int result;
			if (int.TryParse(sid, out result))
			{
				foreach (Packet sentPacket in _sentPackets)
				{
					if (result == sentPacket.Id)
					{
						return sentPacket;
					}
				}
			}
			return null;
		}

		private void ValidateResponse(Attr data, PackedCommand pcmd)
		{
			if (pcmd == null)
			{
				return;
			}
			Error error = null;
			if (error == null)
			{
				error = AttrUtils.GetError(data);
			}
			if (error == null && pcmd.Command != null)
			{
				error = pcmd.Command.Validate(data);
			}
			if (pcmd.Finished != null)
			{
				try
				{
					pcmd.Finished(pcmd.Command, error, data);
				}
				catch (Exception e)
				{
					CatchException(e);
				}
			}
			if (error != null)
			{
				this.CommandError(pcmd.Command, error, data);
			}
		}

		private void ValidateResponse(Attr data, Packet packet)
		{
			if (packet == null)
			{
				return;
			}
			Error error = AttrUtils.GetError(data);
			if (error != null)
			{
				if (packet.Finished != null)
				{
					packet.Finished(error);
				}
				NotifyError(CommandQueueErrorType.ResponseJson, error);
				foreach (PackedCommand item in packet)
				{
					if (item.Finished != null)
					{
						try
						{
							item.Finished(item.Command, error, data);
						}
						catch (Exception e)
						{
							CatchException(e);
						}
					}
				}
				_sentPackets.Remove(packet);
				return;
			}
			AttrDic asDic = data.AsDic;
			if (asDic.ContainsKey("commands"))
			{
				AttrDic asDic2 = asDic.Get("commands").AsDic;
				foreach (KeyValuePair<string, Attr> item2 in asDic2)
				{
					PackedCommand command = packet.GetCommand(item2.Key);
					ValidateResponse(item2.Value, command);
					packet.Remove(command);
					if (command.Command != null)
					{
						_pendingAcks.Add(command.Command.Id);
					}
				}
			}
			if (packet.Count == 0)
			{
				if (packet.Finished != null)
				{
					packet.Finished(error);
				}
				_sentPackets.Remove(packet);
			}
		}

		private void ValidateResponse(AttrDic data)
		{
			Error error = AttrUtils.GetError(data);
			if (error != null)
			{
				NotifyError(CommandQueueErrorType.ResponseJson, error);
				return;
			}
			AttrDic asDic = data.Get("packets").AsDic;
			this.ResponseAttrReceive(asDic);
			foreach (KeyValuePair<string, Attr> item in asDic)
			{
				Packet sentPacket = GetSentPacket(item.Key);
				ValidateResponse(item.Value, sentPacket);
			}
			foreach (string sendingAck in _sendingAcks)
			{
				_pendingAcks.Remove(sendingAck);
			}
			_sendingAcks.Clear();
		}

		private void CatchException(Exception e)
		{
			Debug.LogException(e);
			NotifyError(CommandQueueErrorType.Exception, new Error(e.ToString()));
		}

		private void RaiseClockChangeError()
		{
			if (this.GeneralError != null)
			{
				this.GeneralError(CommandQueueErrorType.ClockChange, new Error("Clock changed to the past"));
			}
		}
	}
}
