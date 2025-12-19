using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("移動の速さ"),SerializeField]float speed = 20;
    [Header("視点移動の速さ"), SerializeField] float Lookspeed = 20;
    CharacterController chara;
    Vector2  inputMove;
    Vector2 inputLook;

    float verticalVelocity;

    [Header("重力加速度"), SerializeField]
    private float gravity = 15;
    [Header("ジャンプする速さ"), SerializeField]
    private float jumpSpeed = 7;
    public void OnMove(InputAction.CallbackContext context)
    {
        inputMove = context.ReadValue<Vector2>();
        //Debug.Log(inputMove);
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed == true) return;

        if (chara.isGrounded == false) return;
        verticalVelocity = jumpSpeed;
        Debug.Log("Jump"!);
    }
    public void OnLook(InputAction.CallbackContext context)
    {
        inputLook = context.ReadValue<Vector2>();
        Debug.Log(inputLook);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        chara = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 movedir = new Vector3(inputMove.x * speed,
            verticalVelocity,
            inputMove.y * speed);

        movedir = transform.TransformDirection(movedir);
        //movedir *= speed;
        chara.Move(movedir *= Time.deltaTime);

        if (chara.isGrounded == false)
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }
        else
        {
            verticalVelocity = -0.1f;
        }

        float yaw = inputLook.x * Lookspeed;
        transform.Rotate(0, yaw, 0);
    }
}
