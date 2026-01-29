using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered by: " + other.name);

        if (other.CompareTag("Player"))
        {
            // Probeert het PlayerRespawn script van de speler op te halen
            PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();

            if (respawn != null)
            {
                // Roept de Die() functie aan → speler sterft en respawnt
                respawn.Die();
            }
            else
            {
                // Error als PlayerRespawn niet op de speler zit
                Debug.LogError("PlayerRespawn component NOT found!");
            }
        }
    }
}
