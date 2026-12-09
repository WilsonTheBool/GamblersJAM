using UnityEngine;
using TMPro;

public class TimerManager : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private float duration = 20f;

    private float timeRemaining;
    private bool isRunning = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeRemaining = duration;
        UpdateUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isRunning) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            isRunning = false;
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        timerText.text = $"{timeRemaining:00.00}";
    }
}
