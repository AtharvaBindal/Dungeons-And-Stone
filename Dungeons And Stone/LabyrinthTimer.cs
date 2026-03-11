using UnityEngine;
using UnityEngine.Events;

public class LabyrinthTimer : MonoBehaviour
{
    [Header("Time Settings (In Seconds)")]
    public float dayCycleLength = 300f; // 5 real-time minutes until night
    public float currentTime = 0f;
    
    public bool isNight = false;

    [Header("Events")]
    public UnityEvent OnNightFalls;
    public UnityEvent OnDayBreaks;

    private void Update()
    {
        currentTime += Time.deltaTime;

        if (currentTime >= dayCycleLength)
        {
            ToggleCycle();
            currentTime = 0f;
        }
    }

    private void ToggleCycle()
    {
        isNight = !isNight;

        if (isNight)
        {
            Debug.LogError("The lights of the Maw extinguish... Night has fallen.");
            if (OnNightFalls != null) OnNightFalls.Invoke();
        }
        else
        {
            Debug.LogWarning("The Maw brightens. Day has broken.");
            if (OnDayBreaks != null) OnDayBreaks.Invoke();
        }
    }
}
