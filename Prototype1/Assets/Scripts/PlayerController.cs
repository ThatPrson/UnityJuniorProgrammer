using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
    
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    // Update is called once per frame
    public float speed = 15f;
    public float turnSpeed;
    public InputAction MoveAction;
    void Update()
    {
        

        // Move the vehicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
        transform.Translate(Vector3.right * Time.deltaTime * turnSpeed);
    }
}
