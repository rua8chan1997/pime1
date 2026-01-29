/*
     * Author: ngocdx
     * Email: ngocdx@falcongames.com
     * Company: Falcon Games
     * Date: 2025-08-04
     */


namespace Falcon.Manager.Shared
{
	using System.Collections.Generic;
	using System.Threading;
	using System.Threading.Tasks;
	using Falcon.Helpers.Devkit;
	using Newtonsoft.Json;
	using Newtonsoft.Json.Linq;
	using UnityEngine;

	public class CMSService
	{
		private readonly AuthKey _authKey;

		private string _token;

		public CMSService(AuthKey authKey)
		{
			_authKey = authKey;
		}

		public async Task<bool> AuthenticateAsync(CancellationToken token)
		{
			return false;
		}

		public async Task<Dictionary<string, RegistryEntry>> GetUserModules()
		{
			return new Dictionary<string, RegistryEntry>();
		}
	}
}
