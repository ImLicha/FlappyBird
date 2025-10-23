using UnityEngine;
using UnityEngine.Pool;

public class Pipes : MonoBehaviour
{
    public Transform despawnPoint;
    public ObjectPool<Pipes> ObjectPool { get; set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(despawnPoint.position.x, transform.position.y), Time.deltaTime);
        if (transform.position.x <= despawnPoint.position.x)
        {
            ObjectPool?.Release(this); // zwróć do puli
        }
    }
}
