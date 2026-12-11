using UnityEngine;

public class FinishBox : MonoBehaviour
{
    public SpriteRenderer glow;
    void Update()
    {
        float pulse = Mathf.Sin(Time.time * 3);
        glow.color = new Color(1, .65f, .15f, .55f + .22f * pulse);
        glow.transform.localScale = new Vector3(1.65f, 1.98f, 1) * (1 + .04f * pulse);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerCube>(out _)) GameManager.Instance.Win();
    }
}


