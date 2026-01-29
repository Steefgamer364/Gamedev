using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    // De richting en afstand die het platform aflegt
    // Bijvoorbeeld: (0, 0, 5) betekent 5 units vooruit op de Z-as
    public Vector3 moveOffset = new Vector3(0, 0, 5f);

    // De snelheid waarmee het platform beweegt
    public float speed = 2f;

    // De startpositie van het platform
    private Vector3 startPosition;

    // De eindpositie (startpositie + moveOffset)
    private Vector3 targetPosition;

    void Start()
    {
        // Slaat de oorspronkelijke positie van het platform op
        startPosition = transform.position;

        // Berekent de doelpositie waar het platform naartoe beweegt
        targetPosition = startPosition + moveOffset;
    }

    void Update()
    {
        // Mathf.PingPong zorgt ervoor dat een waarde heen en weer gaat
        // De waarde gaat vloeiend van 0 → 1 → 0 → 1, enzovoort
        float t = Mathf.PingPong(Time.time * speed, 1f);

        // Vector3.Lerp beweegt het platform geleidelijk
        // van de startpositie naar de doelpositie
        // De waarde t bepaalt hoever het platform tussen die twee punten is
        transform.position = Vector3.Lerp(startPosition, targetPosition, t);
    }
}
