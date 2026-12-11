using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Keyboard lmao = Keyboard.current;
    public UI ui;
    private bool isCollidingWithBox = false;
    private SpriteRenderer playerSpriteRenderer;
    public void Awake()
    {
        playerSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Move(Vector2 direction)
    {
        FaceCorrectDirection(direction);
        Vector2 moveAmount = direction * GameParameters.PlayerMoveSpeed * Time.deltaTime;
        playerSpriteRenderer.transform.Translate(moveAmount);
    }

    private void FaceCorrectDirection(Vector2 direction)
    {
        if (direction.x > 0)
        {
            playerSpriteRenderer.flipX = false;
        }
        else if (direction.x < 0)
        {
            playerSpriteRenderer.flipX = true;
        }
        
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "TheBox")
        {
            Debug.Log("Bazinga 2");
            isCollidingWithBox = true;

        }
    }

    public void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "TheBox")
        {
            Debug.Log("Bazinga 4");
            isCollidingWithBox = false;
        }
    }

    public void interactWithObject()
    {
        if (isCollidingWithBox)
        {
            ui.ShowNumberPanel();
        }
    }
    
}