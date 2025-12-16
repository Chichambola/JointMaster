using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonRelease : ButtonBase
{
    public event Action<float> ReleaseButtonClicked;
    
    protected override void ApplyValue(float value)
    {
        ReleaseButtonClicked?.Invoke(value);
    }
}
