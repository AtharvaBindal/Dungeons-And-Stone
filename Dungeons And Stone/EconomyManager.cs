using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    [Header("Wealth")]
    public int currentCurrency = 0; // Represents Silver/Gold

    [Header("City Living Costs")]
    public int monthlyTaxAmount = 500;

    /// <summary>
    /// Adds currency to the player's wallet.
    /// </summary>
    public void AddCurrency(int amount)
    {
        currentCurrency += amount;
        Debug.Log($"Earned {amount} Silver! Total: {currentCurrency}");
    }

    /// <summary>
    /// Checks if the player can afford the monthly tax.
    /// </summary>
    public bool CanPayTax()
    {
        return currentCurrency >= monthlyTaxAmount;
    }

    /// <summary>
    /// Deducts the monthly tax from the player's wallet.
    /// Returns true if successful, false if they didn't have enough.
    /// </summary>
    public bool DeductTax()
    {
        if (CanPayTax())
        {
            currentCurrency -= monthlyTaxAmount;
            Debug.Log($"Paid Monthly Tax of {monthlyTaxAmount} Silver. Remaining: {currentCurrency}");
            return true;
        }

        Debug.LogError("Failed to pay tax! Not enough currency.");
        return false;
    }

    /// <summary>
    /// Spends money for items, inn, etc.
    /// </summary>
    public bool SpendCurrency(int amount)
    {
        if (currentCurrency >= amount)
        {
            currentCurrency -= amount;
            return true;
        }
        return false;
    }
}
