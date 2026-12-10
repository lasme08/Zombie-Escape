using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Transform PlayerCam;
    public float MouseSensitivity = 200f;
    float Xrotation = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        float MouseX = Input.GetAxis("Mouse X") * MouseSensitivity * Time.deltaTime;
        float MouseY = Input.GetAxis("Mouse Y") * MouseSensitivity * Time.deltaTime;

        Xrotation -= MouseY;
        Xrotation = Mathf.Clamp(Xrotation, -90f, 90f);

        PlayerCam.transform.localRotation = Quaternion.Euler(Xrotation, 0f, 0f);
        transform.Rotate(Vector3.up * MouseX);
    }
}
