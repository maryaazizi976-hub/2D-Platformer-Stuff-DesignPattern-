#region Usings
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#endregion

public class PlayerJump : IMoveStrategy
{
    #region Move
    public void Move(Character character)
    {
        if (character.isGrounded)
        {
            character.isGrounded = false;
            character.rb.AddForce(Vector3.up * character.jumpForce, ForceMode2D.Impulse);
        }
    }
    #endregion
}
