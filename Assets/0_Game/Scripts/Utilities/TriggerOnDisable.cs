using UnityEngine;
using UnityEngine.Events;

public class TriggerOnDisable : MonoBehaviour
{
    [SerializeField] private UnityEvent onTriggered;

    private void OnDisable()
    {
        onTriggered?.Invoke();
    }
}
