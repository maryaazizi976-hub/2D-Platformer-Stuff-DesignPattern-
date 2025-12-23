#region Usings
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#endregion

public class JumpButten : MonoBehaviour
{
    #region Variables
    public Character character;
    PlayerJump jump;
    #endregion

    #region Start
    private void Start()
    {
        jump = new PlayerJump();
    }
    #endregion
    #region OnClickedJump
    public void OnClickedJump()
    {  
        jump.Move(character);
    }
    #endregion
}
