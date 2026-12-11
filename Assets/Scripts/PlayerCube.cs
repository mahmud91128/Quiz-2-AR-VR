using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class PlayerCube : MonoBehaviour
{
    [SerializeField] float speed = 3.6f;
    [SerializeField] float protectionSeconds = 1;
    Rigidbody body;
    MeshRenderer sprite;
    Vector3 spawn;
    Vector2 direction;
    BoxCollider box;
    float shield;
    public bool Protected => shield > 0;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        sprite = GetComponent<MeshRenderer>();
        spawn = body.position;
        box = GetComponent<BoxCollider>();
    }

    void Update()
    {
        // Read keys every frame. A newly pressed axis wins at corners.
        int x = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0)
              - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
        int y = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0)
              - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0);
        if (x != 0 && y != 0)
        {
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S) ||
                Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow))
                x = 0;
            else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D) ||
                Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))
                y = 0;
            else if (direction.y != 0) x = 0;
            else y = 0;
        }
        direction = new Vector2(x,y);
        shield = Mathf.Max(0, shield - Time.deltaTime);
        sprite.enabled = !Protected || Mathf.Repeat(shield, .16f) < .1f;
    }

    void FixedUpdate()
    {
        if (!GameManager.Instance.Playing || direction == Vector2.zero) return;
        // Sweep the whole cube so even a high speed cannot tunnel through a thin box.
        Vector3 axis = direction;
        float distance = speed * Time.fixedDeltaTime;
        Vector3 half = Vector3.Scale(box.size, transform.lossyScale) * .5f;
        if (Physics.BoxCast(body.position, half, axis, out RaycastHit hit,
            Quaternion.identity, distance + .004f, 1 << 8, QueryTriggerInteraction.Ignore))
            distance = Mathf.Max(0, hit.distance - .004f);
        body.MovePosition(body.position + axis * distance);
    }

    public void ResetPlayer(bool afterHit)
    {
        
        body.position = spawn;
        shield = afterHit ? protectionSeconds : 0;
        sprite.enabled = true;
        direction = Vector2.zero;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<StarPatrol>(out _)) GameManager.Instance.Hit();
    }
}
