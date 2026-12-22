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
    private Button exitButton;
    private Label HighScoreLabel;
    public GameObject DeathEffect;
    public SpriteRenderer shipRenderer;
    public Sprite[] directionSprites = new Sprite[8]; // Array to hold the 8 direction sprites
    public AudioSource audioSource; // Reference to the AudioSource component
    public AudioClip deathSound; // Reference to the death sound clip

    // Start is called once before the first execution of Update after the MonoBehaviour is created
   void Start()
{
    rb = GetComponent<Rigidbody2D>();
    var root = uiDocument.rootVisualElement;
    scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
    restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
    exitButton = uiDocument.rootVisualElement.Q<Button>("VoltarMenuButton");
    HighScoreLabel = uiDocument.rootVisualElement.Q<Label>("HighScoreLabel");
    exitButton.style.visibility = Visibility.Hidden; // Hide the exit button initially
    restartButton.style.visibility = Visibility.Hidden; // Hide the restart button initially
    restartButton.clicked += RestartGame; // Add the RestartGame method to the button's click event
    HighScoreLabel.style.visibility = Visibility.Hidden; // Hide the high score label initially
}

void Update()
{
    UpdateScore();
    MovePlayer();

    if (score > PlayerPrefs.GetInt("HighScore", 0))
    {
        PlayerPrefs.SetInt("HighScore", Mathf.FloorToInt(score));
    }
}

void UpdateScore()
{
    elapsedTime += Time.deltaTime;
    score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
    scoreText.text = "Score: " + score;
    HighScoreLabel.text = "High Score: \n" + PlayerPrefs.GetInt("HighScore", 0);
}

void MovePlayer()
{
    if (Mouse.current.leftButton.wasPressedThisFrame)
    {
        BoosterFlame.SetActive(true);
        audioSource.Play();
    }
    else if (Mouse.current.leftButton.wasReleasedThisFrame)
    {
        BoosterFlame.SetActive(false);
        audioSource.Stop();
    }

    if (Mouse.current.leftButton.isPressed)
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        Vector2 direction = (mousePos - transform.position).normalized;

        if (direction.sqrMagnitude > 0.001f)
        {
            UpdateShipSprite(direction);
            rb.AddForce(direction * thrustForce);
        }
    }

    if (rb.linearVelocity.magnitude > maxSpeed)
    {
        rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
    }
}

void UpdateShipSprite(Vector2 direction)
{
    float angle = Vector2.SignedAngle(Vector2.up, direction); // Calculate the angle between the up vector and the direction vector

    int index = Mathf.RoundToInt(-angle / 45f); // Calculate the index based on the angle (8 directions)

    index = (index % 8 + 8) % 8; // Ensure index is between 0 and 7

    shipRenderer.sprite = directionSprites[index]; //Trade Sprite

}

void OnCollisionEnter2D(Collision2D collision)
{
    Instantiate(DeathEffect, transform.position, transform.rotation);
    AudioSource.PlayClipAtPoint(deathSound, transform.position); // Play the death sound at the player's position
    Destroy(gameObject);
    restartButton.style.visibility = Visibility.Visible; // Show the restart button when the player dies
    HighScoreLabel.style.visibility = Visibility.Visible; // Show the high score label when the player dies
    exitButton.style.visibility = Visibility.Visible; // Show the exit button when the player dies

    exitButton.clicked += () =>
    {
        SceneManager.LoadScene("Menu Principal");
    };
}

void RestartGame()
{
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);

}



}