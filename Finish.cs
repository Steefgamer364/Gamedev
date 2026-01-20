using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    // Optioneel: de naam van de volgende scene
    public string nextSceneName;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Finish bereikt!");

            // Voorbeeld 1: Ga naar de volgende scene
            if (!string.IsNullOrEmpty(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
            }

            // Voorbeeld 2: of je kunt hier een win UI aanzetten
            // winUI.SetActive(true);
        }
    }
}
