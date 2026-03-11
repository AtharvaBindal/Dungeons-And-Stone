using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class CorruptedRoomEffect : MonoBehaviour
{
    [Header("Corruption Settings")]
    public float sanityDrainPerSecond = 15f;
    private PlayerStats targetPlayer;

    private void Start()
    {
        BoxCollider col = GetComponent<BoxCollider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetPlayer = other.GetComponent<PlayerStats>();
            Debug.LogError("You have stepped into a Corrupted abyss. Your mind begins to unravel!");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (targetPlayer != null)
        {
            targetPlayer.DrainSanity(sanityDrainPerSecond * Time.deltaTime);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetPlayer = null;
            Debug.Log("You step out of the Abyss. The oppressive atmosphere fades.");
        }
    }
}
