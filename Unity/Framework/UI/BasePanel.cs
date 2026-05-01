using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public abstract class BasePanel : MonoBehaviour
{
    protected Dictionary<string, UIBehaviour> controlDic = new Dictionary<string, UIBehaviour>();

    private static readonly HashSet<string> DefaultNames = new HashSet<string>
    {
        "Image", "Text (TMP)", "RawImage", "Background", "Checkmark",
        "Label", "Text (Legacy)", "Arrow", "Placeholder", "Fill",
        "Handle", "Viewport", "Scrollbar Horizontal", "Scrollbar Vertical"
    };

    protected virtual void Awake()
    {
        FindChildrenControl<Button>();
        FindChildrenControl<Toggle>();
        FindChildrenControl<Slider>();
        FindChildrenControl<InputField>();
        FindChildrenControl<ScrollRect>();
        FindChildrenControl<Dropdown>();
        FindChildrenControl<Text>();
        FindChildrenControl<Image>();
    }

    public abstract void ShowMe();
    public abstract void HideMe();

    public T GetControl<T>(string name) where T : UIBehaviour
    {
        if (controlDic.TryGetValue(name, out var ctrl))
            return ctrl as T;
        Debug.LogError($"[BasePanel] Control not found: {name}");
        return null;
    }

    protected virtual void OnClickBtn(string btnName) { }
    protected virtual void OnSliderValueChange(string sliderName, float value) { }
    protected virtual void OnToggleValueChange(string toggleName, bool value) { }

    private void FindChildrenControl<T>() where T : UIBehaviour
    {
        T[] controls = GetComponentsInChildren<T>(true);
        for (int i = 0; i < controls.Length; i++)
        {
            string controlName = controls[i].gameObject.name;
            if (controlDic.ContainsKey(controlName) || DefaultNames.Contains(controlName))
                continue;

            controlDic.Add(controlName, controls[i]);

            if (controls[i] is Button btn)
                btn.onClick.AddListener(() => OnClickBtn(controlName));
            else if (controls[i] is Slider slider)
                slider.onValueChanged.AddListener((v) => OnSliderValueChange(controlName, v));
            else if (controls[i] is Toggle toggle)
                toggle.onValueChanged.AddListener((v) => OnToggleValueChange(controlName, v));
        }
    }
}
