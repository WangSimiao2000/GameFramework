using UnityEngine;

/// <summary>
/// 自动创建式MonoBehaviour单例基类
/// 使用方式：直接通过Instance访问，自动创建GameObject并挂载
/// 推荐用于需要Coroutine的管理器
/// </summary>
public class SingletonAutoMono<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                var obj = new GameObject(typeof(T).Name);
                _instance = obj.AddComponent<T>();
                DontDestroyOnLoad(obj);
            }
            return _instance;
        }
    }
}
