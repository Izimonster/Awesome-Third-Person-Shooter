using UnityEngine;

public class thirdpersonmovement : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    private InputSystem_Actions playerInput; 
    public float speed = 50f;
    public float rotSpeed = 30f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = new InputSystem_Actions();
        playerInput.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        var input = playerInput.Player.Move.ReadValue<Vector2>();
        Vector3 playerMovement = transform.forward * input.y;
        Vector3 angleMod = new Vector3(0, transform.rotation.y + (input.x * rotSpeed), 0);
        Debug.Log(playerMovement);

        rb.AddForce(playerMovement * speed);
        rb.MoveRotation(Quaternion.Euler(angleMod));
    }
}
