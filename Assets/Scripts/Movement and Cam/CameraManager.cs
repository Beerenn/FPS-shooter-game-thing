using UnityEngine;
using UnityEngine.InputSystem;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private PlayerInput input;
    [SerializeField] private Transform player;

    [Range(0.0f,1.0f)]
    [SerializeField] private float sens = 0.5f;
    
    private InputAction lookAction;
    private float rotationAngleY;
    private float rotationAngleX;
    private bool lookingAtPlayer = true;

    void Start()
    {
        lookAction = input.actions["Look"];
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update()
    {
        rotationAngleY += lookAction.ReadValue<Vector2>().x * sens * 0.1f;
        rotationAngleX += -lookAction.ReadValue<Vector2>().y * sens * 0.1f;
    }
    void FixedUpdate()
    {
        if (lookingAtPlayer) {FirstPersonBehavior();}
    }
    void FirstPersonBehavior()
    {
        transform.position = player.position + new Vector3(0, 0.6f, 0);
        Quaternion rotation = Quaternion.Euler(0f, rotationAngleY, 0f);
        rotationAngleX = Mathf.Clamp(rotationAngleX, -90f, 90f);
        Quaternion camRotation = Quaternion.Euler(rotationAngleX, rotationAngleY, 0f);
        player.rotation = rotation;
        transform.rotation = camRotation;
    }
}
