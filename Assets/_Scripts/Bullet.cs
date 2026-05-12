using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        EnemyAI enemy = collision.transform.GetComponentInParent<EnemyAI>();
        
        if (enemy == null)
        {
            enemy = collision.transform.root.GetComponent<EnemyAI>();
        }

        if (enemy != null)
        {
            enemy.TriggerRagdoll();
            Destroy(gameObject);
        }
    }
}
