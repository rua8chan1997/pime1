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

	public class AuthController<T> : AViewController where T : ACMSValidatedController, new()
	{
		private string _username = string.Empty;
		private string _password = string.Empty;
		private CMSService _cmsService;
		
		public override void Edit(EditorWindow window)
		{
			if (AuthKeyRepository.TryGetKey(out var key))
			{
				try
				{
					_cmsService = new CMSService(key);
					return;
				}
				catch (Exception e)
				{
					Debug.LogException(e);
					AuthKeyRepository.DeleteKey();
					return;
				}
			}
			GUILayout.Space(20);
			GUIVertical(() =>
			{
				GUILayout.Space(20);
				GUILayout.Label("Username : ");
				_username = GUILayout.TextField(_username);
				GUILayout.Label("Password : ");
				_password = GUILayout.PasswordField(_password, '*');
				GUILayout.Space(5);
				if (!GUILayout.Button("Login", GUILayout.Width(100), GUILayout.Height(20))) return;
				var authKey = new AuthKey(_username, _password);
				_cmsService = new CMSService(authKey);
				AuthKeyRepository.Save(authKey);
			});
		}
		
		public override bool TryMoveNextController(out IViewController viewController)
		{
			if (_cmsService != null)
			{
				viewController = new CMSValidateController<T>(_cmsService);
				return true;
			}
			
			viewController = null;
			return false;
		}
	}
}