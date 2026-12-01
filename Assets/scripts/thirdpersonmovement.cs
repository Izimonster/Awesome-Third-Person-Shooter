using UnityEngine;

public class thirdpersonmovement : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    private InputSystem_Actions playerInput;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerInput = new InputSystem_Actions();
        playerInput.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(playerInput.Player.Move.ReadValue<Vector2>());
    }
}
