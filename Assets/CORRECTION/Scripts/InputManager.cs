using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public Vector2 MoveAmount;
    public Vector2 LookAmount;

    public void OnMove(InputValue value)
    {
        MoveAmount = value.Get<Vector2>();
    }
    public void OnLook(InputValue value)
    {
        LookAmount = value.Get<Vector2>();
    }
}
