using UnityEngine;

public class CameraController : MonoBehaviour
{

    public Rigidbody2D rb;
    void Start()
    {
        
    }
     
    void Update()
    {
        transform.position = new Vector3 { x = rb.position.x, y = rb.position.y, z = transform.position.z };
    }
}
