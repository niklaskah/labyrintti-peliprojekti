using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController characterController;
    public PlayerInput playerInput;
    public float movementSpeed;
    private Vector3 moveInput;
    private void Start()
    {
        movementSpeed = 5f;
    }

    void Update()
    {
        characterController.Move(new Vector3(moveInput.x, 0, moveInput.y)* movementSpeed * Time.deltaTime);
    }

    public void OnMove(InputValue inputValue)
    {
        moveInput = inputValue.Get<Vector2>();
        Turn();
    }

    public void Turn()
    {
        Vector3 turnDirection = new Vector3(moveInput.x, 0, moveInput.y);
        transform.rotation = Quaternion.LookRotation(turnDirection);
    }
}
