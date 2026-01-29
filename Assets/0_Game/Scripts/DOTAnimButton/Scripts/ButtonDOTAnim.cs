using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonDOTAnim : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    #region Shared Setting

    private static bool LoadedSetting => _setting != null;

    private static ButtonDOTAnimSettings _setting = null;
    private static ButtonDOTAnimSettings Settings
    {
        get
        {
            if (!LoadedSetting)
            {
                var settingAssetName = "Button DOT Animation Settings";
                var setting = Resources.Load<ButtonDOTAnimSettings>(settingAssetName);
                if (setting != null)
                {
                    _setting = setting;
                    Debug.Log($"[Button DOT Anim] Load {settingAssetName} success!");
                }
                else
                {
                    Debug.LogError($"[Danger] {settingAssetName} cannot be found!!! Use new default setting!");
                    var newDefaultSettings = ScriptableObject.CreateInstance<ButtonDOTAnimSettings>();
                    newDefaultSettings.InitDefault();
                    _setting = newDefaultSettings;
                }
            }

            return _setting;
        }
    }

    #endregion

    [SerializeField] protected float duration = 0.1f;
    
    [Header("POSITION")] 
    [SerializeField] protected bool position = false;

    [Header("ROTATION")] 
    [SerializeField] protected bool rotation = false;

    [Header("SCALE")] 
    [SerializeField] protected bool scale = false;

    [Header("CUSTOM TRANSFORM")]
    [Tooltip("[VN] Nếu để trống thì mặc định lấy Transform của GameObject chứa nó!")]
    [SerializeField] protected Transform customTransform; 
    
    private Sequence seq;

    private bool initialized = false;
    private Vector3 defaultLocalPos = Vector3.zero;
    private Vector3 defaultRotation = Vector3.zero;
    private Vector3 defaultLocalScale = Vector3.one;

    private Transform CustomTransform
    {
        get
        {
            if (customTransform == null)
            {
                Debug.Log("Register Button DOT Anim transform");
                customTransform = transform;
            }
            return customTransform;
        }
    }

    private void Init()
    {
        if (!initialized && customTransform != null)
        {
            var transformBuffer = CustomTransform;
            defaultLocalPos = transformBuffer.localPosition;
            defaultRotation = transformBuffer.rotation.eulerAngles;
            defaultLocalScale = transformBuffer.localScale;
            initialized = true;
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        seq?.Kill();
        seq = DOTween.Sequence();
        
        Init();
        if (customTransform == null) return;
        if (position)
        {
            seq.Insert(0, CustomTransform.DOLocalMove(Settings.ToLocalRelativePos, duration).SetRelative(true).SetEase(Settings.MoveLocalPosAnimCurve));
        }

        if (rotation)
        {
            seq.Insert(0, CustomTransform.DOLocalRotate(new Vector3(0, 0, Settings.ToZAngle), duration).SetRelative(true).SetEase(Settings.RotateAnimCurve));
        }

        if (scale)
        {
            seq.Insert(0, CustomTransform.DOScale(Settings.ToScale, duration).SetEase(Settings.ScaleAnimCurve));
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        seq?.Kill();
        seq = DOTween.Sequence();
        
        Init();
        if (customTransform == null) return;
        if (position)
        {
            seq.Insert(0, CustomTransform.DOLocalMove(defaultLocalPos, duration).SetEase(Settings.MoveLocalPosAnimCurve));
        }

        if (rotation)
        {
            seq.Insert(0, CustomTransform.DOLocalRotate(defaultRotation, duration).SetEase(Settings.RotateAnimCurve));
        }

        if (scale)
        {
            seq.Insert(0, CustomTransform.DOScale(defaultLocalScale, duration).SetEase(Settings.ScaleAnimCurve));
        }
    }

    private void Reset()
    {
        customTransform = transform;
    }
}
