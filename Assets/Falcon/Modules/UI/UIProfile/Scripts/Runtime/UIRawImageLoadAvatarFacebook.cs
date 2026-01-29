using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UIRawImageLoadAvatarFacebook : MonoBehaviour
    {
        public RawImage rawImage;
        private static Dictionary<string, Texture2D> _cachedTextures = new Dictionary<string, Texture2D>();

        public void Load(string avatarUrl)
        {
            //Clear
            rawImage.texture = null;

            if (!string.IsNullOrEmpty(avatarUrl))
            {
                // Check if texture is already cached
                if (_cachedTextures.ContainsKey(avatarUrl))
                {
                    rawImage.texture = _cachedTextures[avatarUrl];
                }
                else
                {
                    StartCoroutine(LoadImageFromUrl(avatarUrl));
                }
            }
        }

        private IEnumerator LoadImageFromUrl(string url)
        {
            UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Texture2D texture = DownloadHandlerTexture.GetContent(request);
                rawImage.texture = texture;
                
                // Cache the texture
                if (!_cachedTextures.ContainsKey(url))
                {
                    _cachedTextures[url] = texture;
                }
            }
            else
            {
                Debug.LogError($"Failed to load avatar image: {request.error}");
            }
        }
    }
}
