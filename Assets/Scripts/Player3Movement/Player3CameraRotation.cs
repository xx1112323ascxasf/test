using Unity.Cinemachine;
using UnityEngine;

[DefaultExecutionOrder(10000)]
public class Player3CameraRotation : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0f)] private float rotationSpeed = 720f;
    private Player3Movement playerMovement;

    private void Awake()
    {
        playerMovement = GetComponent<Player3Movement>();
    }

    private void LateUpdate()
    {
        if (playerMovement == null || !playerMovement.IsMoving)
            return;

        if (cameraTransform == null)
        {
            CinemachineBrain brain = FindFirstObjectByType<CinemachineBrain>();
            if (brain != null && brain.OutputCamera != null)
                cameraTransform = brain.OutputCamera.transform;
            else if (Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        if (cameraTransform == null)
            return;

        Vector3 cameraForward = cameraTransform.forward;
        cameraForward.y = 0f;

        if (cameraForward.sqrMagnitude < 1e-6f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(cameraForward.normalized, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);
    }
}
