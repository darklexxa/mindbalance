using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Win / Phases")]
    public float winTime = 90f;
    public GameObject winText;
    public TextMeshProUGUI phaseText;
    public GameObject endPanel;
    public Node[] nodes;
    public AudioManager audioManager;
    public PacketSpawner packetSpawner;
    public TextMeshProUGUI comboText;

    public Transform cameraTransform;
    public float shakeIntensity = 0.2f;

    public GameObject restartButton;

    public TextMeshProUGUI timerText;
    public GameObject gameOverText;
    public TextMeshProUGUI resultText;

    private int currentPhase = 1;
    private Packet selectedPacket;
    private bool gameOver;
    private float timeSurvived;
    private int combo;
    private Vector3 originalCamPos;
    private float panicCooldown = 10f;
    private float lastPanicTime;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        originalCamPos = cameraTransform.position;
        
        if (audioManager != null)
        {
            Debug.Log("AudioManager found");
            audioManager.PlayGameMusic();
        }
        else
        {
            Debug.Log("AudioManager NOT assigned");
        }
    }

    private void Update()
    {
        if (gameOver)
            return;

        timeSurvived += Time.deltaTime;

        if (timerText != null)
            timerText.text = "Time: " + Mathf.FloorToInt(timeSurvived);
        HandlePhases();
        CheckWinCondition();
        HandleCameraShake();
        HandleInput();
        CheckLoseCondition();
    }

    public void SelectPacket(Packet packet)
    {
        if (selectedPacket != null)
            selectedPacket.Deselect();

        selectedPacket = packet;
    }

    private void HandleInput()
    {
        if (selectedPacket == null)
            return;

        if (!Input.GetMouseButtonDown(0))
            return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D[] hits = Physics2D.OverlapPointAll(mousePos);

        foreach (Collider2D hit in hits)
        {
            Node node = hit.GetComponent<Node>();

            if (node != null)
            {
                selectedPacket.SetTarget(node);
                selectedPacket.Deselect();
                selectedPacket = null;
                return;
            }
        }
    }

    private void CheckLoseCondition()
    {
        int overloadedCount = 0;

        foreach (Node node in nodes)
        {
            if (node.IsOverloaded)
                overloadedCount++;
        }

        if (overloadedCount >= 2)
        {
            GameOver();
        }
    }

        private void GameOver()
    {
        gameOver = true;

        AudioManager.Instance.PlayGameOver();

        if (endPanel != null)
            endPanel.SetActive(true);

        if (restartButton != null)
            restartButton.SetActive(true);

        if (gameOverText != null)
            gameOverText.SetActive(true);

        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
            resultText.text = "Time: " + Mathf.FloorToInt(timeSurvived);
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    private void HandleCameraShake()
    {
        int overloadedCount = 0;

        foreach (Node node in nodes)
        {
            if (node.IsOverloaded)
                overloadedCount++;
        }

        if (overloadedCount > 0)
        {
            float intensity = shakeIntensity * overloadedCount;

            cameraTransform.position = originalCamPos + new Vector3(
                Random.Range(-intensity, intensity),
                Random.Range(-intensity, intensity),
                0
            );
        }
        else
        {
            cameraTransform.position = originalCamPos;
        }
    }
    public void RegisterPacketResult(bool correct)
{
    if (correct)
    {
        combo++;

        if (comboText != null)
            comboText.text = "Combo: " + combo;

        if (combo >= 5)
        {
            ReduceAllLoads(10f);
            combo = 0;

            if (comboText != null)
                comboText.text = "Combo Bonus!";
        }
    }
    else
    {
        combo = 0;

        if (comboText != null)
            comboText.text = "Combo: 0";
    }
    }

    private void ReduceAllLoads(float amount)
    {
        foreach (Node node in nodes)
        {
            node.currentLoad -= amount;
            node.currentLoad = Mathf.Max(0f, node.currentLoad);
        }
    }

    public void TriggerEmotionPanic()
    {
        if (timeSurvived < 15f)
            return;
        if (Time.time - lastPanicTime < panicCooldown)
            return;

        lastPanicTime = Time.time;

        if (packetSpawner != null)
            packetSpawner.SpawnEmotionBurst(2);
    }
    private void HandlePhases()
    {
        int newPhase = 1;

        if (timeSurvived >= 30f && timeSurvived < 60f)
            newPhase = 2;
        else if (timeSurvived >= 60f)
            newPhase = 3;

        if (newPhase != currentPhase)
        {
            currentPhase = newPhase;

            if (packetSpawner != null)
                packetSpawner.SetPhase(currentPhase);

            if (phaseText != null)
                phaseText.text = "Phase " + currentPhase;
        }
    }

    private void CheckWinCondition()
    {
        if (timeSurvived >= winTime)
        {
            WinGame();
        }
    }

    private void WinGame()
    {
        gameOver = true;

        if (endPanel != null)
            endPanel.SetActive(true);

        if (winText != null)
            winText.SetActive(true);

        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
            resultText.text = "You survived: " + Mathf.FloorToInt(timeSurvived);
        }

        if (restartButton != null)
            restartButton.SetActive(true);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayWinMusic();
        
        Time.timeScale = 0f;
    }
}