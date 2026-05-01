using UnityEngine;

/// <summary>
/// 手动挂载式MonoBehaviour单例基类
/// 使用方式：继承此类并手动挂载到场景对象上
/// </summary>
public class SingletonMono<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;

    public static T Instance => _instance;

    protected virtual void Awake()
    {
        if (_instance != null)
        {
            Destroy(this);
            return;
        }
        _instance = this as T;
        DontDestroyOnLoad(gameObject);
    }
}
