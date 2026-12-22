using UnityEngine;

public class Obstaculos : MonoBehaviour
{
    
    public float speedMultiplier = 2f;
    private float TimePassed = 0f;
    private float interval = 10f;
    public float minSize = 0.5f;
    public float maxSize = 2.0f;
    public float minSpeed = 100f;
    public float maxSpeed = 250f;
    public float maxSpinSpeed = 10f;
    public GameObject bounceEffectPrefab;
    Rigidbody2D rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float randomTorque = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        
        float randomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomSize, randomSize, 1);

        float randomSpeed = Random.Range(minSpeed, maxSpeed) / randomSize; // Adjust speed based on size (smaller objects move faster)
        Vector2 randomDirection = Random.insideUnitCircle;

        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(randomDirection * randomSpeed);
        rb.AddTorque(randomTorque);
    }

    // Update is called once per frame
    void Update()
    {
        TimePassed += Time.deltaTime;
        
        if (TimePassed >= interval)
        {
            TimePassed = 0f;
            rb.linearVelocity *= speedMultiplier;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
{
Vector2 contactPoint = collision.GetContact(0).point; 
  GameObject bounceEffect = Instantiate(bounceEffectPrefab, contactPoint, Quaternion.identity);

 // Destroy the effect after 1 second
   Destroy(bounceEffect, 1f);
}
}
