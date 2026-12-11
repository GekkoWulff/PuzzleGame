using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardInput : MonoBehaviour
{
    Keyboard keyboard = Keyboard.current;
    public Player Player;
    void Update()
    {

        if (keyboard.wKey.isPressed)
        {
            Debug.Log("Bazinga Up");
            Player.Move(Vector2.up);
        }
        else if (keyboard.sKey.isPressed)
        {
            Player.Move(Vector2.down);
        }
        else if (keyboard.aKey.isPressed)
        {
            Player.Move(Vector2.left);
        }
        else if (keyboard.dKey.isPressed)
        {
            Player.Move(Vector2.right);
        }

        if (keyboard.spaceKey.isPressed)
        {
            Player.interactWithObject();
        }
    }
    
    
}
