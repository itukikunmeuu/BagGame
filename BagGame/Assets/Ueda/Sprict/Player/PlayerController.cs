using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private float moveSpeed = 5f;

    private void Update()
    {
        // ƒQ[ƒ€’â~’†‚Íˆ—‚µ‚È‚¢
        if (gameManager == null || !gameManager.IsGameRunning)
        {
            return;
        }

        if (Keyboard.current == null)
        {
            return;
        }

        Vector2 input = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) input.y += 1;
        if (Keyboard.current.sKey.isPressed) input.y -= 1;
        if (Keyboard.current.dKey.isPressed) input.x += 1;
        if (Keyboard.current.aKey.isPressed) input.x -= 1;

        Vector3 direction = new Vector3(input.x, 0f, input.y).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;
    }
}
