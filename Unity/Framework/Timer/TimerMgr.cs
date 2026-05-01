using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TimerMgr : BaseManager<TimerMgr>
{
    private int nextId = 0;
    private Dictionary<int, TimerItem> timerDic = new Dictionary<int, TimerItem>();
    private Dictionary<int, TimerItem> realTimerDic = new Dictionary<int, TimerItem>();
    private List<int> removeList = new List<int>();
    private const float INTERVAL = 0.1f;

    private TimerMgr()
    {
        MonoMgr.Instance.StartCoroutine(Tick(false, timerDic));
        MonoMgr.Instance.StartCoroutine(Tick(true, realTimerDic));
    }

    private IEnumerator Tick(bool isRealTime, Dictionary<int, TimerItem> dic)
    {
        var wait = isRealTime
            ? (object)new WaitForSecondsRealtime(INTERVAL)
            : new WaitForSeconds(INTERVAL);

        while (true)
        {
            yield return wait;
            int intervalMs = (int)(INTERVAL * 1000);

            foreach (var kvp in dic)
            {
                var item = kvp.Value;
                if (!item.isRunning) continue;

                if (item.intervalCallback != null)
                {
                    item.currentInterval -= intervalMs;
                    if (item.currentInterval <= 0)
                    {
                        item.intervalCallback.Invoke();
                        item.currentInterval = item.maxInterval;
                    }
                }

                item.remainingTime -= intervalMs;
                if (item.remainingTime <= 0)
                {
                    item.completeCallback.Invoke();
                    removeList.Add(kvp.Key);
                }
            }

            foreach (int id in removeList)
                dic.Remove(id);
            removeList.Clear();
        }
    }

    /// <summary>
    /// 创建计时器
    /// </summary>
    /// <param name="isRealTime">true则不受Time.timeScale影响</param>
    /// <param name="durationMs">总时长(毫秒)</param>
    /// <param name="onComplete">计时结束回调</param>
    /// <param name="intervalMs">间隔回调时间(毫秒), 0表示不需要</param>
    /// <param name="onInterval">间隔回调</param>
    /// <returns>计时器唯一ID</returns>
    public int CreateTimer(bool isRealTime, int durationMs, UnityAction onComplete,
                           int intervalMs = 0, UnityAction onInterval = null)
    {
        int id = ++nextId;
        var item = new TimerItem
        {
            remainingTime = durationMs,
            maxDuration = durationMs,
            completeCallback = onComplete,
            currentInterval = intervalMs,
            maxInterval = intervalMs,
            intervalCallback = onInterval,
            isRunning = true
        };

        if (isRealTime)
            realTimerDic.Add(id, item);
        else
            timerDic.Add(id, item);
        return id;
    }

    public void RemoveTimer(int id)
    {
        timerDic.Remove(id);
        realTimerDic.Remove(id);
    }

    public void PauseTimer(int id)
    {
        if (timerDic.TryGetValue(id, out var t)) t.isRunning = false;
        else if (realTimerDic.TryGetValue(id, out var rt)) rt.isRunning = false;
    }

    public void ResumeTimer(int id)
    {
        if (timerDic.TryGetValue(id, out var t)) t.isRunning = true;
        else if (realTimerDic.TryGetValue(id, out var rt)) rt.isRunning = true;
    }

    public void ResetTimer(int id)
    {
        if (timerDic.TryGetValue(id, out var t)) t.Reset();
        else if (realTimerDic.TryGetValue(id, out var rt)) rt.Reset();
    }
}

public class TimerItem
{
    public int remainingTime;
    public int maxDuration;
    public int currentInterval;
    public int maxInterval;
    public UnityAction completeCallback;
    public UnityAction intervalCallback;
    public bool isRunning;

    public void Reset()
    {
        remainingTime = maxDuration;
        currentInterval = maxInterval;
        isRunning = true;
    }
}
