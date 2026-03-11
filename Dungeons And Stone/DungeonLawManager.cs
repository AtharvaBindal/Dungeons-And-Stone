using UnityEngine;

[RequireComponent(typeof(EconomyManager))]
[RequireComponent(typeof(WorldClock))]
public class DungeonLawManager : MonoBehaviour
{
    private EconomyManager economy;
    private WorldClock clock;

    private void Awake()
    {
        economy = GetComponent<EconomyManager>();
        clock = GetComponent<WorldClock>();

        // Subscribe to the end of the month trigger
        if (clock != null)
        {
            clock.OnMonthEnded.AddListener(EnforceTaxLaw);
        }
    }

    private void EnforceTaxLaw()
    {
        Debug.LogWarning("Dungeon Law Manager: The Tax Collector has arrived!");

        if (economy.CanPayTax())
        {
            economy.DeductTax();
            Debug.Log("Dungeon Law Manager: Tax paid successfully. You may continue to live freely... for now.");
            
            // Ask if they want to enter the Labyrinth voluntarily
            PromptVoluntaryDungeonEntry();
        }
        else
        {
            Debug.LogError("Dungeon Law Manager: INSOLVENT! You cannot pay the tax.");
            ForceDungeonEntry();
        }
    }

    private void PromptVoluntaryDungeonEntry()
    {
        // This is where you would pop up a UI asking "Enter the Labyrinth?"
        Debug.Log("UI Prompt: Do you wish to enter the Maw today? (Press 'Y' or use menu)");
    }

    private void ForceDungeonEntry()
    {
        // Punish player for not paying tax by throwing them into the dungeon
        Debug.LogError("--- ARRESTED! ---");
        Debug.LogError("The City Guard drags you to the Labyrinth entrance! Survive and return with wealth, or die paying your debt!");
        
        // Trigger Scene Load to the lowest floor of the Labyrinth here...
        // SceneManager.LoadScene("ProceduralLabyrinth_Floor1");
    }
}
