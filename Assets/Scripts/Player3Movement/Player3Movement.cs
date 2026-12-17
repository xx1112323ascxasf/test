using UnityEngine;

public class Player3Movement : MonoBehaviour
{
    private CharacterController controller;
    private Player3CameraRotation cameraRotation;
    public float moveSpeed = 5f;
    public bool IsMoving { get; private set; }
    public Vector3 MovementDirection { get; private set; }

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        cameraRotation = GetComponent<Player3CameraRotation>();
    }

    private void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector2 moveInput = new Vector2(h, v);
        IsMoving = moveInput.sqrMagnitude > 0f;

        if (IsMoving)
        {
            SendMessage("MoveCharacter", moveInput, SendMessageOptions.DontRequireReceiver);
        }
        else
        {
            MovementDirection = Vector3.zero;
        }

        if (Input.GetButtonDown("Jump"))
        {
            SendMessage("OnJump", SendMessageOptions.DontRequireReceiver);
        }
    }

    public void MoveCharacter(Vector2 input)
    {
        Vector3 move = cameraRotation != null
            ? cameraRotation.GetMovementDirection(input)
            : transform.right * input.x + transform.forward * input.y;
        move.y = 0f;
        MovementDirection = move.normalized;
        controller.Move(MovementDirection * moveSpeed * Time.deltaTime);
    }

    public void OnJump()
    {
        Debug.Log("Jump");
    }
}