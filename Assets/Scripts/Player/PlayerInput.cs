using UnityEngine;

// Touches du joueur : flèches, ou Q/A et D (AZERTY et QWERTY), S ou flèche du bas pour freiner.
public class PlayerInput : MonoBehaviour
{
    public float HorizontalInput { get; private set; }
    public bool BrakeInput { get; private set; }

    private void Update()
    {
        HorizontalInput = 0f;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            HorizontalInput = 1f;
        }
        else if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            HorizontalInput = -1f;
        }

        BrakeInput = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
    }
}
