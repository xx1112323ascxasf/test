using UnityEngine;

public class CarFix : MonoBehaviour
{
    public GameObject wheelPrefab;
    GameObject[] wheelsPrefabs = new GameObject[4];

    Vector3[] wheels = new Vector3[4];
    public Vector2 wheelDistance= new Vector2(2,2);
    float[] oldDistance = new float[4];

    public float maxSuspensionLength = 3f;
    public float suspensionMultiplier = 120f;
    public float dampSensivity = 500f;
    public float maxDamp = 40f;

    Rigidbody rb;

    private void Awake()
    {
        for (int i = 0; i < 4; i++)
        {
            oldDistance[i] = maxSuspensionLength; //fixing weird stuff while everything spawning
            wheelsPrefabs[i] = Instantiate(wheelPrefab, wheels[i], Quaternion.identity); 
        }
    }
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        wheels[0] = transform.right * wheelDistance.x + transform.forward * wheelDistance.y; //front right
        wheels[0] = transform.right * -wheelDistance.x + transform.forward * wheelDistance.y; //front left
        wheels[0] = transform.right * wheelDistance.x + transform.forward * -wheelDistance.y; //back right
        wheels[0] = transform.right * -wheelDistance.x + transform.forward * -wheelDistance.y; //back left

        for (int i = 0; i < 4; i++)
        {
            RaycastHit hit;
            Physics.Raycast(transform.position + wheels[i], -transform.up, out hit, maxSuspensionLength);
            if (hit.collider != null)
            {
                rb.AddForceAtPosition((Mathf.Clamp(maxSuspensionLength - hit.distance, 0, 3) * suspensionMultiplier * transform.up + transform.up *
                Mathf.Clamp((oldDistance[i] - hit.distance) * dampSensivity, 0, maxDamp)) * Time.deltaTime, transform.position + wheels[i]); //force going down 
                wheelsPrefabs[i].transform.position = hit.point + transform.up *     0.5f; //sets position to hit point 
                    wheelsPrefabs[i].transform.rotation = transform.rotation; //sets rotation to car rotation maybe 

            }
            else
            {
                    wheelsPrefabs[i].transform.position = transform.position + wheels[i] - transform.up * (maxSuspensionLength - 0.5f); //sets position to hit point asdasdasdAHAHHAHAHDASJDHASLJDHSALUDHL
                    wheelsPrefabs[i].transform.rotation = transform.rotation; //sets rotation to car rotation maybe 
            }

            oldDistance[i] = hit.distance;
        

      
        }
    }

}
