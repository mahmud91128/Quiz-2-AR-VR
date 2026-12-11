using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    public SpriteRenderer glow;
    void Update()
    {
        float pulse = Mathf.Sin(Time.time * 3);
        glow.color = new Color(1, .65f, .15f, .55f + .22f * pulse);
        glow.transform.localScale = new Vector3(1.65f, 1.98f, 1) * (1 + .04f * pulse);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<PlayerMovement>(out _)) GameManager.Instance.Win();
    }
}
