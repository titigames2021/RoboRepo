using System.Runtime.CompilerServices;
using UnityEngine;
using static EnemyMovement;
using static UnityEngine.UI.ScrollRect;

public class EnemyMovement : MonoBehaviour
{
    private float m_speed;
    private float timer;
    public bool up;
    public bool down;
    [SerializeField] private MovementType movementType;
    private enum MovementType 
    {
        Straight,
        Sine,
        ZigZag,
        Circular
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        switch (movementType)
        {
            case MovementType.Straight:
                GoStraight();
                break;

            case MovementType.ZigZag:
                GoZigZag();
                break;
        }
    }

    public void GoStraight()
    {
        gameObject.transform.Translate(Vector2.left * m_speed * Time.deltaTime);

    }
    public void GoZigZag()
    {
        GoStraight();
       
        if (timer >= 0.5f)
        {
            if (up)
            {
                up =false;
                down = true;
            }else if (down)
            {
                up = true;
                down = false;
            }
            timer = 0.0f;
        }
        if (up)
        {
            GoUp();
        }
        if (down)
        {
            GoDown();
        }

    }

    public void GoUp()
    {
        gameObject.transform.Translate(Vector2.up * m_speed * Time.deltaTime);
    }
    public void GoDown()
    {
        gameObject.transform.Translate(Vector2.down * m_speed * Time.deltaTime);
    }
    public void SetSpeed(float speed)
    {
        m_speed = speed;
    }
}
