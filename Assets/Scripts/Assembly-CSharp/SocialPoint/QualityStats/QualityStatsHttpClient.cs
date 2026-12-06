using System;
using System.Collections.Generic;
using System.Text;
using SocialPoint.Network;
using SocialPoint.Utils;

namespace SocialPoint.QualityStats
{
	public class QualityStatsHttpClient : IDisposable, IHttpClient
	{
		public class Data
		{
			public int Amount;

			public double SumSize;

			public double SumTimes;

			public double SumWaitTimes;

			public double SumConnectionTimes;

			public double SumTransferTimes;

			public Data()
			{
				Amount = 0;
				SumSize = 0.0;
				SumTimes = 0.0;
				SumWaitTimes = 0.0;
				SumConnectionTimes = 0.0;
				SumTransferTimes = 0.0;
			}

			public override string ToString()
			{
				return string.Format("[Data: Amount={0}, SumSize={1} SumTimes={2}, SumWaitTimes={3}, SumConnectionTimes={4}, SumTransferTimes={5}]", Amount, SumTimes, SumWaitTimes, SumConnectionTimes, SumTransferTimes);
			}
		}

		public class MRequests : Dictionary<int, Data>
		{
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				using (Enumerator enumerator = GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<int, Data> current = enumerator.Current;
						string value = string.Format("[Request: key={0}, Value={1}]", current.Key, current.Value);
						stringBuilder.Append(value);
					}
				}
				return stringBuilder.ToString();
			}
		}

		public class Stats
		{
			public double DataDownloaded;

			public double SumDownloadSpeed;

			public MRequests Requests;

			public Stats()
			{
				DataDownloaded = 0.0;
				SumDownloadSpeed = 0.0;
				Requests = new MRequests();
			}

			public override string ToString()
			{
				return string.Format("[Stats: DataDownloaded={0}, SumDownloadSpeed={1}, Requests={2}]", DataDownloaded, SumDownloadSpeed, Requests);
			}
		}

		public class MStats : Dictionary<string, Stats>
		{
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				using (Enumerator enumerator = GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, Stats> current = enumerator.Current;
						string value = string.Format("[Request: key={0}, Value={1}]", current.Key, current.Value);
						stringBuilder.Append(value);
					}
				}
				return stringBuilder.ToString();
			}
		}

		private IHttpClient _client;

		private MStats _data;

		[Obsolete]
		public string DefaultProxy
		{
			set
			{
				_client.DefaultProxy = value;
			}
		}

		public event HttpRequestDelegate RequestSetup;

		public QualityStatsHttpClient(IHttpClient client)
		{
			_client = client;
			if (_client == null)
			{
				throw new ArgumentNullException("_client", "_client cannot be null or empty!");
			}
			_data = new MStats();
		}

		public IHttpConnection Send(HttpRequest request, HttpResponseDelegate del = null)
		{
			if (this.RequestSetup != null)
			{
				this.RequestSetup(request);
			}
			DateTime start = TimeUtils.Now;
			Uri url = request.Url;
			return _client.Send(request, delegate(HttpResponse response)
			{
				NewTrace(url, start, response);
				if (del != null)
				{
					del(response);
				}
			});
		}

		public virtual void Dispose()
		{
			_client.Dispose();
		}

		public MStats getStats()
		{
			return _data;
		}

		public void Reset()
		{
			_data.Clear();
		}

		private void NewTrace(Uri url, DateTime start, HttpResponse response)
		{
			if (!(url == null))
			{
				Stats value;
				if (!_data.TryGetValue(url.ToString(), out value))
				{
					value = new Stats();
					_data[url.ToString()] = value;
				}
				value.DataDownloaded += response.DownloadSize / 1024.0;
				value.SumDownloadSpeed += response.DownloadSpeed / 1024.0;
				Data value2;
				if (!value.Requests.TryGetValue(response.StatusCode, out value2))
				{
					value2 = new Data();
					value.Requests[response.StatusCode] = value2;
				}
				value2.Amount++;
				value2.SumTimes += response.Duration;
				value2.SumSize += response.DownloadSize / 1024.0;
				DateTime now = TimeUtils.Now;
				value2.SumWaitTimes += (now - start).TotalSeconds - response.Duration;
				value2.SumConnectionTimes += response.ConnectionDuration;
				value2.SumTransferTimes += response.TransferDuration;
			}
		}
	}
}
