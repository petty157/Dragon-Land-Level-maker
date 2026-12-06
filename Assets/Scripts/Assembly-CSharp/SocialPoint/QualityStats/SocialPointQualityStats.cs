using System;
using System.Collections.Generic;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Hardware;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.QualityStats
{
	public class SocialPointQualityStats : IDisposable
	{
		public delegate void TrackEventDelegate(string eventName, AttrDic data, CommandErrorDelegate del = null);

		private const string kClientPerformanceStats = "client_performance.stats";

		private const string kClientPerformanceHttpRequest = "client_performance.http_request";

		private IDeviceInfo _deviceInfo;

		private List<QualityStatsHttpClient> _qualityStatsHttpClients;

		private DateTime _loadingStarted;

		private double _timeToMap;

		private bool _timeToMapSent;

		private IAppEvents _appEvents;

		public TrackEventDelegate TrackEvent { private get; set; }

		private IAppEvents AppEvents
		{
			get
			{
				return _appEvents;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("_appEvents", "_appEvents cannot be null or empty!");
				}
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

		public SocialPointQualityStats(IDeviceInfo deviceInfo, IAppEvents appEvents)
		{
			if (deviceInfo == null)
			{
				throw new ArgumentNullException("deviceInfo", "deviceInfo cannot be null or empty!");
			}
			_deviceInfo = deviceInfo;
			AppEvents = appEvents;
			_loadingStarted = default(DateTime);
			_timeToMapSent = false;
			_timeToMap = 0.0;
			_qualityStatsHttpClients = new List<QualityStatsHttpClient>();
			OnApplicationDidFinishLaunching();
		}

		public void Dispose()
		{
			if (_appEvents != null)
			{
				DisconnectAppEvents(_appEvents);
			}
		}

		public void AddQualityStatsHttpClient(QualityStatsHttpClient client)
		{
			_qualityStatsHttpClients.Add(client);
		}

		private void ConnectAppEvents(IAppEvents appEvents)
		{
			appEvents.RegisterWillGoBackground(100, OnAppWillGoBackground);
			appEvents.RegisterGameWasLoaded(0, OnGameLoaded);
		}

		private void DisconnectAppEvents(IAppEvents appEvents)
		{
			appEvents.UnregisterWillGoBackground(OnAppWillGoBackground);
			appEvents.UnregisterGameWasLoaded(OnGameLoaded);
		}

		private void OnApplicationDidFinishLaunching()
		{
			_loadingStarted = TimeUtils.Now.ToLocalTime();
		}

		private void OnGameLoaded()
		{
			DateTime dateTime = TimeUtils.Now.ToLocalTime();
			_timeToMap = (dateTime - _loadingStarted).TotalSeconds;
			if (_appEvents != null)
			{
				_appEvents.UnregisterGameWasLoaded(OnGameLoaded);
			}
		}

		private void OnAppWillGoBackground()
		{
			AttrDic stats = GetStats();
			SendClientPerformance(stats, "client_performance.stats");
			AttrList httpRequests = GetHttpRequests();
			foreach (Attr item in httpRequests)
			{
				AttrDic asDic = item.AsDic;
				SendClientPerformance(asDic, "client_performance.http_request");
			}
		}

		private void ResetQualityStatsHttpClients()
		{
			foreach (QualityStatsHttpClient qualityStatsHttpClient in _qualityStatsHttpClients)
			{
				qualityStatsHttpClient.Reset();
			}
		}

		private void SendClientPerformance(AttrDic data, string eventName)
		{
			if (TrackEvent != null)
			{
				TrackEvent(eventName, data);
			}
		}

		private AttrDic GetStats()
		{
			AttrDic attrDic = new AttrDic();
			AttrDic attrDic2 = new AttrDic();
			attrDic.Set("client", attrDic2);
			attrDic2.Set("memory_stats", GetMemoryData());
			attrDic2.Set("storage_stats", GetStorageData());
			attrDic2.Set("app_info", GetAppData());
			attrDic2.Set("network_stats", GetNetworkData());
			attrDic2.Set("performance", GetPerformanceData());
			return attrDic;
		}

		private AttrList GetHttpRequests()
		{
			AttrList attrList = new AttrList();
			QualityStatsHttpClient.MStats clientStats = GetClientStats();
			foreach (KeyValuePair<string, QualityStatsHttpClient.Stats> item in clientStats)
			{
				QualityStatsHttpClient.Stats value = item.Value;
				foreach (KeyValuePair<int, QualityStatsHttpClient.Data> request in value.Requests)
				{
					AttrDic performanceRequest = GetPerformanceRequest(item, request);
					attrList.Add(performanceRequest);
				}
			}
			return attrList;
		}

		private QualityStatsHttpClient.MStats GetClientStats()
		{
			QualityStatsHttpClient.MStats mStats = new QualityStatsHttpClient.MStats();
			foreach (QualityStatsHttpClient qualityStatsHttpClient in _qualityStatsHttpClients)
			{
				QualityStatsHttpClient.MStats stats = qualityStatsHttpClient.getStats();
				foreach (KeyValuePair<string, QualityStatsHttpClient.Stats> item in stats)
				{
					QualityStatsHttpClient.Stats value;
					if (!mStats.TryGetValue(item.Key, out value))
					{
						value = new QualityStatsHttpClient.Stats();
						mStats[item.Key] = value;
					}
					QualityStatsHttpClient.Stats value2 = item.Value;
					value.DataDownloaded += value2.DataDownloaded;
					value.SumDownloadSpeed += value2.SumDownloadSpeed;
					foreach (KeyValuePair<int, QualityStatsHttpClient.Data> request in value2.Requests)
					{
						QualityStatsHttpClient.Data value3;
						if (!value.Requests.TryGetValue(request.Key, out value3))
						{
							value3 = new QualityStatsHttpClient.Data();
							value.Requests[request.Key] = value3;
						}
						QualityStatsHttpClient.Data value4 = request.Value;
						value3.Amount += value4.Amount;
						value3.SumSize += value4.SumSize;
						value3.SumTimes += value4.SumTimes;
						value3.SumWaitTimes += value4.SumWaitTimes;
						value3.SumConnectionTimes += value4.SumConnectionTimes;
						value3.SumTransferTimes += value4.SumTransferTimes;
					}
				}
			}
			ResetQualityStatsHttpClients();
			return mStats;
		}

		private static AttrDic GetPerformanceRequest(KeyValuePair<string, QualityStatsHttpClient.Stats> statsIt, KeyValuePair<int, QualityStatsHttpClient.Data> dataIt)
		{
			AttrDic attrDic = new AttrDic();
			AttrDic attrDic2 = new AttrDic();
			AttrDic attrDic3 = new AttrDic();
			attrDic.Set("client", attrDic2);
			attrDic2.Set("performance", attrDic3);
			string key = statsIt.Key;
			attrDic3.SetValue("url", key);
			string val = dataIt.Key.ToString();
			attrDic3.SetValue("code", val);
			QualityStatsHttpClient.Data value = dataIt.Value;
			GetPerformanceData(attrDic3, value);
			return attrDic;
		}

		private static void GetPerformanceData(AttrDic performance, QualityStatsHttpClient.Data requestData)
		{
			double num = requestData.Amount;
			performance.SetValue("number_of_calls", requestData.Amount);
			performance.SetValue("avg_size", requestData.SumSize / num);
			performance.SetValue("avg_time", requestData.SumTimes / num);
			performance.SetValue("avg_wait_time", requestData.SumWaitTimes / num);
			performance.SetValue("avg_conn_time", requestData.SumConnectionTimes / num);
			performance.SetValue("avg_trans_time", requestData.SumTransferTimes / num);
		}

		private AttrDic GetMemoryData()
		{
			return new AttrDic();
		}

		private AttrDic GetStorageData()
		{
			return new AttrDic();
		}

		private AttrDic GetAppData()
		{
			IAppInfo appInfo = _deviceInfo.AppInfo;
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue("seed_id", appInfo.SeedId);
			attrDic.SetValue("id", appInfo.Id);
			attrDic.SetValue("version", appInfo.Version);
			attrDic.SetValue("short_version", appInfo.ShortVersion);
			attrDic.SetValue("language", appInfo.Language);
			attrDic.SetValue("country", appInfo.Country);
			attrDic.SetValue("stored_id", appInfo.Country);
			return attrDic;
		}

		private AttrDic GetNetworkData()
		{
			INetworkInfo networkInfo = _deviceInfo.NetworkInfo;
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue("connectivity", networkInfo.Connectivity.ToString());
			attrDic.SetValue("proxy_host", (!(networkInfo.Proxy != null)) ? string.Empty : networkInfo.Proxy.Host);
			attrDic.SetValue("port_proxy", (!(networkInfo.Proxy != null)) ? (-1) : networkInfo.Proxy.Port);
			return attrDic;
		}

		private AttrDic GetPerformanceData()
		{
			AttrDic attrDic = new AttrDic();
			AddSizeCacheDir(attrDic);
			AddTimeToMap(attrDic);
			return attrDic;
		}

		private static void AddSizeCacheDir(AttrDic dict)
		{
			dict.SetValue("size_cache_dir", Caching.spaceOccupied);
		}

		private void AddTimeToMap(AttrDic dict)
		{
			if (!_timeToMapSent && _timeToMap > 0.0)
			{
				dict.SetValue("time_to_map", _timeToMap);
				_timeToMapSent = true;
			}
		}
	}
}
