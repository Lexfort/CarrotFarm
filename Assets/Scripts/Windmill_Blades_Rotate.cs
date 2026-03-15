using UnityEngine;

public class RotateWindmillBladesObject : MonoBehaviour
{
    public float rotationSpeed = 90f;
    public bool rotateClockwise = true;
    public Space rotationSpace = Space.Self; // Self или World

    void Update()
    {
        float direction = rotateClockwise ? 1 : -1;
        float rotation = direction * rotationSpeed * Time.deltaTime;

        // Вращение вокруг оси Y
        transform.Rotate(0, rotation, 0, rotationSpace);
    }
}
