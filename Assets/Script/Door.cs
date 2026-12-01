using UnityEngine;
using UnityEngine.InputSystem;

public class Door : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private bool playerInRange;
    private bool isPressed;

    private void Awake()
    {
        if (animator == null) animator = GetComponentInParent<Animator>();
    }

    private void Update()
    {
        if (!playerInRange || isPressed) return;
        if (Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            animator.SetTrigger("fall");
            isPressed = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
            playerInRange = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
            playerInRange = false;
    }
}