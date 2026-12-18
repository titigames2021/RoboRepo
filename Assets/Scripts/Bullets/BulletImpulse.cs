using UnityEngine;

public class BulletImpulse : MonoBehaviour
{
    [SerializeField] float speed;
    void Update()
    {
        gameObject.transform.Translate(Vector2.right * speed * Time.deltaTime);
    }
}
