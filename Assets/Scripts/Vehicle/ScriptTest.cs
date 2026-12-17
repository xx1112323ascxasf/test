using UnityEngine;

public class ScriptTest : MonoBehaviour
{
    private Rigidbody body;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        if (body == null)
        {
            Debug.LogError($"{nameof(ScriptTest)} requires a Rigidbody to keep the object upright.", this);
            enabled = false;
        }
    }

    private void FixedUpdate()
    {
        Vector3 forward = Vector3.ProjectOnPlane(body.rotation * Vector3.forward, Vector3.up);
        if (forward.sqrMagnitude < 0.0001f)
        {
            Vector3 right = Vector3.ProjectOnPlane(body.rotation * Vector3.right, Vector3.up);
            forward = Vector3.Cross(right, Vector3.up);
        }

        body.MoveRotation(Quaternion.LookRotation(forward, Vector3.up));
    }
}
