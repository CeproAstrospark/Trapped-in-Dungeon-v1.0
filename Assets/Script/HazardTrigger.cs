using UnityEngine;

public class HazardTrigger : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private void Awake()
    {
        if (animator == null) animator = GetComponentInParent<Animator>();
        Debug.Log("HazardTrigger animator found: " + animator);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger touched by: " + other.name);

        if (other.GetComponentInParent<PlayerController>() != null)
        {
            animator.SetTrigger("fall");
            Debug.Log("fall triggered");
        }
    }
}