using UnityEngine;

public class VirtualInput : MonoBehaviour
{
    public static VirtualInput Instance;
    Vector2 movement = Vector2.zero;

    void Awake() { Instance = this; }

    public void SetMovement(Vector2 mv) { movement = mv; }
    public Vector2 GetMovement() { return movement; }
}
