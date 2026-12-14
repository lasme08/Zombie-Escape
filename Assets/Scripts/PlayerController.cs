using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Transform PlayerCam;
    public CharacterController Controller;
    public float MouseSensitivity = 200f;
    public float speed = 5f;
    float gravity = -9.81f;
    Vector3 velocity;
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

        float X = Input.GetAxis("Horizontal");
        float Z = Input.GetAxis("Vertical");

        Vector3 move = Vector3.Normalize(transform.right * X + transform.forward * Z);
        Controller.Move(move * speed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        Controller.Move(velocity * Time.deltaTime);
        
    }
}
