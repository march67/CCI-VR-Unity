using UnityEngine;

public class CarMovement : MonoBehaviour
{
    [Header("Configuration")]
    public float speed = 8f;
    public float resetPositionX = -45f;
    public float startPositionX = 50f;

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        if (transform.position.x < resetPositionX)
        {
            Destroy(gameObject);
        }
    }
}