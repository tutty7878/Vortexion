using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class ControledoPlayer : MonoBehaviour
{   

    private float elapsedTime = 0f;
    private float score = 0f;
    public float scoreMultiplier = 10f;
    public float thrustForce = 1f;
    public float maxSpeed = 5f;
    Rigidbody2D rb;
    public UIDocument uiDocument;
    public GameObject BoosterFlame;
    private Label scoreText;
    private Button restartButton;
    public GameObject DeathEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
   void Start()
{
    rb = GetComponent<Rigidbody2D>();
    scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
    restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
    restartButton.style.visibility = Visibility.Hidden; // Hide the restart button initially
    restartButton.clicked += RestartGame; // Add the RestartGame method to the button's click event
}

void Update()
{
    UpdateScore();
    MovePlayer();
}

void UpdateScore()
{
    elapsedTime += Time.deltaTime;
    score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
    Debug.Log("Score: " + score);
    scoreText.text = "Score: " + score;
}

void MovePlayer()
{
    if (Mouse.current.leftButton.isPressed)
    {
        // Get the mouse position in world space
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        Vector2 direction = (mousePos - transform.position).normalized;

        // Move the player in the direction of the mouse click
        transform.up = direction;
        rb.AddForce(direction * thrustForce);
    }

    if (rb.linearVelocity.magnitude > maxSpeed)
    {
        rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
    }

    if (Mouse.current.leftButton.wasPressedThisFrame)
    {
        BoosterFlame.SetActive(true);
    }
    else if (Mouse.current.leftButton.wasReleasedThisFrame)
    {
        BoosterFlame.SetActive(false);
    }
}

void OnCollisionEnter2D(Collision2D collision)
{
    Instantiate(DeathEffect, transform.position, transform.rotation);
    Destroy(gameObject);
    restartButton.style.visibility = Visibility.Visible; // Show the restart button when the player dies
}

void RestartGame()
{
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);

}



}