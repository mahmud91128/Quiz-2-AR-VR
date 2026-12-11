using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 3.6f;
    [SerializeField] float protectionSeconds = 1;
    Rigidbody2D body;
    SpriteRenderer sprite;
    Vector2 spawn, direction;
    float shield;
    public bool Protected => shield > 0;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        spawn = body.position;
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
        if (GameManager.Instance.Playing)
            body.MovePosition(body.position + direction * (speed * Time.fixedDeltaTime));
    }

    public void ResetPlayer(bool afterHit)
    {
        body.velocity = Vector2.zero;
        body.position = spawn;
        shield = afterHit ? protectionSeconds : 0;
        sprite.enabled = true;
        direction = Vector2.zero;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<EnemyMovement>(out _)) GameManager.Instance.Hit();
    }
}
