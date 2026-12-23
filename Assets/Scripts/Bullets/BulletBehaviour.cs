using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    [SerializeField] float speed;
    private Camera mainCamera;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.Translate(Vector2.right * speed * Time.deltaTime);
        timer = timer + 1.0f * Time.deltaTime;
        if (timer >= 3.0f)
        {
            timer = 0.0f;
            gameObject.SetActive(false);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        gameObject.SetActive(false);
    }
}
