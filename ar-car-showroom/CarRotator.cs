
using UnityEngine;

public class CarRotator : MonoBehaviour
{
    public Transform car;
    public float rotationAngle = 30f;

    private Quaternion initialRotation;

    void Start()
    {
        if (car != null)
        {
            initialRotation = car.localRotation;
        }
    }

    public void RotateLeft()
    {
        if (car != null)
            car.Rotate(Vector3.up, -rotationAngle, Space.Self);
    }

    public void RotateRight()
    {
        if (car != null)
            car.Rotate(Vector3.up, rotationAngle, Space.Self);
    }

    public void ResetRotation()
    {
        if (car != null)
            car.localRotation = initialRotation;
    }
}
