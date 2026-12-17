using UnityEngine;

public class p3Animation : MonoBehaviour
{
    private static readonly int VelocityZHash = Animator.StringToHash("Velocity Z");
    private static readonly int VelocityXHash = Animator.StringToHash("Velocity X");
    private const float MovementThreshold = 0.000001f;

    private Animator animator;
    private Vector3 previousPosition;

    private void Start()
    {
        animator = GetComponent<Animator>();
        previousPosition = transform.position;
    }

    private void Update()
    {
        Vector3 movement = transform.position - previousPosition;
        previousPosition = transform.position;
        movement.y = 0f;

        if (movement.sqrMagnitude > MovementThreshold)
        {
            movement = transform.InverseTransformDirection(movement).normalized;
        }
        else
        {
            movement = Vector3.zero;
        }

        animator.SetFloat(VelocityXHash, movement.x);
        animator.SetFloat(VelocityZHash, movement.z);
    }
}
