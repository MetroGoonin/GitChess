using UnityEngine;
using TMPro;
public class Timer2 : MonoBehaviour
{
    public Canvas canvas;
    public BoardSetup boardSetup;
    private float timeDuration = 10f * 60f;
    private float timer;
    [SerializeField]
    private TextMeshProUGUI firstMinute;
    [SerializeField]
    private TextMeshProUGUI secondMinute;
    [SerializeField]
    private TextMeshProUGUI separator;
    [SerializeField]
    private TextMeshProUGUI firstSecond;
    [SerializeField]
    private TextMeshProUGUI secondSecond;
    private float flashTimer;
    private float flashDuration = 1f;
    private void Start()
    {
        ResetTimer();
    }
    private void Update()
    {
        if (timer > 0 && boardSetup.turn % 2 == 1 && boardSetup.turn > boardSetup.turnone && !boardSetup.gameOver)
        {
            timer -= Time.deltaTime;
            UpdateTimerDisplay(timer);
        }

        else if (timer <= 0)
        {
            if (!boardSetup.gameOver)
            {
                Debug.Log("White wins by timeout");
                boardSetup.gameOver = true;
                GameObject newGamePanel = FindInactiveObjectByName("New Game");
                newGamePanel.SetActive(true);

            }
            Flash();
        }

    }
    private void ResetTimer()
    {
        timer = timeDuration;
    }
    private void UpdateTimerDisplay(float time)
    {
        float minutes = Mathf.FloorToInt(time / 60), seconds = Mathf.FloorToInt(time % 60);
        string currentTime = string.Format("{00:00}{1:00}", minutes, seconds);
        firstMinute.text = currentTime[0].ToString();
        secondMinute.text = currentTime[1].ToString();
        firstSecond.text = currentTime[2].ToString();
        secondSecond.text = currentTime[3].ToString();
    }
    private void Flash()
    {
        if (timer != 0)
        {
            timer = 0;
            UpdateTimerDisplay(timer);
        }
        if (flashTimer <= 0)
            flashTimer = flashDuration;
        else if (flashTimer >= flashDuration / 2)
        {
            flashTimer -= Time.deltaTime;
            SetTextDisplay(false);
        }
        else
        {
            flashTimer -= Time.deltaTime;
            SetTextDisplay(true);
        }
    }
    private void SetTextDisplay(bool enabled)
    {
        firstMinute.enabled = enabled;
        firstSecond.enabled = enabled;
        separator.enabled = enabled;
        secondMinute.enabled = enabled;
        secondSecond.enabled = enabled;
    }
    private GameObject FindInactiveObjectByName(string name)
    {
        Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
        foreach (Transform t in allTransforms)
        {
            if (t.hideFlags == HideFlags.None && t.name == name)
            {
                return t.gameObject;
            }
        }
        return null;
    }
}
