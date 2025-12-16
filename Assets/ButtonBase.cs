using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.UI;

public abstract class ButtonBase : MonoBehaviour
{
    [SerializeField] protected Button Button;
    [SerializeField] protected float Value;

    private void OnEnable()
    {
        Button.onClick.AddListener(OnButtonCLicked);
    }

    private void OnDisable()
    {
        Button.onClick.RemoveListener(OnButtonCLicked);
    }

    private void OnButtonCLicked()
    {
        ApplyValue(Value);
    }

    public void ToggleInteractable(bool value)
    {
        Button.interactable = value;
    }
    
    protected abstract void ApplyValue(float value);
}
