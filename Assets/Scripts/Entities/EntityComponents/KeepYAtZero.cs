using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class KeepYAtZero : MonoBehaviour
{
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void LateUpdate()
    {
        Vector3 pos = transform.position;

        if (pos.y != 0f)
        {
            pos.y = 0f;
            transform.position = pos;
        }
    }
}
