using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Circle_Movement : MonoBehaviour
{
    public JoyStick joystick;
    float joyHorizontal;
    public Rigidbody2D rb;
    public float speed;
   
   
   

    void SetRunAnim()
    {
        //animator.SetBool("isRun", true);
    }
    void SetIdleAnim()
    {
        //animator.SetBool("isRun", false);
    }
    private void Update()
    {
       // ResiveJoyDirection();
    }
    void FixedUpdate()
    {
        //Move();
    }
}
