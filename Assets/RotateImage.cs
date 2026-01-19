using UnityEngine;
using UnityEngine.UI;

public class RotateImage : MonoBehaviour
{
    public float rotationSpeed = 50f; // Adjust the speed of rotation as needed

    // Update is called once per frame
    void Update()
    {
        // Rotate the image continuously around the z-axis
        transform.Rotate(0, 0, +rotationSpeed * Time.deltaTime); // Ensure the negative speed is applied correctly
    }
}
