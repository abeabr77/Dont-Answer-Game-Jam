using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [SerializeField] private float sensitivity = 5f;
    private Camera camera;
    float cameraRotationX;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camera = GetComponent<Camera>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X");
        float mouseY = Input.GetAxisRaw("Mouse Y");

        mouseX *= sensitivity;
        mouseY *= sensitivity;

        cameraRotationX -= mouseY;
        cameraRotationX = Mathf.Clamp(cameraRotationX, -90f, 90f);

        transform.localRotation = Quaternion.Euler(cameraRotationX, 0, 0);
        transform.parent.Rotate(Vector3.up * mouseX);
    }
}
