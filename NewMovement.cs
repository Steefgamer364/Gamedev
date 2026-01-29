using UnityEngine;

// Zorgt ervoor dat dit script alleen werkt als er een CharacterController op zit
[RequireComponent(typeof(CharacterController))]
public class NewMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    // Bewegingssnelheid van de speler
    public float moveSpeed = 6f;

    // Zwaartekracht (negatief zodat de speler naar beneden valt)
    public float gravity = -9.81f;

    // Hoogte van de sprong
    public float jumpHeight = 2.5f;

    // Referentie naar de CharacterController
    private CharacterController controller;

    // Houdt verticale snelheid bij (springen / vallen)
    private Vector3 velocity;

    // Checkt of de speler de grond raakt
    private bool isGrounded;

    // Voorkomt dat de speler oneindig kan springen
    private bool canJump = true;

    void Start()
    {
        // Haalt de CharacterController component op
        controller = GetComponent<CharacterController>();
    }

    // Wordt aangeroepen bij respawn
    // Reset alle movement-gerelateerde waarden
    public void ResetState()
    {
        // Zet de snelheid terug naar nul
        velocity = Vector3.zero;

        // Zorgt ervoor dat de speler weer kan springen
        canJump = true;
    }

    void Update()
    {
        // -------- Ground Check --------
        // Controleert of de speler op de grond staat
        isGrounded = controller.isGrounded;

        if (isGrounded)
        {
            // Kleine negatieve waarde om op de grond te blijven plakken
            if (velocity.y < 0)
                velocity.y = -2f;

            // Speler mag weer springen zodra hij de grond raakt
            canJump = true;
        }

        // -------- Movement Input --------
        // Haalt input op van toetsen of controller
        float x = Input.GetAxis("Horizontal"); // A/D of Links/Rechts
        float z = Input.GetAxis("Vertical");   // W/S of Vooruit/Achteruit

        // Berekent bewegingsrichting op basis van kijkrichting
        Vector3 move = transform.right * x + transform.forward * z;

        // Beweegt de speler horizontaal
        controller.Move(move * moveSpeed * Time.deltaTime);

        // -------- Jump --------
        // Controleert of de speler springt en mag springen
        if (Input.GetButtonDown("Jump") && canJump)
        {
            // Formule om de juiste sprongkracht te berekenen
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            // Voorkomt dubbel springen
            canJump = false;
        }

        // -------- Gravity --------
        // Past zwaartekracht toe elke frame
        velocity.y += gravity * Time.deltaTime;

        // Beweegt de speler verticaal (springen / vallen)
        controller.Move(velocity * Time.deltaTime);
    }
}
