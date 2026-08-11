using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public static Timer instance;
    public TMP_Text[] timerText;

    private float time = 0f;
    private bool running = false;

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    private void Update()
    {
        if (running)
        {
            time += Time.deltaTime;
        }   
    }

    public void StartTimer()
    {
        Debug.Log("StartTimer");
        time = 0;
        running = true;
    }

    public void StopTimer()
    {
        Debug.Log($"StopTimer: {time}");
        running = false;
        foreach (TMP_Text timer in timerText)
        {
            timer.text = $"Time: {time.ToString("F2")}s";
        }
    }

    public void PauseTimer()
    {
        running = !running;
    }
}
