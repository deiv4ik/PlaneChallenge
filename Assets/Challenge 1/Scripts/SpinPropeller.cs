using UnityEngine;
using UnityEngine.UIElements;

public class SpinPropeller : MonoBehaviour
{
    public float rotationSpeed = 200.0f;
    private float horizontalInput;
    void Start()
    {
        
    }

    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.forward, Time.deltaTime * rotationSpeed);
    }
}
