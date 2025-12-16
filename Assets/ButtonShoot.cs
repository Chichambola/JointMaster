using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonShoot : ButtonBase
{
    public event Action<float> ShootButtonClicked;
    
    protected override void ApplyValue(float value)
    {
        ShootButtonClicked?.Invoke(value);
    }
}
