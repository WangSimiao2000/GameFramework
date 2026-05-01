using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ResMgr : BaseManager<ResMgr>
{
    private Dictionary<string, ResInfoBase> resDic = new Dictionary<string, ResInfoBase>();

    private ResMgr() { }

    public T Load<T>(string path) where T : Object
    {
        string resName = path + "_" + typeof(T).Name;
        ResInfo<T> info;
        if (!resDic.ContainsKey(resName))
        {
            T res = Resources.Load<T>(path);
            info = new ResInfo<T> { asset = res };
            info.AddRefCount();
            resDic.Add(resName, info);
            return res;
        }
        info = resDic[resName] as ResInfo<T>;
        info.AddRefCount();
        if (info.asset == null)
        {
            MonoMgr.Instance.StopCoroutine(info.coroutine);
            T res = Resources.Load<T>(path);
            info.asset = res;
            info.callBack?.Invoke(res);
            info.callBack = null;
            info.coroutine = null;
            return res;
        }
        return info.asset;
    }

    public void LoadAsync<T>(string path, UnityAction<T> callBack) where T : Object
    {
        string resName = path + "_" + typeof(T).Name;
        ResInfo<T> info;
        if (!resDic.ContainsKey(resName))
        {
            info = new ResInfo<T>();
            info.AddRefCount();
            resDic.Add(resName, info);
            info.callBack += callBack;
            info.coroutine = MonoMgr.Instance.StartCoroutine(ReallyLoadAsync<T>(path));
        }
        else
        {
            info = resDic[resName] as ResInfo<T>;
            info.AddRefCount();
            if (info.asset == null)
                info.callBack += callBack;
            else
                callBack?.Invoke(info.asset);
        }
    }

    private IEnumerator ReallyLoadAsync<T>(string path) where T : Object
    {
        ResourceRequest rq = Resources.LoadAsync<T>(path);
        yield return rq;

        string resName = path + "_" + typeof(T).Name;
        if (resDic.ContainsKey(resName))
        {
            var resInfo = resDic[resName] as ResInfo<T>;
            resInfo.asset = rq.asset as T;
            if (resInfo.refCount == 0)
                UnloadAsset<T>(path, true);
            else
            {
                resInfo.callBack?.Invoke(resInfo.asset);
                resInfo.callBack = null;
                resInfo.coroutine = null;
            }
        }
    }

    public void UnloadAsset<T>(string path, bool isDel = false)
    {
        string resName = path + "_" + typeof(T).Name;
        if (resDic.ContainsKey(resName))
        {
            var resInfo = resDic[resName] as ResInfo<T>;
            resInfo.SubRefCount();
            if (resInfo.asset != null && resInfo.refCount <= 0 && isDel)
            {
                resDic.Remove(resName);
                Resources.UnloadAsset(resInfo.asset as Object);
            }
        }
    }

    public void ClearDic(UnityAction callBack)
    {
        MonoMgr.Instance.StartCoroutine(ReallyClearDic(callBack));
    }

    private IEnumerator ReallyClearDic(UnityAction callBack)
    {
        resDic.Clear();
        yield return Resources.UnloadUnusedAssets();
        callBack?.Invoke();
    }
}

public abstract class ResInfoBase
{
    public int refCount;
}

public class ResInfo<T> : ResInfoBase
{
    public T asset;
    public UnityAction<T> callBack;
    public Coroutine coroutine;
    public bool isDel;

    public void AddRefCount() => ++refCount;
    public void SubRefCount() => --refCount;
}
