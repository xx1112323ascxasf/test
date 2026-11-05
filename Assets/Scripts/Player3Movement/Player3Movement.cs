using UnityEngine;

public class Player3Movement : MonoBehaviour
{
    private CharacterController controller;
    public float moveSpeed = 5f;
    public bool IsMoving { get; private set; }

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector2 moveInput = new Vector2(h, v);
        IsMoving = moveInput != Vector2.zero;

        if (IsMoving)
        {
            SendMessage("MoveCharacter", moveInput, SendMessageOptions.DontRequireReceiver);
        }

        if (Input.GetButtonDown("Jump"))
        {
            SendMessage("OnJump", SendMessageOptions.DontRequireReceiver);
        }
    }

    public void MoveCharacter(Vector2 input)
    {
        Vector3 move = transform.right * input.x + transform.forward * input.y;
        move.y = 0f;
        controller.Move(move.normalized * moveSpeed * Time.deltaTime);
    }

    public void OnJump()
    {
        Debug.Log("Jump");
    }
}