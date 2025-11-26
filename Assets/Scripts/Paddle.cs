using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle : MonoBehaviour
{ 

    public Rigidbody2D rigidBody;

    public InputAction up;
    public InputAction down;

    public float vel = 5f;
    public float slowDownMultiplier = 0.5f;

    private int maxUp = 3;
    private int maxDown = -3; 

    public void OnEnable()
    {
        up.Enable();
        down.Enable();
    }
    public void Onsable()
    {
        up.Disable();
        down.Disable();
    }

    void FixedUpdate()
    {
        if (up.IsPressed())
        {

            rigidBody.linearVelocityY = vel;

        }else if (down.IsPressed())
        {
            
            rigidBody.linearVelocityY = -vel;

        }
        else
        {
            if(rigidBody.linearVelocityY != 0)
            {
                rigidBody.linearVelocityY *= slowDownMultiplier;
            }
        }

        if(gameObject.transform.position.y < maxDown )
        {
            
            gameObject.transform.position = new Vector2 (gameObject.transform.position.x, maxDown);

        }else if(gameObject.transform.position.y > maxUp)
        {
            gameObject.transform.position = new Vector2 (gameObject.transform.position.x, maxUp);
        }
    }
}
