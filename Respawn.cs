using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerRespawn : MonoBehaviour
{
    public Transform respawnPoint;
    public float respawnDelay = 1f;

    private CharacterController controller;
    private NewMovement movement;
    private bool isDead;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        movement = GetComponent<NewMovement>();

        if (respawnPoint == null)
        {
            Debug.LogError("Respawn Point is not assigned!");
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        // Disable movement + controller
        movement.enabled = false;
        controller.enabled = false;

        Invoke(nameof(Respawn), respawnDelay);
    }

    void Respawn()
    {
        // Move player
        transform.position = respawnPoint.position;
        transform.rotation = respawnPoint.rotation;

        // Reset movement state
        ResetMovementState();

        // Re-enable controller + movement
        controller.enabled = true;
        movement.enabled = true;

        isDead = false;
    }

    void ResetMovementState()
    {
        // Reset private movement values via reflection-safe method
        // (we reset by recreating movement state logically)
        movement.SendMessage("ResetState", SendMessageOptions.DontRequireReceiver);
    }
}
