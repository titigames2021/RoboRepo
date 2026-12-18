using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    private Vector2 _moveDirection;
    [SerializeField] InputActionReference moveAction;
    [SerializeField] InputActionReference shootAction;
    [SerializeField] float playerMovSpeed;
    [SerializeField] ShootingSystem _shootingSystem;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        PlayerInputMovement();
        Shoot();
    }

    void PlayerInputMovement()
    {
        #region Movimiento

        _moveDirection = moveAction.action.ReadValue<Vector2>();// Leemos el input


        transform.Translate(_moveDirection * playerMovSpeed * Time.deltaTime);

       

        #endregion
    }

    void Shoot()
    {
        if (shootAction.action.WasCompletedThisFrame())
        {
            _shootingSystem.ShootOneBasicBullet();
            Debug.Log("Shot");
        }
      
    }

}
