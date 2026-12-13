using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Keyboard lmao = Keyboard.current;
    public UI ui;
    private bool isCollidingWithBox = false;
    private bool isCollidingWithDoor = false;
    private SpriteRenderer playerSpriteRenderer;
    
    public void Awake()
    {
        playerSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Move(Vector2 direction)
    {
        if (ui.getIsNumberPanelShowing())
            return;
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
        if (collision.gameObject.tag == "Door")
        {
            isCollidingWithDoor = true;
        }
    }

    public void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "TheBox")
        {
            Debug.Log("Bazinga 4");
            isCollidingWithBox = false;
        }
        if (collision.gameObject.tag == "Door")
        {
            isCollidingWithDoor = false;
        }
    }

    public void interactWithObject()
    {
        if (ui.getIsNumberPanelShowing())
            return;
        if (isCollidingWithBox)
        {
            ui.ShowNumberPanel();
        }
        if (isCollidingWithDoor)
        {
            if (ui.hasKey)
            {
                Debug.Log("Win condition");
                ui.endGame();
            }
        }
    }
    
}