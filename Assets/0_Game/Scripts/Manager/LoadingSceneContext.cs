using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Game.GameTracker;

public class LoadingSceneContext : MonoBehaviour
{
    [SerializeField] private string sceneNameToLoad = "Play";

    private void Start()
    {
        Application.targetFrameRate = 60;

        GameTrackerWrapper.Instance.OnGameLogin();

        StartCoroutine(LoadSceneProcessCoroutine());
    }

    private IEnumerator LoadSceneProcessCoroutine()
    {
        yield return null;

      SceneManager.LoadSceneAsync(sceneNameToLoad);
       
    }
}