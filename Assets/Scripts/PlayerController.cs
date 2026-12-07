/**************************************************************
* This script is attached to the player
* Its purpose is to move the player towards the location of 
* the mouse click and to destroy the player if it collides
* with anything in the scene.
*
* [Leo Jiang]
* [2026.12.3] v1
**************************************************************/

using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    [SerializeField] private float thrustForce = 2.5f;
    [SerializeField] private GameObject explosionEffect;
    Rigidbody2D playerRB;
    
     void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        MovePlayerToMouse();
    }

    private void  MovePlayerToMouse()
    {
        if (Mouse.current.leftButton.isPressed)
        {
        // Calculate mouse direction
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        Vector2 direction = (mousePos - transform.position).normalized;

        //Move player in direction of mouse
        transform.up = direction;
        playerRB.AddForce(direction * thrustForce);
        }
    }        

    void OnCollisionEnter2D(Collision2D collision)
    {
        Instantiate(explosionEffect, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
