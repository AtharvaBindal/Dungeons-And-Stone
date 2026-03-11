using UnityEngine;
using UnityEngine.Events;

public class WorldClock : MonoBehaviour
{
    [Header("Calendar")]
    public int currentDay = 1;
    public int daysInMonth = 30;
    public int currentMonth = 1;

    [Header("Events")]
    public UnityEvent OnMonthEnded;

    /// <summary>
    /// Advances the calendar by a given number of days.
    /// Used when resting or passing time in the labyrinth.
    /// </summary>
    public void AdvanceDays(int amount)
    {
        currentDay += amount;
        Debug.Log($"Passed {amount} days. It is now Day {currentDay} of Month {currentMonth}.");

        if (currentDay > daysInMonth)
        {
            // Calculate remainder if they passed multiple months
            while (currentDay > daysInMonth)
            {
                currentDay -= daysInMonth;
                currentMonth++;
                TriggerMonthEnd();
            }
        }
    }

    private void TriggerMonthEnd()
    {
        Debug.LogWarning($"--- MONTH ENDED! It is now Month {currentMonth} ---");
        
        // Fire event to notify Tax Collectors or other monthly reset logic
        if (OnMonthEnded != null)
        {
            OnMonthEnded.Invoke();
        }
    }

    // For testing
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            AdvanceDays(1);
        }
    }
}
