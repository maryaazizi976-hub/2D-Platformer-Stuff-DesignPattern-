#region Using
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#endregion
public class JoyStick : MonoBehaviour
{
    #region Variables
    public FixedJoystick fixedJoystick;
    #endregion

    #region SendJoyValue
    public float SendJoyValue()
    {
        if (fixedJoystick.Horizontal != 0)
        {
            return fixedJoystick.Horizontal;
        }
        else
        {
            return 0;
        }
    }
    #endregion
}