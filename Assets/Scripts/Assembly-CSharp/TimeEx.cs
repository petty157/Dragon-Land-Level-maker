using System;
using UnityEngine;

public static class TimeEx
{
	private static DateTime dt2 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public static readonly int kDayInSeconds = 86400;

	public static int GetTimeStamp()
	{
		return (int)DateTime.UtcNow.Subtract(dt2).TotalSeconds;
	}

	public static int GetTimeStampLocal()
	{
		return (int)DateTime.Now.Subtract(dt2).TotalSeconds;
	}

	public static int GetTimeStampMidNight()
	{
		DateTime dateTime = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc);
		return (int)dateTime.Subtract(dt2).TotalSeconds;
	}

	public static double GetTimeStampMidNightD()
	{
		DateTime dateTime = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc);
		return dateTime.Subtract(dt2).TotalSeconds;
	}

	public static double GetTimeStampD()
	{
		return DateTime.UtcNow.Subtract(dt2).TotalSeconds;
	}

	public static int GetTimeNextDay()
	{
		DateTime dateTime = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc);
		int num = (int)dateTime.AddDays(1.0).Subtract(dt2).TotalSeconds;
		return Mathf.Max(num - GetTimeStampLocal(), 0);
	}

	public static double GetTimeStampM()
	{
		return DateTime.UtcNow.Subtract(dt2).TotalMilliseconds;
	}

	public static string GetDate()
	{
		return DateTime.Now.Year + "/" + DateTime.Now.Month + "/" + DateTime.Now.Day;
	}

	public static string GetHourMinute()
	{
		string text = string.Empty;
		if (DateTime.Now.Hour < 10)
		{
			text = "0";
		}
		text += DateTime.Now.Hour;
		if (DateTime.Now.Minute < 10)
		{
			text += "0";
		}
		return text + DateTime.Now.Minute;
	}

	public static string GetDayPrevious()
	{
		DateTime dateTime = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc);
		dateTime = dateTime.AddDays(-1.0);
		return dateTime.Year + "/" + dateTime.Month + "/" + dateTime.Day;
	}

	public static string GetDayPreviousForce(string date)
	{
		string[] array = date.Split('/');
		DateTime dateTime = new DateTime(array[0].ToInt(), array[1].ToInt(), array[2].ToInt(), 0, 0, 0, DateTimeKind.Utc).AddDays(-1.0);
		return dateTime.Year + "/" + dateTime.Month + "/" + dateTime.Day;
	}

	public static int GetTimeStampByDate(string date)
	{
		string[] array = date.Split('/');
		int result = 0;
		if (array.Length > 1)
		{
			DateTime dateTime = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc);
			DateTime dateTime2 = new DateTime(array[0].ToInt(), array[1].ToInt(), array[2].ToInt(), 0, 0, 0, DateTimeKind.Utc);
			result = (int)dateTime.Subtract(dt2).TotalSeconds - (int)dateTime2.Subtract(dt2).TotalSeconds;
		}
		return result;
	}

	public static double GetFakeTimeStamp()
	{
		return 999999999999.0;
	}
}
