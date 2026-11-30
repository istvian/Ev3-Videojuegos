using System.Collections;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] private float rotationSpeed = 45f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Calcula la rotación para este paso de físicas
        Quaternion deltaRotation = Quaternion.Euler(0f, rotationSpeed * Time.fixedDeltaTime, 0f);

        // Aplica la rotación acumulativa
        rb.MoveRotation(rb.rotation * deltaRotation);
    }
}
