using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    // Naam van de scene die geladen moet worden
    public string nextSceneName;

    // Wordt aangeroepen wanneer iets de trigger collider raakt
    private void OnTriggerEnter(Collider other)
    {
        // Controleert of het object de Player-tag heeft
        if (other.CompareTag("Player"))
        {
            Debug.Log("Finish bereikt!");

            // Gaat naar de volgende scene
            if (!string.IsNullOrEmpty(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
            }
            else
            {
                // Error als er geen scene naam is ingevuld
                Debug.LogError("Next Scene Name is not assigned!");
            }
        }
    }
}
