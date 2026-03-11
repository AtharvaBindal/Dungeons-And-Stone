using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerStats))]
public class PlayerController : MonoBehaviour
{
    [Header("Dependencies")]
    private CharacterController characterController;
    private PlayerStats playerStats;
    private Animator animator;

    [Header("Base Movement Settings")]
    [SerializeField] private float baseWalkSpeed = 3f;
    [SerializeField] private float sprintMultiplier = 2f;
    [SerializeField] private float acceleration = 5f;
    [SerializeField] private float deceleration = 10f;
    [SerializeField] private float gravity = -9.81f;

    [Header("Stamina Costs")]
    [SerializeField] private float sprintStaminaCostPerSec = 15f;
    // Default punch stamina cost if fighting bare-handed
    [SerializeField] private float bareHandStaminaCost = 10f; 

    // Internal state
    private Vector3 currentVelocity = Vector3.zero;
    private float currentSpeed = 0f;
    private float velocityY = 0f;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        playerStats = GetComponent<PlayerStats>();
        animator = GetComponent<Animator>(); 
    }

    private void Update()
    {
        HandleMovement();
        HandleAttackInput();
    }

    private void HandleMovement()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 moveInput = transform.right * moveX + transform.forward * moveZ;
        
        if (moveInput.magnitude > 1f) moveInput.Normalize();

        bool isTryingToMove = moveInput.magnitude > 0.1f;
        bool isSprintingInput = Input.GetKey(KeyCode.LeftShift);
        
        // Check Stamina logic via stats (which now calculates Labyrinth weight penalties internally)
        bool canSprint = isSprintingInput && playerStats.HasStamina(sprintStaminaCostPerSec * Time.deltaTime);
        bool isCurrentlySprinting = isTryingToMove && canSprint;

        // Base Speed Adjustments per Class
        float actualWalkSpeed = baseWalkSpeed;
        if (playerStats.CurrentClass != null)
        {
            if (playerStats.CurrentClass.className.Contains("Dwarf")) actualWalkSpeed *= 0.8f; // Dwarves move slower
            if (playerStats.CurrentClass.className.Contains("Beastman")) actualWalkSpeed *= 1.2f; // Beastmen are faster
        }

        float targetSpeed = 0f;

        if (isTryingToMove)
        {
            targetSpeed = isCurrentlySprinting ? (actualWalkSpeed * sprintMultiplier) : actualWalkSpeed;
        }

        float accelRate = isTryingToMove ? acceleration : deceleration;
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accelRate * Time.deltaTime);

        if (isTryingToMove)
        {
            currentVelocity = moveInput * currentSpeed;
        }
        else
        {
            currentVelocity = Vector3.MoveTowards(currentVelocity, Vector3.zero, accelRate * Time.deltaTime);
        }

        // Apply Gravity
        if (characterController.isGrounded)
        {
            if (velocityY < 0f) velocityY = -2f; 
        }
        else
        {
            velocityY += gravity * Time.deltaTime;
        }

        Vector3 finalMovement = currentVelocity + (Vector3.up * velocityY);
        characterController.Move(finalMovement * Time.deltaTime);

        if (isCurrentlySprinting)
        {
            playerStats.DrainStamina(sprintStaminaCostPerSec * Time.deltaTime);
        }

        if (animator != null)
        {
            animator.SetBool("IsWalking", currentSpeed > 0.1f && !isCurrentlySprinting);
            animator.SetBool("IsSprinting", isCurrentlySprinting);
        }
    }

    private void HandleAttackInput()
    {
        if (Input.GetMouseButtonDown(0)) 
        {
            float currentAttackCost = bareHandStaminaCost;
            ItemData currentWeapon = null;

            DurabilityManager durability = GetComponent<DurabilityManager>();
            if (durability != null)
            {
                currentWeapon = durability.equippedWeapon;
                if (currentWeapon != null)
                {
                    currentAttackCost = currentWeapon.staminaCost;
                }
            }

            if (!playerStats.HasStamina(currentAttackCost))
            {
                Debug.Log("Not enough stamina to attack!");
                return;
            }

            playerStats.DrainStamina(currentAttackCost);

            if (animator != null)
            {
                animator.SetTrigger("Attack");
                
                if (currentWeapon != null)
                    Debug.Log($"Attacked with {currentWeapon.itemName} for {currentWeapon.baseDamage} damage! (-{currentAttackCost} Stamina)");
                else
                    Debug.Log($"Attacked barehanded! (-{currentAttackCost} Stamina)");
            }

            // Let Durability Manager handle the decay if a weapon is equipped
            if (durability != null && currentWeapon != null)
            {
                durability.HandleAttackDegradation();
            }
        }
    }
}


}
