using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI totalPointsText;
    [SerializeField] private TextMeshProUGUI totalSurviveTime;
    [SerializeField] private TextMeshProUGUI pointsText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Toggle[] heartToggle;

    private int currentPoints = 0;

    private float surviveTime = 0f; 
    private float scoreTimer;
    private float noDamageTimer;

    private int multiplier = 1;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        gameOverPanel.SetActive(false);
        retryButton.onClick.AddListener(Retry);
    }

    private void Update()
    {
        surviveTime += Time.deltaTime;

        scoreTimer += Time.deltaTime;
        noDamageTimer += Time.deltaTime;

        ObtainsPointsCalculate();
        CurrentPointCalculate();

    }

    private void CurrentPointCalculate()
    {
        if (scoreTimer >= 5f)
        {
            currentPoints += 10 * multiplier;
            scoreTimer = 0f;

            UpdatePoints();
        }
    }

    private void ObtainsPointsCalculate()
    {
        if (noDamageTimer >= 30f)
        {
            multiplier = 5;
        }
        else if (noDamageTimer >= 10f)
        {
            multiplier = 4;
        }
        else if (noDamageTimer >= 5f)
        {
            multiplier = 2;
        }
        else
        {
            multiplier = 1;
        }
    }

    private void UpdatePoints()
    {
        pointsText.text = currentPoints.ToString();
    }

    public void AddPoints(int points)
    {
        currentPoints += points * multiplier;
        UpdatePoints();
    }

    public void HeartToggle(int index)
    {
        heartToggle[index].isOn = true;
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        totalPointsText.text = currentPoints.ToString(); 
        totalSurviveTime.text = Mathf.FloorToInt(surviveTime).ToString() + "s";
    }

    public void Refresh()
    {
        noDamageTimer = 0f;
        multiplier = 1;
    }

    private void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
