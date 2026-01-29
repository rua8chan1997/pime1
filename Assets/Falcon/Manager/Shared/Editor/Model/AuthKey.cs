    /*
     * Author: ngocdx
     * Email: ngocdx@falcongames.com
     * Company: Falcon Games
     * Date: 2025-07-30
     */


namespace Falcon.Manager.Shared
{
	using System;
	using System.Runtime.InteropServices;

	[Serializable]
	[StructLayout(LayoutKind.Auto)]
	public struct AuthKey
	{
		public string username;
		public string password;

		public AuthKey(string username, string password)
		{
			this.username = username;
			this.password = password;
		}
	}
}