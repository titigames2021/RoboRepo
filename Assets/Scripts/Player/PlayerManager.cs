using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    private Vector2 _moveDirection;
    [SerializeField] InputActionReference moveAction;
    [SerializeField] InputActionReference shootAction;
    [SerializeField] InputActionReference shootActionII;
    [SerializeField] float playerMovSpeed;
    [SerializeField] ShootingSystem _shootingSystem;
    private float shootingDelay;
    public float chargedShootTime;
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
        if (shootAction.action.IsPressed())
        {
            
            shootingDelay = shootingDelay += Time.deltaTime;
           
            if (shootingDelay >= 0.1f)
            {
                shootingDelay = 0.0f;
                _shootingSystem.ShootOneBasicBullet();

            }
          
        }

        if (shootActionII.action.IsPressed())
        {
            chargedShootTime += Time.deltaTime;

        }
        //CONTROL 

        if (shootActionII.action.WasPressedThisFrame())
        {
           
            
            _shootingSystem.ShootOneBasicBullet();
        }

        if (shootActionII.action.WasReleasedThisFrame())
        {
           
            if (chargedShootTime >= 1f)
            {
                _shootingSystem.ShootChargedBullet(); 
            }
            chargedShootTime = 0.0f;
        }
      







    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


}
