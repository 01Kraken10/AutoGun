using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f, effectRate;
    float saveSpeed;
    public float sprintSpeed = 8f;
    public float gravity = 9.81f;
    public float jumpHeight = 2f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    public ParticleSystem sprintEffect;
    void Start()
    {
        saveSpeed = speed;
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Проверка, на земле ли игрок
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Спринт
        if (Input.GetKey(KeyCode.LeftShift))
        {
            var emission = sprintEffect.emission;
            emission.rateOverTime = new ParticleSystem.MinMaxCurve(Mathf.Lerp(sprintEffect.emission.rateOverTime.constant, effectRate, Time.deltaTime * 5f));
            speed = sprintSpeed;
        }
        else
        {
            var emission = sprintEffect.emission;
            emission.rateOverTime = new ParticleSystem.MinMaxCurve(Mathf.Lerp(sprintEffect.emission.rateOverTime.constant, 0, Time.deltaTime * 8f));
            speed = saveSpeed;
        }

        // Получаем ввод
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);

        // Прыжок
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * 2f * gravity);
        }

        // Применяем гравитацию
        velocity.y -= gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
