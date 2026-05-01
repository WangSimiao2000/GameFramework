using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public enum E_UILayer { Bottom, Middle, Top, System }

public class UIMgr : BaseManager<UIMgr>
{
    private abstract class BasePanelInfo { }
    private class PanelInfo<T> : BasePanelInfo where T : BasePanel
    {
        public T panel;
        public UnityAction<T> callBack;
        public bool isHide;
        public PanelInfo(UnityAction<T> cb) { callBack += cb; }
    }

    private Canvas uiCanvas;
    private Transform bottomLayer, middleLayer, topLayer, systemLayer;
    private Dictionary<string, BasePanelInfo> panelDic = new Dictionary<string, BasePanelInfo>();

    private UIMgr()
    {
        var camera = GameObject.Instantiate(ResMgr.Instance.Load<GameObject>("UI/UICamera")).GetComponent<Camera>();
        GameObject.DontDestroyOnLoad(camera.gameObject);

        uiCanvas = GameObject.Instantiate(ResMgr.Instance.Load<GameObject>("UI/Canvas")).GetComponent<Canvas>();
        uiCanvas.worldCamera = camera;
        GameObject.DontDestroyOnLoad(uiCanvas.gameObject);

        bottomLayer = uiCanvas.transform.Find("Bottom");
        middleLayer = uiCanvas.transform.Find("Middle");
        topLayer = uiCanvas.transform.Find("Top");
        systemLayer = uiCanvas.transform.Find("System");

        var es = GameObject.Instantiate(ResMgr.Instance.Load<GameObject>("UI/EventSystem"));
        GameObject.DontDestroyOnLoad(es);
    }

    public Transform GetLayerFather(E_UILayer layer)
    {
        return layer switch
        {
            E_UILayer.Bottom => bottomLayer,
            E_UILayer.Middle => middleLayer,
            E_UILayer.Top => topLayer,
            E_UILayer.System => systemLayer,
            _ => middleLayer,
        };
    }

    public void ShowPanel<T>(E_UILayer layer = E_UILayer.Middle, UnityAction<T> callBack = null) where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.ContainsKey(panelName))
        {
            var panelInfo = panelDic[panelName] as PanelInfo<T>;
            if (panelInfo.panel == null)
            {
                panelInfo.isHide = false;
                if (callBack != null) panelInfo.callBack += callBack;
            }
            else
            {
                if (!panelInfo.panel.gameObject.activeSelf)
                    panelInfo.panel.gameObject.SetActive(true);
                panelInfo.panel.ShowMe();
                callBack?.Invoke(panelInfo.panel);
            }
            return;
        }

        panelDic.Add(panelName, new PanelInfo<T>(callBack));

        ResMgr.Instance.LoadAsync<GameObject>("UI/" + panelName, (res) =>
        {
            var panelInfo = panelDic[panelName] as PanelInfo<T>;
            if (panelInfo.isHide) { panelDic.Remove(panelName); return; }

            Transform father = GetLayerFather(layer) ?? middleLayer;
            GameObject panelObj = GameObject.Instantiate(res, father, false);
            T panel = panelObj.GetComponent<T>();
            panel.ShowMe();
            panelInfo.callBack?.Invoke(panel);
            panelInfo.callBack = null;
            panelInfo.panel = panel;
        });
    }

    public void HidePanel<T>(bool isDestroy = false) where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (!panelDic.ContainsKey(panelName)) return;

        var panelInfo = panelDic[panelName] as PanelInfo<T>;
        if (panelInfo.panel == null)
        {
            panelInfo.isHide = true;
            panelInfo.callBack = null;
        }
        else
        {
            panelInfo.panel.HideMe();
            if (isDestroy)
            {
                GameObject.Destroy(panelInfo.panel.gameObject);
                panelDic.Remove(panelName);
            }
            else
                panelInfo.panel.gameObject.SetActive(false);
        }
    }

    public void GetPanel<T>(UnityAction<T> callBack) where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (!panelDic.ContainsKey(panelName)) return;
        var panelInfo = panelDic[panelName] as PanelInfo<T>;
        if (panelInfo.panel == null)
            panelInfo.callBack += callBack;
        else if (!panelInfo.isHide)
            callBack?.Invoke(panelInfo.panel);
    }

    public static void AddCustomEventListener(UIBehaviour control, EventTriggerType type, UnityAction<BaseEventData> callBack)
    {
        var trigger = control.GetComponent<EventTrigger>() ?? control.gameObject.AddComponent<EventTrigger>();
        var entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(callBack);
        trigger.triggers.Add(entry);
    }
}
