using UnityEngine;

public class Player : MonoBehaviour
{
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
}
