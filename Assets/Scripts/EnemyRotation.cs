using UnityEngine;

public class EnemyRotation : MonoBehaviour
{
    public float degreesPerSecond = 42;
    // Only rotate the artwork. The circular trigger stays centered.
    void Update() => transform.Rotate(0, 0, degreesPerSecond * Time.deltaTime);
}
