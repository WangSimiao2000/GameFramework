using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class InputMgr : BaseManager<InputMgr>
{
    private Dictionary<string, InputInfo> inputDic = new Dictionary<string, InputInfo>();
    private bool isEnabled;

    private InputMgr()
    {
        MonoMgr.Instance.AddUpdateListener(InputUpdate);
    }

    public void SetEnabled(bool enabled) => isEnabled = enabled;

    public void BindKey(string eventName, KeyCode key, InputInfo.E_InputType type)
    {
        if (!inputDic.ContainsKey(eventName))
            inputDic.Add(eventName, new InputInfo(type, key));
        else
        {
            inputDic[eventName].keyOrMouse = InputInfo.E_KeyOrMouse.Key;
            inputDic[eventName].key = key;
            inputDic[eventName].inputType = type;
        }
    }

    public void BindMouse(string eventName, int mouseId, InputInfo.E_InputType type)
    {
        if (!inputDic.ContainsKey(eventName))
            inputDic.Add(eventName, new InputInfo(type, mouseId));
        else
        {
            inputDic[eventName].keyOrMouse = InputInfo.E_KeyOrMouse.Mouse;
            inputDic[eventName].mouseID = mouseId;
            inputDic[eventName].inputType = type;
        }
    }

    public void Unbind(string eventName) => inputDic.Remove(eventName);

    private void InputUpdate()
    {
        if (!isEnabled) return;

        foreach (var kvp in inputDic)
        {
            var info = kvp.Value;
            bool triggered = false;

            if (info.keyOrMouse == InputInfo.E_KeyOrMouse.Key)
            {
                triggered = info.inputType switch
                {
                    InputInfo.E_InputType.Down => Input.GetKeyDown(info.key),
                    InputInfo.E_InputType.Up => Input.GetKeyUp(info.key),
                    InputInfo.E_InputType.Always => Input.GetKey(info.key),
                    _ => false
                };
            }
            else
            {
                triggered = info.inputType switch
                {
                    InputInfo.E_InputType.Down => Input.GetMouseButtonDown(info.mouseID),
                    InputInfo.E_InputType.Up => Input.GetMouseButtonUp(info.mouseID),
                    InputInfo.E_InputType.Always => Input.GetMouseButton(info.mouseID),
                    _ => false
                };
            }

            if (triggered)
                EventCenter.Instance.EventTrigger(kvp.Key);
        }

        EventCenter.Instance.EventTrigger("Input_Horizontal", Input.GetAxis("Horizontal"));
        EventCenter.Instance.EventTrigger("Input_Vertical", Input.GetAxis("Vertical"));
    }
}

public class InputInfo
{
    public enum E_KeyOrMouse { Key, Mouse }
    public enum E_InputType { Down, Up, Always }

    public E_KeyOrMouse keyOrMouse;
    public E_InputType inputType;
    public KeyCode key;
    public int mouseID;

    public InputInfo(E_InputType inputType, KeyCode key)
    {
        this.keyOrMouse = E_KeyOrMouse.Key;
        this.inputType = inputType;
        this.key = key;
    }

    public InputInfo(E_InputType inputType, int mouseID)
    {
        this.keyOrMouse = E_KeyOrMouse.Mouse;
        this.inputType = inputType;
        this.mouseID = mouseID;
    }
}
