using UnityEngine;
using UnityEngine.InputSystem;

public class MoveController : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private CharacterController characterController;
    
    [SerializeField] private float velocity = 5F;
    
    private void OnEnable()
    {
        moveAction.action.Enable();
    }
    
    private void OnDisable()
    {
        moveAction.action.Disable();
    }
    
    private void Update()
    {
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        Vector3 direction = new Vector3(input.x, 0f, input.y);
        characterController.Move(direction * Time.deltaTime);
    }
    
    
}
