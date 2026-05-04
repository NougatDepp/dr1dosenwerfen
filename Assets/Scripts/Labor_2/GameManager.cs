using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static GameManager instance;

    public GameObject scoreText;
    public GameObject timeText;


    [SerializeField]
    private int score;
    private float timeLimitInSeconds;

    void Awake()
    {
        if (instance)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this.gameObject.GetComponent<GameManager>();
        }
    }

    void Start()
    {
        restartGame();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        scoreText.GetComponent<TextMeshProUGUI>().text = score.ToString();
        if(timeLimitInSeconds > 0)
        {
            timeLimitInSeconds -= Time.deltaTime;
            if(timeLimitInSeconds < 0) timeLimitInSeconds = 0;
            timeText.GetComponent<TextMeshProUGUI>().text = timeLimitInSeconds.ToString("#.00");
        }


    }

    public void increaseScore()
    {
        score++;
    }

    public void restartGame()
    {
        if(timeLimitInSeconds > 0) return;
        score = 0;
        timeLimitInSeconds = 30;
    }

    public float getRemainingTime()
    {
        return timeLimitInSeconds;
    }
}
