using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] float life;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        life--;
        if (life <= 0)
        {
            gameObject.SetActive(false);
        }
           
        
    }
}
