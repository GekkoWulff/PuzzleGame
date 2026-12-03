using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardInput : MonoBehaviour
{
    public Player Player;
    void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard.wKey.isPressed)
        {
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
    }
}
