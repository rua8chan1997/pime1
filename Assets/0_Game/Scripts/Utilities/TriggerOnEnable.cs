using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class TriggerOnEnable : MonoBehaviour
{
    [SerializeField] private float delayTime;
    [SerializeField] private UnityEvent onTriggered;

    private Coroutine _delayCoroutine;

    private void OnEnable()
    {
        if (_delayCoroutine != null)
        {
            StopCoroutine(_delayCoroutine);
        }
        _delayCoroutine = StartCoroutine(DelayedTrigger());
    }

    private void OnDisable()
    {
        if (_delayCoroutine != null)
        {
            StopCoroutine(_delayCoroutine);
            _delayCoroutine = null;
        }
    }

    private IEnumerator DelayedTrigger()
    {
        yield return new WaitForSeconds(delayTime);
        onTriggered?.Invoke();
        _delayCoroutine = null;
    }
}
