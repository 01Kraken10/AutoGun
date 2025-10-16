using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public Transform playerBody; // Игрок, к которому прикреплена камера
    public float mouseSensitivity = 100f;
    public float verticalLimit = 90f;

    private float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Скрыть и зафиксировать курсор
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -verticalLimit, verticalLimit);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f); // Вращение камеры вверх-вниз
        playerBody.Rotate(Vector3.up * mouseX); // Вращение игрока влево-вправо
    }
}