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
    private Label scoreText;
    private Button restartButton;
    private Button exitButton;
    private Label HighScoreLabel;
    public GameObject DeathEffect;
    public SpriteRenderer shipRenderer;
    public Sprite[] directionSprites = new Sprite[8]; // os 8 sprites de direção
    public AudioSource audioSource;
    public AudioClip deathSound;
    private bool usarWASD;
    private bool propulsorLigado;

    void Start()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("Volume", 1f);   // volume escolhido no menu
        usarWASD = PlayerPrefs.GetInt("Controles", 0) == 1;          // 0 = Mouse, 1 = WASD
        rb = GetComponent<Rigidbody2D>();

        var root = uiDocument.rootVisualElement;
        scoreText = root.Q<Label>("ScoreLabel");
        restartButton = root.Q<Button>("RestartButton");
        exitButton = root.Q<Button>("VoltarMenuButton");
        HighScoreLabel = root.Q<Label>("HighScoreLabel");

        exitButton.style.visibility = Visibility.Hidden;
        restartButton.style.visibility = Visibility.Hidden;
        HighScoreLabel.style.visibility = Visibility.Hidden;

        restartButton.clicked += RestartGame;
        exitButton.clicked += () => SceneManager.LoadScene("Menu Principal");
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
        Vector2 direction = Vector2.zero;
        bool acelerando;

        if (usarWASD)
        {
            var k = Keyboard.current;
            if (k != null)
            {
                if (k.wKey.isPressed || k.upArrowKey.isPressed) direction.y += 1;
                if (k.sKey.isPressed || k.downArrowKey.isPressed) direction.y -= 1;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) direction.x += 1;
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) direction.x -= 1;
            }
            direction = direction.normalized;
            acelerando = direction != Vector2.zero;
        }
        else
        {
            acelerando = Mouse.current.leftButton.isPressed;
            if (acelerando)
            {
                Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
                direction = (mousePos - transform.position).normalized;
            }
        }

        AtualizarPropulsor(acelerando);

        if (acelerando && direction.sqrMagnitude > 0.001f)
        {
            UpdateShipSprite(direction);
            rb.AddForce(direction * thrustForce);
        }

        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    // Só liga ou desliga o som quando o estado muda
    void AtualizarPropulsor(bool ligado)
    {
        if (ligado == propulsorLigado) return;

        propulsorLigado = ligado;
        if (ligado) audioSource.Play();
        else audioSource.Stop();
    }

    void UpdateShipSprite(Vector2 direction)
    {
        float angle = Vector2.SignedAngle(Vector2.up, direction);
        int index = Mathf.RoundToInt(-angle / 45f);   // 8 direções
        index = (index % 8 + 8) % 8;                  // garante de 0 a 7
        shipRenderer.sprite = directionSprites[index];
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (PlayerPrefs.GetInt("ReduzirEfeitos", 0) == 0)
            Instantiate(DeathEffect, transform.position, transform.rotation);

        AudioSource.PlayClipAtPoint(deathSound, transform.position);
        PlayerPrefs.Save(); // garante que o recorde foi gravado

        restartButton.style.visibility = Visibility.Visible;
        HighScoreLabel.style.visibility = Visibility.Visible;
        exitButton.style.visibility = Visibility.Visible;

        Destroy(gameObject);
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}