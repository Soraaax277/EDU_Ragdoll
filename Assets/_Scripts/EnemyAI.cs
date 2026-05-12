using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float rotationSpeed = 5f;

    private Transform player;
    private Animator animator;
    private Rigidbody[] ragdollRigidbodies;
    private Collider[] ragdollColliders;
    private bool isRagdoll = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        animator = GetComponent<Animator>();
        ragdollRigidbodies = GetComponentsInChildren<Rigidbody>();
        ragdollColliders = GetComponentsInChildren<Collider>();

        ToggleRagdoll(false);
    }

    void Update()
    {
        if (isRagdoll) return;
        MoveTowardsPlayer();
    }

    void MoveTowardsPlayer()
    {
        if (player == null) return;

        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
            
            if (animator != null)
            {
                animator.SetFloat("Speed", moveSpeed);
            }
        }
    }

    public void TriggerRagdoll()
    {
        if (isRagdoll) return;
        ToggleRagdoll(true);
        StabilizePhysics();
    }

    private void StabilizePhysics()
    {
        foreach (Rigidbody rb in ragdollRigidbodies)
        {
            rb.maxDepenetrationVelocity = 2f; 
            rb.velocity = Vector3.ClampMagnitude(rb.velocity, 5f);
            rb.angularVelocity = Vector3.zero;
        }

        Collider[] myColliders = GetComponentsInChildren<Collider>();
        foreach (var other in FindObjectsOfType<EnemyAI>())
        {
            if (other == this) continue;
            Collider[] otherColliders = other.GetComponentsInChildren<Collider>();
            foreach (var myCol in myColliders)
            {
                foreach (var otherCol in otherColliders)
                {
                    if (myCol.enabled && otherCol.enabled)
                        Physics.IgnoreCollision(myCol, otherCol);
                }
            }
        }
    }

    private void ToggleRagdoll(bool state)
    {
        isRagdoll = state;

        if (animator != null)
        {
            animator.enabled = !state;
        }

        foreach (Rigidbody rb in ragdollRigidbodies)
        {
            rb.isKinematic = !state;
        }

        Collider mainCollider = GetComponent<Collider>();
        if (mainCollider != null) mainCollider.enabled = !state;

        Rigidbody mainRB = GetComponent<Rigidbody>();
        if (mainRB != null) mainRB.isKinematic = state;
    }
}
