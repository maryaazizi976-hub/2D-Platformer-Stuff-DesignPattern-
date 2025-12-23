#region Using
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#endregion

public interface IMoveStrategy
{
    #region I
    public void Move(Character character);
    #endregion
}
