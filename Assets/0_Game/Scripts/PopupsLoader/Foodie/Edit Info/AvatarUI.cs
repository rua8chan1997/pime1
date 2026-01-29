using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.IO;
using UnityEngine.Networking;

public class AvatarUI : MonoBehaviour
{
    [SerializeField] private Image avatarIcon;

    public static Action<int, string> OnChangeAvatar;
    
    private int _code = -1;
    private int _currentAvatar = -99;

    private void Start()
    {
        OnChangeAvatar += OnMyDataChanged;
    }
    private void OnDestroy()
    {
        OnChangeAvatar -= OnMyDataChanged;
    }

    public void Init(int code, int avatarId, string avatarUrl)
    {
        this._code = code;

        if (_currentAvatar == avatarId)
            return;

        _currentAvatar = avatarId;

        if (!string.IsNullOrEmpty(avatarUrl) && avatarId == -1)
        {
            AvatarService.LoadAvatar(this, code, avatarUrl, sprite =>
            {
                if (this != null && avatarIcon != null)
                    avatarIcon.sprite = sprite;
            });
        }
        else
        {
            avatarIcon.sprite = AvatarService.GetAvatarSprite(avatarId + 1);
        }
    }
    
    public void OnMyDataChanged(int avatarId, string avatarUrl)
    {
    }

    public void OnEditMyInfoClick()
    {
    }
}


public static class AvatarService
{
    private static Sprite DefaultAvatar => GetAvatarSprite(1);

    private static string GetSavePath(int code)
    {
        return Path.Combine(Application.persistentDataPath, code + ".png");
    }

    public static Sprite GetAvatarSprite(int avatarId)
    {
        return Resources.Load<Sprite>("Avatar/" + avatarId);
    }

    public static void LoadAvatar(MonoBehaviour owner, int code, string url, Action<Sprite> callback)
    {
        if (owner == null)
            return;

        owner.StartCoroutine(LoadAvatarCoroutine(code, url, callback));
    }

    private static IEnumerator LoadAvatarCoroutine(int code, string url, Action<Sprite> callback)
    {
        var fileSprite = TryLoadFromFile(code);
        if (fileSprite != null)
        {
            callback?.Invoke(fileSprite);
            yield break;
        }
        
        Sprite spriteFromUrl = null;
        yield return LoadFromUrl(code, url, s => spriteFromUrl = s);

        if (spriteFromUrl != null)
        {
            callback?.Invoke(spriteFromUrl);
            yield break;
        }

        Sprite spriteFromCdn = null;
        yield return LoadFromCDN(code, s => spriteFromCdn = s);

        if (spriteFromCdn != null)
        {
            callback?.Invoke(spriteFromCdn);
            yield break;
        }
        
        callback?.Invoke(DefaultAvatar);
    }
    
    private static Sprite TryLoadFromFile(int code)
    {
        try
        {
            string path = GetSavePath(code);
            if (!File.Exists(path))
                return null;

            byte[] bytes = File.ReadAllBytes(path);
            Texture2D tex = new Texture2D(2, 2);
            tex.LoadImage(bytes);

            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        }
        catch (Exception e)
        {
            Debug.LogError("Load avatar from file failed: " + e);
            return null;
        }
    }
    
    private static IEnumerator LoadFromUrl(int code, string url, Action<Sprite> callback)
    {
        if (string.IsNullOrEmpty(url))
        {
            callback?.Invoke(null);
            yield break;
        }

        using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(url))
        {
            www.timeout = 10;
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Avatar URL download failed: " + www.error);
                callback?.Invoke(null);
                yield break;
            }

            Sprite sprite = TryCreateSpriteAndCache(code, www);
            callback?.Invoke(sprite);
        }
    }
    
    private static IEnumerator LoadFromCDN(int code, Action<Sprite> callback)
    {
        string url = "https://screw-cdn.data4game.com/avatars/" + code + ".jpg";

        using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(url))
        {
            www.timeout = 10;
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Avatar CDN download failed: " + www.error);
                callback?.Invoke(null);
                yield break;
            }

            Sprite sprite = TryCreateSpriteAndCache(code, www);
            callback?.Invoke(sprite);
        }
    }

    private static Sprite TryCreateSpriteAndCache(int code, UnityWebRequest www)
    {
        try
        {
            Texture2D tex = DownloadHandlerTexture.GetContent(www);
            if (tex == null)
                return null;

            // Save cache
            byte[] bytes = tex.EncodeToPNG();
            File.WriteAllBytes(GetSavePath(code), bytes);

            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        }
        catch (Exception e)
        {
            Debug.LogError("Create sprite & cache failed: " + e);
            return null;
        }
    }
}

