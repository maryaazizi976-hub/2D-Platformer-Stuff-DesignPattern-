#region Usings
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#endregion
public class PlayerMovement : IMoveStrategy
{
    #region Move
    public void Move(Character character)
    {
        float moveDirection = character.joyHorizontal;
        character.rb.velocity =
            new Vector2(moveDirection * character.speed * Time.fixedDeltaTime, character.rb.velocity.y);
    }
    #endregion
}
