using UnityEngine;
using System.Collections.Generic;

public class PlayerMovement : MonoBehaviour
{
    public float playerSpeed = 10f;
    public float momentumDamping = 5f;
    private CharacterController myCC;
    public Animator camAnim;
    private bool isWalking;

    private Vector3 inputVector;
    private Vector3 movementVector;
    private float gravity = -10f;



    void Start()
    {

        myCC = GetComponent<CharacterController>();

    }

    void Update()
    {

        GetInput();
        MovePlayer();

        camAnim.SetBool("isWalking", isWalking);

    }

    void GetInput()
    {
        // se estivermos segurando WASD, então teremos -1, 0, 1
        if (Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.D))
        {
            inputVector = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
            inputVector.Normalize();
            inputVector = transform.TransformDirection(inputVector);

            isWalking = true;

        }
        else
        {   // se não estivermos checando, o ultimo valor de inputVector fará um Lurp até zero
            // Lurp significa (Linear Interpolation) Interpolação Linear, ou seja, um valor que vai de A até B de forma suave(linear)
            inputVector = Vector3.Lerp(inputVector, Vector3.zero, momentumDamping * Time.deltaTime);

            isWalking = false;
        }

        movementVector = (inputVector * playerSpeed) + (Vector3.up * gravity);

    }

    void MovePlayer()
    {
        myCC.Move(movementVector * Time.deltaTime);
    }





}
