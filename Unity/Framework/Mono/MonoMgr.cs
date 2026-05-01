using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 公共Mono管理器 - 为非MonoBehaviour类提供Update/Coroutine能力
/// </summary>
public class MonoMgr : SingletonAutoMono<MonoMgr>
{
    private event UnityAction updateEvent;
    private event UnityAction fixedUpdateEvent;
    private event UnityAction lateUpdateEvent;

    public void AddUpdateListener(UnityAction func) => updateEvent += func;
    public void RemoveUpdateListener(UnityAction func) => updateEvent -= func;

    public void AddFixedUpdateListener(UnityAction func) => fixedUpdateEvent += func;
    public void RemoveFixedUpdateListener(UnityAction func) => fixedUpdateEvent -= func;

    public void AddLateUpdateListener(UnityAction func) => lateUpdateEvent += func;
    public void RemoveLateUpdateListener(UnityAction func) => lateUpdateEvent -= func;

    private void Update() => updateEvent?.Invoke();
    private void FixedUpdate() => fixedUpdateEvent?.Invoke();
    private void LateUpdate() => lateUpdateEvent?.Invoke();
}
