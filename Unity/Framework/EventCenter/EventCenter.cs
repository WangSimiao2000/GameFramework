using System.Collections.Generic;
using UnityEngine.Events;

public abstract class EventInfoBase { }

public class EventInfo<T> : EventInfoBase
{
    public UnityAction<T> actions;
    public EventInfo(UnityAction<T> action) { actions += action; }
}

public class EventInfo : EventInfoBase
{
    public UnityAction actions;
    public EventInfo(UnityAction action) { actions += action; }
}

/// <summary>
/// 事件中心 - 全局观察者模式，支持泛型参数和无参事件
/// </summary>
public class EventCenter : BaseManager<EventCenter>
{
    private Dictionary<string, EventInfoBase> eventDic = new Dictionary<string, EventInfoBase>();

    private EventCenter() { }

    public void EventTrigger<T>(string eventName, T info)
    {
        if (eventDic.ContainsKey(eventName))
            (eventDic[eventName] as EventInfo<T>)?.actions?.Invoke(info);
    }

    public void EventTrigger(string eventName)
    {
        if (eventDic.ContainsKey(eventName))
            (eventDic[eventName] as EventInfo)?.actions?.Invoke();
    }

    public void AddEventListener<T>(string eventName, UnityAction<T> func)
    {
        if (eventDic.ContainsKey(eventName))
            (eventDic[eventName] as EventInfo<T>).actions += func;
        else
            eventDic.Add(eventName, new EventInfo<T>(func));
    }

    public void AddEventListener(string eventName, UnityAction func)
    {
        if (eventDic.ContainsKey(eventName))
            (eventDic[eventName] as EventInfo).actions += func;
        else
            eventDic.Add(eventName, new EventInfo(func));
    }

    public void RemoveEventListener<T>(string eventName, UnityAction<T> func)
    {
        if (eventDic.ContainsKey(eventName))
            (eventDic[eventName] as EventInfo<T>).actions -= func;
    }

    public void RemoveEventListener(string eventName, UnityAction func)
    {
        if (eventDic.ContainsKey(eventName))
            (eventDic[eventName] as EventInfo).actions -= func;
    }

    public void Clear() => eventDic.Clear();

    public void Clear(string eventName)
    {
        if (eventDic.ContainsKey(eventName))
            eventDic.Remove(eventName);
    }
}
