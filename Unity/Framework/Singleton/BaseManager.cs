using System.Reflection;
using UnityEngine;

/// <summary>
/// 非MonoBehaviour单例模式基类
/// 使用方式：继承此类并将构造函数设为private
/// 例: public class GameMgr : BaseManager<GameMgr> { private GameMgr(){} }
/// </summary>
public abstract class BaseManager<T> where T : class
{
    private static T _instance;
    private static readonly object _lock = new object();

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        // 通过反射调用私有无参构造函数，保证外部无法new
                        var type = typeof(T);
                        var ctor = type.GetConstructor(
                            BindingFlags.Instance | BindingFlags.NonPublic,
                            null, System.Type.EmptyTypes, null);

                        if (ctor != null)
                            _instance = ctor.Invoke(null) as T;
                        else
                            Debug.LogError($"[BaseManager] {type.Name} 缺少私有无参构造函数!");
                    }
                }
            }
            return _instance;
        }
    }
}
