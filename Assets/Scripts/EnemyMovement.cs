using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class EnemyMovement : MonoBehaviour
{
    [Min(0)] public float speed = 2;
    [Tooltip("World positions in order. Two points bounce, longer paths loop.")]
    public Vector2[] patrolPoints;
    [SerializeField] LayerMask walls = 1 << 8;
    Rigidbody2D body;
    int target;
    void Awake() => body = GetComponent<Rigidbody2D>();

    public void ResetRoute()
    {
        if (patrolPoints.Length < 2) return;
        body.position = patrolPoints[0];
        body.velocity = Vector2.zero;
        target = 1;
    }

    void FixedUpdate()
    {
        if (!GameManager.Instance.Playing || patrolPoints.Length < 2) return;
        Vector2 next = Vector2.MoveTowards(body.position, patrolPoints[target], speed * Time.fixedDeltaTime);
        // Reject edits that would send a trigger through a solid wall.
        Vector2 step = next - body.position;
        if (Physics2D.CircleCast(body.position, GetComponent<CircleCollider2D>().radius,
                                 step.normalized, step.magnitude, walls)) return;
        body.MovePosition(next);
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
