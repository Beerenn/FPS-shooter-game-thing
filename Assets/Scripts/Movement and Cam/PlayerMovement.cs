using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Debugging")]
    [SerializeField] private Vector3 PlayerVel;
    [SerializeField] private float PlayerSpeed;

    [Header("Player Speed")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float maxSpeedOffsetAir = 2f;
    private float moveSpeed;

    
    [Header("Jumping")]
    [SerializeField] private float jumpForce = 4f;
    [SerializeField] private float jumpCooldown = .3f;
    [SerializeField] private float airMovementMult = 0.45f;
    private bool readyToJump = true;

    [Header("Crouching and Sliding")]
    [SerializeField] private float crouchSpeed = 3;
    private float standingHeight;
    [SerializeField] private float crouchingHeight = 0.5f;    

    [Header("Ground and Slope Check")]
    [SerializeField] private float groundDrag = 1f;
    [SerializeField] private LayerMask WhatIsGround;
    [SerializeField] private float maxSlopeAngle = 40f;
    private bool isGrounded; 
    private float slopeAngle;
    private RaycastHit hit;

    [Header("Sphere Casts")]
    [SerializeField] private float radius = 0.4f;
    [SerializeField] private float distanceToGround = 1.2f;
    [SerializeField] private float distanceToUncrouch = .55f;
    [SerializeField] private LayerMask whatIsNotPlayer;

    [Header("Stair Handling")]
    [SerializeField] private Transform lowerRayOrigin;
    [SerializeField] private float stepHeight = 0.3f;
    [SerializeField] private float stepSmooth = 0.1f;
    [SerializeField] private float rayLenght = 0.2f;
    [SerializeField] private float rayLenghtOffsetUpper = 0.2f;


    // Input Management
    private PlayerInput input;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private InputAction crouchAction;
    private Vector3 moveVector;

    // Reference rigidbody
    private Rigidbody rb;

    // Player Movement States
    public MovementState state;
    public enum MovementState
    {
        crouching,
        sprinting, 
        walking, 
        air
    }

    [Header("Stuck On Walls Fix")]
    [SerializeField] private PhysicsMaterial playerPhysMat;
    private float slipInit;

    void changeSlip(bool slippery)
    {
        if (slippery)
        {    
            playerPhysMat.dynamicFriction = 0f;
            playerPhysMat.staticFriction = 0f;        
        }
        else
        {
            playerPhysMat.dynamicFriction = slipInit;
            playerPhysMat.staticFriction = slipInit;
        }
    }

    void Start()
    {
        // Save initial slip
        slipInit = 1f;

        // Get Components
        rb = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInput>();

        // Get starting height
        standingHeight = transform.localScale.y;

        // Get input actions
        moveAction = input.actions["Move"];
        jumpAction = input.actions["Jump"];
        sprintAction = input.actions["Sprint"];
        crouchAction = input.actions["Crouch"];
    }

    void Update()
    {
        ControlSpeed();
        CheckGrounded();

        UpdateState();

        ForceFall();

        PlayerVel = rb.linearVelocity;

        // Detect jump input
        if (jumpAction.ReadValue<float>() > 0 && isGrounded && readyToJump)
        {
            readyToJump = false;
            
            Jump();

            // Jump reset with cooldown to allow key holding
            Invoke(nameof(JumpReset), jumpCooldown);
        }
    }
    void FixedUpdate()
    {
        MovePlayer();

        // Change drag if player is in air vs on ground
        if (isGrounded) {rb.linearDamping = groundDrag;} else {rb.linearDamping=1f;}

        ForceFall();

        StairClimb();
    }

    private void MovePlayer()
    {
        // Get 2d direction from player input
        Vector2 moveInputVector = Vector2.Normalize(moveAction.ReadValue<Vector2>());
        moveVector = new Vector3(moveInputVector.x, 0, moveInputVector.y);
 
        // Turn vector 2D into 3D flat movement
        Vector3 moveDirection = transform.right * moveVector.x + transform.forward * moveVector.z;

        // Check if player is standing on a slope
        if (isOnSlope())
        {
            // Addforce in angle of slope
            rb.AddForce(moveSpeed * SlopeMovementVector3D(moveDirection).normalized * 10f, ForceMode.Force);
        }
        // Check if player is in the air
        else if (!isGrounded)
        {
            // Reduce player movement
            rb.AddForce(moveSpeed * airMovementMult * moveDirection.normalized * 10f, ForceMode.Force);
        }
        // If player is on ground and not on slope
        else
        {
            // Move normally
            rb.AddForce(moveSpeed * moveDirection.normalized * 10f, ForceMode.Force);
        }
    }

    private void CheckGrounded()
    {
        // Shoot a sphere downwards to check if player is standing on ground
        isGrounded = Physics.SphereCast(transform.position, radius, -transform.up, out hit, distanceToGround, WhatIsGround);
    }

    private bool CanStand()
    {
        if(state != MovementState.crouching)
        {
            return true;
        }

        return !Physics.SphereCast(transform.position, radius, transform.up, out _, distanceToUncrouch, whatIsNotPlayer);
    }

    private void ControlSpeed()
    {
        // Turn velocity into a x, z Vector (Ignore vertical movement)
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (state == MovementState.air)
        {
            // Turn velocity into a x, z Vector (Ignore vertical movement)
            PlayerSpeed = Mathf.Round(flatVel.magnitude);
            // Check whether player is going over max speed
            if (flatVel.magnitude > moveSpeed)
            {
                // Limit speed to max speed
                Vector3 limitedVel = flatVel.normalized * (moveSpeed + maxSpeedOffsetAir);
                rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
            }

            return;
        }

        PlayerSpeed = Mathf.Round(flatVel.magnitude);

        // Check whether player is going over max speed
        if (flatVel.magnitude > moveSpeed)
        {
            // Limit speed to max speed
            Vector3 limitedVel = flatVel.normalized * (moveSpeed);
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }

    private void Jump()
    {
        // Reset player Y velocity, to make jumping more consistent
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        // Addforce upwards in a burst, making the jump
        rb.AddForce(Vector3.up * jumpForce,  ForceMode.Impulse);
    }

    private void JumpReset()
    {
        // Allows player to jump again
        readyToJump = true;
    }

    private bool isOnSlope()
    {
        // Shoot a Ray downwards to check if player is on something
        if (isGrounded)
        {
            slopeAngle = Vector3.Angle(hit.normal, Vector3.up);

            // Return False if the ground is flat
            if (slopeAngle == 0) {return false;} 

            // Return if the slope is in the climbable range
            return slopeAngle <= maxSlopeAngle;
        }
        // If the player is in the air, return false
        else {return false;}
    }

    private Vector3 SlopeMovementVector3D(Vector3 toAdjust)
    {
        // Project movement to the slope normal
        return Vector3.ProjectOnPlane(toAdjust.normalized, hit.normal);
    }

    private void UpdateState()
    {
        // Remember previous state
        MovementState initialState = state;

        if (!CanStand())
        {
            state = MovementState.crouching;
        }

        // If the player is on the ground and holding the sprint key
        else if (isGrounded && sprintAction.ReadValue<float>() != 0)
        {
            state = MovementState.sprinting;

            moveSpeed = sprintSpeed;
        }

        // Check if player is holding crouch
        else if (crouchAction.ReadValue<float>() != 0)
        {
            state = MovementState.crouching;

            moveSpeed = crouchSpeed;

            // If player was not alrd crouching, set size to crouch size
            if (initialState != MovementState.crouching)
            {
                transform.localScale = new Vector3(transform.localScale.x, crouchingHeight, transform.localScale.z);
                rb.AddForce(-transform.up * 5f, ForceMode.Impulse);
            }
        }
        // if not crouching or running, walking
        else if (isGrounded)
        {
            state = MovementState.walking;

            moveSpeed = walkSpeed;
        }
        // If not on ground, then we are in air
        else
        {            
            state = MovementState.air;
        }

        // If stopped crouching, set height back to normal
        if (state != MovementState.crouching && initialState == MovementState.crouching)
        {
            // Stand
            transform.localScale = new Vector3(transform.localScale.x, standingHeight, transform.localScale.z);
        }
    }

    void ForceFall()
    {
        if (state == MovementState.air)
        {
            changeSlip(true);
        }
        else
        {
            changeSlip(false);
        }
    }

    private void StairClimb()
    {
        Vector3 moveDirection = transform.right * moveVector.x + transform.forward * moveVector.z;
        RaycastHit stairHit;
        if (Physics.Raycast(lowerRayOrigin.position, moveDirection.normalized, out stairHit, rayLenght, whatIsNotPlayer) && state != MovementState.air)
        {
            Debug.DrawLine(lowerRayOrigin.position, stairHit.point);

            if (!Physics.Raycast(lowerRayOrigin.position + new Vector3(0f, stepHeight, 0f),
                moveDirection.normalized, out _, 
                rayLenghtOffsetUpper + 0.1f, whatIsNotPlayer) && 
                Vector3.Angle(stairHit.normal, Vector3.up) == 90)
            {
                rb.MovePosition(rb.position - new Vector3(0f, -stepSmooth, 0f));
                rb.AddForce(moveDirection.normalized*20f);
            }
        }
    }
}
