using UnityEngine;

[DefaultExecutionOrder(10000)]
public class Player3CameraRotation : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0f)] private float rotationSpeed = 720f;

    #region Lock-On

    [SerializeField, Tooltip("Layers containing objects that can be locked onto.")]
    private LayerMask targetLayers = ~0;
    [SerializeField, Min(0f)] private float lockOnRange = 20f;
    [SerializeField] private KeyCode lockOnKey = KeyCode.Tab;

    public Transform LockTarget { get; private set; }
    [field: SerializeField, Tooltip("True while a lock target is active.")]
    public bool TargetLockState { get; private set; }
    public bool IsLockedOn => TargetLockState && LockTarget != null;

    #endregion

    private Player3Movement playerMovement;

    private void Awake()
    {
        playerMovement = GetComponent<Player3Movement>();
        SetLockTarget(null);
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    #region Lock-On Update

    private void Update()
    {
        if (LockTarget != null && Vector3.Distance(transform.position, LockTarget.position) > lockOnRange)
        {
            SetLockTarget(null);
        }

        if (Input.GetKeyDown(lockOnKey))
        {
            SetLockTarget(IsLockedOn ? null : FindLockTarget());
        }
    }

    #endregion

    public void SetLockTarget(Transform target)
    {
        LockTarget = target;
        TargetLockState = LockTarget != null;
    }

    private void LateUpdate()
    {
        #region Lock-On

        if (LockTarget != null)
        {
            RotateTowards(LockTarget.position - transform.position);
            return;
        }

        #endregion

        if (playerMovement == null || !playerMovement.IsMoving)
            return;

        RotateTowards(playerMovement.MovementDirection);
    }

    public Vector3 GetMovementDirection(Vector2 input)
    {
        if (IsLockedOn)
            return transform.right * input.x + transform.forward * input.y;

        if (cameraTransform == null)
            return transform.right * input.x + transform.forward * input.y;

        Vector3 cameraForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up);
        if (cameraForward.sqrMagnitude < 1e-6f)
            return transform.right * input.x + transform.forward * input.y;

        cameraForward.Normalize();
        Vector3 cameraRight = Vector3.Cross(Vector3.up, cameraForward);
        return cameraRight * input.x + cameraForward * input.y;
    }

    private void RotateTowards(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 1e-6f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);
    }

    #region Lock-On Target Selection

    private Transform FindLockTarget()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, lockOnRange, targetLayers);
        Transform bestTarget = null;
        float closestDistance = float.MaxValue;

        foreach (Collider candidate in colliders)
        {
            Transform candidateTransform = candidate.transform.root;
            if (candidateTransform == transform.root)
                continue;

            float distance = Vector3.Distance(transform.position, candidateTransform.position);
            if (distance >= closestDistance)
                continue;

            closestDistance = distance;
            bestTarget = candidateTransform;
        }

        return bestTarget;
    }

    #endregion
}
