using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

[DisallowMultipleComponent]
public class GameManager : MonoBehaviour
{
    public AudioSource audioSource;
    public ParticleSystem particles;
    public Transform hoopTransform;
    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text targetText;
    public GameObject endPanel;
    public TMP_Text endPanelText;

    [Header("Rules")]
    public int targetScore = 20;
    public float timeLimit = 75f;

    [Header("Options")]
    public bool useTimer = true;

    private int _score;
    private float _time;
    private Animator scoreAnimator;
    private Color defaultColor;

    void Start()
    {
        scoreAnimator = scoreText.gameObject.GetComponent<Animator>();
        defaultColor = scoreText.color;

        scoreText.gameObject.SetActive(_score > 0);
        _time = timeLimit;
        if (endPanel) endPanel.SetActive(false);
        Time.timeScale = 1f;
        RefreshAll();
    }

    void Update()
    {
        if (useTimer && _time > 0f)
        {
            _time -= Time.unscaledDeltaTime;
            if (_time <= 0f)
            {
                _time = 0f;
                FinishGame();
            }
            RefreshTimer();
        }
    }

    public void AddScore(int amount)
    {
        _score += amount;
        _score = Mathf.Min(_score, targetScore);

        // Show score if hidden
        if (!scoreText.gameObject.activeSelf)
            scoreText.gameObject.SetActive(true);

        RefreshScore();
        RefreshTarget();

        if (_score >= targetScore)
            FinishGame();
    }

    void RefreshAll()
    {
        if (_score > 0) RefreshScore();
        RefreshTimer();
        RefreshTarget();
    }

    void RefreshScore()
    {

        StopAllCoroutines();
        StartCoroutine(ScoreFlash());
    }

    IEnumerator ScoreFlash()
    {

        if (scoreAnimator) scoreAnimator.Play("scoreAnim", -1, 0f);

        scoreText.color = Color.red;

        yield return new WaitForSecondsRealtime(1f);

        scoreText.color = defaultColor;

        scoreText.text = $"Skor: {_score}";
    }

    void RefreshTimer()
    {
        if (!timerText) return;
        timerText.gameObject.SetActive(useTimer);
        if (useTimer) timerText.text = $"Süre: {Mathf.CeilToInt(_time)}";
    }

    void RefreshTarget()
    {
        if (targetText) targetText.text = $"Hedef: {_score}/{targetScore}";
    }

    void FinishGame()
    {
        Time.timeScale = 0f;
        if (endPanel)
        {
            endPanel.SetActive(true);
            if (endPanelText)
                endPanelText.text = (_score >= targetScore) ? "Kazandın! 🏆" : "Süre doldu!";
        }
    }
    public void OnBallScored()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
        if (particles != null)
        {
            particles.Play();
        }
    }
    public Vector3 GetHoopTransform()
    {
        return hoopTransform.transform.position;
    }
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
