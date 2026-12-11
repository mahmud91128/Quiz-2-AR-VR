using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class StarPatrol : MonoBehaviour
{
    [Min(0)] public float speed = 2;
    [Tooltip("World positions in order. Two points bounce, longer paths loop.")]
    public Vector2[] patrolPoints;
    [SerializeField] LayerMask walls = 1 << 8;
    Rigidbody body;
    int target;
    void Awake() => body = GetComponent<Rigidbody>();

    public void ResetRoute()
    {
        if (patrolPoints.Length < 2) return;
        body.position = AtDepth(patrolPoints[0]);
        target = 1;
    }

    // The map uses X and Y, with Z measuring height above the board.
    Vector3 AtDepth(Vector2 p) => new Vector3(p.x,p.y,transform.position.z);

    void FixedUpdate()
    {
        if (!GameManager.Instance.Playing || patrolPoints.Length < 2) return;
        Vector2 next = Vector2.MoveTowards(body.position, patrolPoints[target], speed * Time.fixedDeltaTime);
        // Reject edits that would send a trigger through a solid wall.
        Vector3 step = AtDepth(next) - body.position;
        if (Physics.SphereCast(body.position, GetComponent<SphereCollider>().bounds.extents.x,
                                 step.normalized, out _, step.magnitude, walls, QueryTriggerInteraction.Ignore)) return;
        body.MovePosition(AtDepth(next));
        if (next == patrolPoints[target]) target = (target + 1) % patrolPoints.Length;
    }

    void OnDrawGizmosSelected()
    {
        if (patrolPoints == null) return;
        Gizmos.color = Color.cyan;
        for (int i=0; i<patrolPoints.Length; i++)
            Gizmos.DrawLine(patrolPoints[i], patrolPoints[(i+1)%patrolPoints.Length]);
    }
}




