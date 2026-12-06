public class TrackingSessionData
{
	private int _currentEventNumber = 1;

	public string SessionId { get; private set; }

	public int SessionStartServerTimestamp { get; private set; }

	public int SessionStartTimestamp { get; private set; }

	public int SessionLength { get; private set; }

	public int LastEventSentTS { get; private set; }

	public int DeltaServerTimestamp
	{
		get
		{
			return SessionStartServerTimestamp - SessionStartTimestamp;
		}
	}

	public bool IsValidSession
	{
		get
		{
			return !string.IsNullOrEmpty(SessionId) && TimeEx.GetTimeStamp() - LastEventSentTS < SessionLength;
		}
	}

	public TrackingSessionData()
	{
		Init();
	}

	private void Init()
	{
		_currentEventNumber = 1;
		SessionId = string.Empty;
	}

	public void Expire()
	{
		SessionStartTimestamp = 0;
		Init();
	}

	public int GetCurrentEventNumber()
	{
		return _currentEventNumber;
	}

	public void IncreaseEventNumber()
	{
		_currentEventNumber++;
	}

	public void RefreshSessionTS()
	{
		LastEventSentTS = TimeEx.GetTimeStamp();
	}

	public void StartSession(string sessionId, int serverTimeStamp, int sessionLength)
	{
		SessionId = sessionId;
		SessionStartServerTimestamp = serverTimeStamp;
		SessionStartTimestamp = TimeEx.GetTimeStamp();
		SessionLength = sessionLength;
		LastEventSentTS = TimeEx.GetTimeStamp();
		_currentEventNumber = 1;
	}
}
