using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Camera camera;

    private void Start()
    {
        camera = Camera.main;
    }

    private void LateUpdate()
    {
        // Take current position and go 1 unit in the direction the camera is currently facing
        // Standard billboard script
        transform.LookAt(transform.position + camera.transform.forward);
    }
}
