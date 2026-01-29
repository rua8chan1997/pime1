/*
     * Author: ngocdx
     * Email: ngocdx@falcongames.com
     * Company: Falcon Games
     * Date: 2025-07-30
     */


namespace Falcon.Manager.Shared
{
	using System;
	using UnityEditor;
	using UnityEngine;

	public static class AuthKeyRepository
	{
		private const string AUTH_KEY = "AUTH_KEY";
		
		public static void Save(AuthKey authKey)
		{
			EditorPrefs.SetString(AUTH_KEY, JsonUtility.ToJson(authKey));
		}
        
		public static AuthKey GetKey()
		{
			return TryGetKey(out var key) ? key : throw new Exception("AuthKey not found");
		}

		public static bool HasKey()
		{
			return EditorPrefs.HasKey(AUTH_KEY);
		}
        
		public static void DeleteKey()
		{
			EditorPrefs.DeleteKey(AUTH_KEY);
		}
		
		public static bool TryGetKey(out AuthKey authKey)
		{
			if (EditorPrefs.HasKey(AUTH_KEY))
			{
				try
				{
					authKey = JsonUtility.FromJson<AuthKey>(EditorPrefs.GetString(AUTH_KEY));
					return true;
				}
				catch (Exception e)
				{
					Debug.LogException(e);
				}
			}
			
			authKey = default;
			return false;
		}
	}
}