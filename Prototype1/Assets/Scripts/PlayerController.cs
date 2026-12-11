using UnityEngine;

public class PlayerController : MonoBehaviour
    
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public float speed = 15f;
    // Update is called once per frame
    public float turnSpeed;
    void Update()
    {
        

        // Move the vehicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
        transform.Translate(Vector3.right * Time.deltaTime * turnSpeed);
    }
}
