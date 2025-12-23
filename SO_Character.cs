#region Using
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#endregion

#region Asset Menu
[CreateAssetMenu(fileName = "NewCharacter", menuName = "Character")]
#endregion
public class SO_Character : ScriptableObject
{
    #region SO
    public string characterName;
    public int health;
    public float speed;
    #endregion
}
