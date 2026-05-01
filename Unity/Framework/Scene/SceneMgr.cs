using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class SceneMgr : BaseManager<SceneMgr>
{
    private SceneMgr() { }

    public void LoadScene(string name, UnityAction callBack = null)
    {
        SceneManager.LoadScene(name);
        callBack?.Invoke();
    }

    public void LoadSceneAsync(string name, UnityAction callBack = null)
    {
        MonoMgr.Instance.StartCoroutine(ReallyLoadSceneAsync(name, callBack));
    }

    private IEnumerator ReallyLoadSceneAsync(string name, UnityAction callBack)
    {
        AsyncOperation ao = SceneManager.LoadSceneAsync(name);
        while (!ao.isDone)
        {
            EventCenter.Instance.EventTrigger("SceneLoadProgress", ao.progress);
            yield return null;
        }
        EventCenter.Instance.EventTrigger("SceneLoadProgress", 1f);
        callBack?.Invoke();
    }
}
