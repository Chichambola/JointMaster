using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatapultButtonsHandler : MonoBehaviour
{
    [SerializeField] private ButtonShoot _buttonShoot;
    [SerializeField] private ButtonRelease _buttonRelease;

    public event Action<float, bool> ShootButtonClicked;
    public event Action<float, bool> ReleaseButtonClicked;
    
    private void OnEnable()
    {
        _buttonShoot.ShootButtonClicked += ApplyShootValue;
        _buttonRelease.ReleaseButtonClicked += ApplyReleaseValue;
    }

    private void OnDisable()
    {
        _buttonShoot.ShootButtonClicked -= ApplyShootValue;
        _buttonRelease.ReleaseButtonClicked -= ApplyReleaseValue;
    }

    public void ToggleButtons(bool value)
    {
        _buttonShoot.ToggleInteractable(value);
        _buttonRelease.ToggleInteractable(value);
    }
    
    private void ApplyShootValue(float value)
    {
        ShootButtonClicked?.Invoke(value, false);
    }

    private void ApplyReleaseValue(float value)
    {
        ReleaseButtonClicked?.Invoke(value, true);
    }
}
