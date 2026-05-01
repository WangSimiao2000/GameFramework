using System.Collections.Generic;
using UnityEngine;

public interface IPoolObject
{
    void ResetInfo();
}

/// <summary>
/// 对象池管理器 - 支持GameObject池和数据结构类池
/// GameObject池需要预制体上挂载PoolObj脚本设置maxNum
/// </summary>
public class PoolMgr : BaseManager<PoolMgr>
{
    private Dictionary<string, PoolData> poolDic = new Dictionary<string, PoolData>();
    private Dictionary<string, PoolObjectBase> poolObjectDic = new Dictionary<string, PoolObjectBase>();
    private GameObject poolRoot;
    public static bool isOpenLayout = true;

    private PoolMgr()
    {
        if (isOpenLayout)
            poolRoot = new GameObject("Pool");
    }

    public GameObject GetObj(string name)
    {
        if (poolRoot == null && isOpenLayout)
            poolRoot = new GameObject("Pool");

        GameObject obj;

        if (!poolDic.ContainsKey(name) ||
            (poolDic[name].Count == 0 && poolDic[name].NeedCreate))
        {
            obj = GameObject.Instantiate(Resources.Load<GameObject>(name));
            obj.name = name;

            if (!poolDic.ContainsKey(name))
                poolDic.Add(name, new PoolData(poolRoot, name, obj));
            else
                poolDic[name].PushUsedList(obj);
        }
        else
        {
            obj = poolDic[name].Pop();
        }

        return obj;
    }

    public T GetObj<T>(string nameSpace = "") where T : class, IPoolObject, new()
    {
        string poolName = nameSpace + "_" + typeof(T).Name;
        if (poolObjectDic.ContainsKey(poolName))
        {
            var pool = poolObjectDic[poolName] as PoolObject<T>;
            if (pool.poolObjs.Count > 0)
                return pool.poolObjs.Dequeue();
        }
        return new T();
    }

    public void PushObj(GameObject obj)
    {
        poolDic[obj.name].Push(obj);
    }

    public void PushObj<T>(T obj, string nameSpace = "") where T : class, IPoolObject
    {
        if (obj == null) return;
        string poolName = nameSpace + "_" + typeof(T).Name;
        PoolObject<T> pool;
        if (poolObjectDic.ContainsKey(poolName))
            pool = poolObjectDic[poolName] as PoolObject<T>;
        else
        {
            pool = new PoolObject<T>();
            poolObjectDic.Add(poolName, pool);
        }
        obj.ResetInfo();
        pool.poolObjs.Enqueue(obj);
    }

    public void ClearPool()
    {
        poolDic.Clear();
        poolRoot = null;
        poolObjectDic.Clear();
    }
}

public abstract class PoolObjectBase { }

public class PoolObject<T> : PoolObjectBase where T : class
{
    public Queue<T> poolObjs = new Queue<T>();
}

public class PoolData
{
    private Stack<GameObject> dataStack = new Stack<GameObject>();
    private List<GameObject> usedList = new List<GameObject>();
    private int maxNum;
    private GameObject rootObj;

    public int Count => dataStack.Count;
    public bool NeedCreate => usedList.Count < maxNum;

    public PoolData(GameObject root, string name, GameObject usedObj)
    {
        if (PoolMgr.isOpenLayout)
        {
            rootObj = new GameObject(name);
            rootObj.transform.SetParent(root.transform);
        }
        PushUsedList(usedObj);
        var poolObj = usedObj.GetComponent<PoolObj>();
        maxNum = poolObj != null ? poolObj.maxNum : 50;
    }

    public GameObject Pop()
    {
        GameObject obj;
        if (Count > 0)
        {
            obj = dataStack.Pop();
            usedList.Add(obj);
        }
        else
        {
            obj = usedList[0];
            usedList.RemoveAt(0);
            usedList.Add(obj);
        }
        obj.SetActive(true);
        if (PoolMgr.isOpenLayout)
            obj.transform.SetParent(null);
        return obj;
    }

    public void Push(GameObject obj)
    {
        obj.SetActive(false);
        if (PoolMgr.isOpenLayout)
            obj.transform.SetParent(rootObj.transform);
        dataStack.Push(obj);
        usedList.Remove(obj);
    }

    public void PushUsedList(GameObject obj) => usedList.Add(obj);
}
