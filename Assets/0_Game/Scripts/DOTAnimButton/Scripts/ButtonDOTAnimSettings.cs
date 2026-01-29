using UnityEngine;

[CreateAssetMenu(fileName = "Button DOT Animation Settings", menuName = "Utilities/UI/ButtonAnimation")]
public class ButtonDOTAnimSettings : ScriptableObject
{
    [Header("__ DURATION __")]
    [SerializeField] protected float duration = 0.1f;
    
    [Header("__ POSITION __")]
    [SerializeField] protected Vector2 toLocalRelativePos;
    [SerializeField] protected AnimationCurve moveLocalPosAnimCurve = AnimationCurve.Linear(0, 0, 1, 1);

    [Header("__ ROTATION __")]
    [SerializeField] protected float toZAngle;
    [SerializeField] protected AnimationCurve rotateAnimCurve = AnimationCurve.Linear(0, 0, 1, 1);
    
    [Header("__ SCALE __")]
    [SerializeField] protected Vector2 toScale = Vector2.one * 0.95f;
    [SerializeField] protected AnimationCurve scaleAnimCurve = AnimationCurve.Linear(0, 0, 1, 1);

    #region ENCAPSULATION
    // Duration
    public float Duration => duration;
    
    // Position
    public Vector2 ToLocalRelativePos => toLocalRelativePos;
    public AnimationCurve MoveLocalPosAnimCurve => moveLocalPosAnimCurve;

    // Rotation
    public float ToZAngle => toZAngle;
    public AnimationCurve RotateAnimCurve => rotateAnimCurve;

    // Scale
    public Vector2 ToScale => toScale;
    public AnimationCurve ScaleAnimCurve => scaleAnimCurve;

    #endregion

    public void InitDefault()
    {
        duration = 0.1f;
        toLocalRelativePos = Vector2.zero;
        moveLocalPosAnimCurve = AnimationCurve.Linear(0, 0, 1, 1);

        toZAngle = 0;
        rotateAnimCurve = AnimationCurve.Linear(0, 0, 1, 1);
    
        toScale = Vector2.one * 0.95f;
        scaleAnimCurve = AnimationCurve.Linear(0, 0, 1, 1);
    }
}