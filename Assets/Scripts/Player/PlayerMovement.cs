using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 _moveDirection;
    [SerializeField] InputActionReference moveAction;
    [SerializeField] float playerMovSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        #region Movimiento

        _moveDirection = moveAction.action.ReadValue<Vector2>();// Leemos el input

       
        transform.Translate(_moveDirection * playerMovSpeed * Time.deltaTime);

        Debug.Log(_moveDirection);

        #endregion

    }
}
