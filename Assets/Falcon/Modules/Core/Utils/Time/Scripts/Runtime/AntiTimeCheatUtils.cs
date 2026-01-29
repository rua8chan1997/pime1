namespace Falcon.Modules.Core.Utils.Time.Runtime
{
	using System;
	using UnityEngine;

	/// <summary>
	/// Utils class for using inside module
	/// </summary>
	internal static class AntiTimeCheatUtils
	{
		internal static Action<DateTime> onTimeServerUpdated;
		
		internal static DateTime GetDateTimeUTC()
		{
			return DateTime.UtcNow;
		}

		internal static void ListenToUpdateTimeFromServer()
		{
		}
	}
}