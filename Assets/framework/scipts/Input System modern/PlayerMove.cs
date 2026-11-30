using UnityEngine;
using Modern;

namespace Demo{

[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour
{
    const string AXIS_HORIZONTAL = "Horizontal";
    const string AXIS_VERTICAL = "Vertical";

    [Header("Movement Settings")]
    public float moveSpeed = 4f;
    public float rotationSpeed = 10f;
    public float gravity = -9.81f;

    private CharacterController controller;
    private float verticalVelocity;

    void Awake(){
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float h = InputManager.GetAxis(AXIS_HORIZONTAL);
        float v = InputManager.GetAxis(AXIS_VERTICAL);

        MoveAndRotate(h, v);
    }

    void MoveAndRotate(float h, float v)
    {
        // 1. Obtener dirección de movimiento en base a los ejes de entrada
        // 2. Si hay input, orientar suavemente el personaje hacia esa dirección
        // 3. Dirección de movimiento en el mundo
        // 4. Aplicar gravedad para mantenerlo pegado al suelo
        // 5. Mover el CharacterController

        Vector3 inputDirection = new Vector3(h, 0f, v).normalized;
        
        if (inputDirection.magnitude >= 0.1f){
            Quaternion targetRotation = Quaternion.LookRotation(inputDirection);
            transform.rotation = Quaternion.Slerp
            (transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        Vector3 moveDirection = inputDirection * moveSpeed;

        
        if (controller.isGrounded && verticalVelocity < 0){
            verticalVelocity = -2f;
        }
        else{
            verticalVelocity += gravity * Time.deltaTime;
        }
        moveDirection.y = verticalVelocity;
        controller.Move(moveDirection * Time.deltaTime);
        }
    }
}
