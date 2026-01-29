using UnityEngine;

// Zorgt ervoor dat dit script alleen werkt als er een CharacterController op zit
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

        // Controleert of er een respawn point is ingesteld
        if (respawnPoint == null)
        {
            Debug.LogError("Respawn Point is not assigned!");
        }
    }

    public void Die()
    {
        // Voorkomt dat de speler meerdere keren sterft
        if (isDead) return;
        isDead = true;

        // Zet movement en collision tijdelijk uit
        movement.enabled = false;
        controller.enabled = false;

        // Roept de Respawn functie aan na een vertraging
        Invoke(nameof(Respawn), respawnDelay);
    }

    void Respawn()
    {
        // Zet de positie en rotatie van de speler terug
        transform.position = respawnPoint.position;
        transform.rotation = respawnPoint.rotation;

        // Reset movement-waarden (zoals snelheid, jump state, etc.)
        ResetMovementState();

        // Zet movement en collision weer aan
        controller.enabled = true;
        movement.enabled = true;

        // Speler is weer "levend"
        isDead = false;
    }

    void ResetMovementState()
    {
        // Stuurt een bericht naar het movement script
        // ResetState wordt alleen uitgevoerd als die functie bestaat
        // (voorkomt errors als ResetState niet aanwezig is)
        movement.SendMessage("ResetState", SendMessageOptions.DontRequireReceiver);
    }
}
