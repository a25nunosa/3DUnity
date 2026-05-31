using UnityEngine;
using UnityEngine.AI;

public class MovePosition : MonoBehaviour
{
    Transform target;
    NavMeshAgent agent;
    Rigidbody rb;
    Collider col;
    [SerializeField] private float pushBackForce = 5f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        
        if (rb != null)
        {
            // Rigidbody NO kinematic para que las físicas eviten atravesar objetos
            rb.isKinematic = false;
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationY;
            rb.useGravity = true;
        }
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            target = player.transform;
    }

    void Update()
    {
        // Solo actualizar destino si está en el NavMesh
        if (target != null && agent != null && agent.isOnNavMesh)
        {
            agent.SetDestination(target.position);
        }
    }
    
    void FixedUpdate()
    {
        // Detectar si está atravesando algún objeto y empujarlo hacia atrás
        DetectAndPushBack();
    }
    
    private void DetectAndPushBack()
    {
        if (rb == null || col == null) return;
        
        Collider[] colliders = Physics.OverlapSphere(transform.position, 0.5f);
        foreach (Collider c in colliders)
        {
            if (c.gameObject != gameObject && c.CompareTag("Obstacle"))
            {
                Vector3 direction = (transform.position - c.transform.position).normalized;
                rb.linearVelocity = direction * pushBackForce;
                return;
            }
        }
    }
}