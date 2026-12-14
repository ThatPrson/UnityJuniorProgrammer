using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
    
{
    //Movement tuning (editable in Inspector)
    public float speed = 5.0f;
    public float turnSpeed = 100f;
    //Input system action exposed in inspector for binding, such as the wasd or arrows
    public InputAction MoveAction;
    //current input value (x=left or right, y=forward or backward), kept private for internal use
    private Vector2 moveInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //enable the MoveAction so it starts reading input
        MoveAction.Enable();
    }
   

    void Update()
    {
        //read the 2d vector from the MoveAction (x:Horizontal, y:Vertical)
        moveInput = MoveAction.ReadValue<Vector2>();

        // Move the vehicle forward/back along local Z using the y component
        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y) ;
        //rotate around local Y using the x component
        transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * moveInput.x);
    }
}
