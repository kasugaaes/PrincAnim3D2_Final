using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]

public class FPSController : MonoBehaviour
{
    [Header("Game Objects")]
    CharacterController PlayerCtrl;
    public Camera PlayerCam;

    [Header("Player Parameters")]
    public bool canMove;
    Vector3 updatePos = Vector3.zero;
    public float playerSpd;
    public float gravity;

    [Header("Camera Settings")]
    float rotationX = 0.0f;
    float rotationXLimit = 45.0f;
    float camSensitivity = 2.5f;

    // Start is called before the first frame update
    void Start()
    {
        PlayerCtrl = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        // Player movement
        Vector3 playerForward = transform.TransformDirection(Vector3.forward);
        Vector3 playerRight = transform.TransformDirection(Vector3.right);

        float playerVeloX = canMove ? playerSpd * Input.GetAxis("Vertical") : 0.0f;
        float playerVeloZ = canMove ? playerSpd * Input.GetAxis("Horizontal") : 0.0f;

        float updateYPos = updatePos.y;
        updatePos = (playerVeloX * playerForward) + (playerVeloZ * playerRight);

        if (!PlayerCtrl.isGrounded)
        {
            updatePos.y -= gravity * Time.deltaTime;
        }

        if (canMove)
        {
            rotationX += -Input.GetAxis("Mouse Y") * camSensitivity;
            rotationX = Mathf.Clamp(rotationX, -rotationXLimit, rotationXLimit);

            PlayerCam.transform.localRotation = Quaternion.Euler(rotationX, 0.0f, 0.0f);
            transform.rotation *= Quaternion.Euler(0.0f, (Input.GetAxis("Mouse X") * camSensitivity), 0.0f);

            PlayerCtrl.Move(updatePos * Time.deltaTime);
        }
    }
}
