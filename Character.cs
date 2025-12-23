#region Usings
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#endregion

public class Character : MonoBehaviour
{
    #region Variables
    PlayerMovement movement;
    public JoyStick joystick;

    public Rigidbody2D rb;
    internal float joyHorizontal;
    public float speed;
    internal bool isGrounded;
    public float jumpForce;
    #endregion

    #region Awake
    private void Awake()
    {
        movement = new PlayerMovement();
    }
    #endregion
    #region OnCollisionEnter2D
    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckIsGrounded(collision);
    }
    #endregion
    #region CheckIsGrounded
    void CheckIsGrounded(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            //anim or particle
        }
    }
    #endregion
    #region GetJoyHorizontalValue
    void GetJoyHorizontalValue()//must be change strategy pattern for other controllers.
    {
        joyHorizontal = joystick.SendJoyValue();
    }
    #endregion
    #region Move
    private void Move()
    {
        movement.Move(this);
    }
    #endregion

    #region FixedUpdate
    private void FixedUpdate()
    {
        GetJoyHorizontalValue();
        Move();
    }
    #endregion
}
