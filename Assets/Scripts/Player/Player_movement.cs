using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] InputAction jump;   // space for jump
        [SerializeField] InputAction left;   // A
        [SerializeField] InputAction right;  // D
        [SerializeField] float fallMultiplier = 4.5f;
        [SerializeField] float jumpForce = 80f;
        [SerializeField] private float holdForce = 18f;
        [SerializeField] private float maxHoldTime = 0.5f;
        [SerializeField] float push = 45f;
        [SerializeField] float rotationSpeed = 850f;
        [SerializeField] float rollPush = 8f;     // how far/fast the cube moves per roll, tune this
        [SerializeField] int startDirection = 1;  // direction used if you jump before pressing A or D (-1 left, 1 right, 0 straight up)
        [SerializeField] Transform visual;

        Rigidbody rb;
        float airtimer;
        float holdTimer;
        bool isHoldingJump;
        bool jumpRequest;
        bool leftKey;
        bool rightKey;
        bool isGrounded;
        bool isleftWall;
        bool isrightWall;
        int jumpdirection;   // last registered direction, stays until A or D changes it
        float targetRotationX;

        // rolling
        int rollDirection;
        bool rollRequest;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();

            if (rb == null)
            {
                Debug.LogError("No rigidbody found!");
            }
            airtimer = 0f;
            jumpdirection = startDirection;

            if(visual == null)
            {
                Debug.LogWarning("No Visual assigned,rotating the root object instead");
                visual = transform;
            }
        }

        private void OnEnable()
        {
            jump.Enable();
            left.Enable();
            right.Enable();
        }

        private void OnDisable()
        {
            jump.Disable();
            left.Disable();
            right.Disable();
        }

        bool IsRotationFinished()
        {
            return Quaternion.Angle(visual.localRotation, Quaternion.Euler(targetRotationX, 0, 0)) < 1f;
        }

        void StartRoll(int dir)
        {
            targetRotationX += (dir == -1) ? 90f : -90f; // same rotation signs the jump uses
            rollDirection = dir;
            rollRequest = true;
        }

        private void Update()
        {
            if (jump.WasPressedThisFrame() && isGrounded)
            {
                jumpRequest = true;
            }
            if (jump.WasReleasedThisFrame())
            {
                isHoldingJump = false;
            }

            if (isGrounded)
            {
                // clear stale key presses so only the registered direction is used
                leftKey = false;
                rightKey = false;

                if (left.IsPressed() && !isleftWall)
                {
                    leftKey = true;
                    jumpdirection = -1;   // register direction
                    if (IsRotationFinished() && !jumpRequest) StartRoll(-1);
                }
                if (right.IsPressed() && !isrightWall)
                {
                    rightKey = true;
                    jumpdirection = 1;    // register direction
                    if (IsRotationFinished() && !jumpRequest) StartRoll(1);
                }
            }
            if(!isGrounded)
            { 
                jumpRequest = false;
                leftKey = false;
                rightKey = false;
            }


            visual.localRotation = Quaternion.RotateTowards(
                visual.localRotation,
                Quaternion.Euler(targetRotationX, 0, 0),
                rotationSpeed * Time.deltaTime);
        }

        private void FixedUpdate()
        {
            // rolling on the ground (A / D)
            if (rollRequest)
            {
                rollRequest = false;
                if (isGrounded)
                {
                    // left = +Z, right = -Z, matching the air push
                    Vector3 dir = new Vector3(0, 0, rollDirection == -1 ? 1 : -1);
                    rb.AddForce(dir * rollPush, ForceMode.Impulse);
                }
            }

            if (airtimer > 0)
            {
                airtimer -= Time.fixedDeltaTime;

                if (airtimer < 0)
                {
                    airtimer = 0;
                }
            }
            if (airtimer <= 0 && rb.linearVelocity.y < 0) // initiate heavy fall
            {
                rb.AddForce(Vector3.up * Physics.gravity.y * (fallMultiplier - 1), ForceMode.Acceleration);
            }

            if (jumpRequest && isGrounded)
            {
                jumpRequest = false; // key request reset
                isGrounded = false;
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

                isHoldingJump = true;
                holdTimer = maxHoldTime;

                // use the registered direction, even if A/D is not held right now
                if (jumpdirection == -1)
                {
                    targetRotationX += 90f;
                   
                    if (!isleftWall)
                    rb.AddForce(new Vector3(0, 0, 1) * push, ForceMode.Impulse);
                }
                else if (jumpdirection == 1)
                {
                    targetRotationX -= 90f;
                    
                    if (!isrightWall)
                    rb.AddForce(new Vector3(0, 0, -1) * push, ForceMode.Impulse);
                }
            }

            if (isHoldingJump)
            {
                if (jump.IsPressed() &&
                    holdTimer > 0f &&
                    rb.linearVelocity.y > 0f)
                {
                    rb.AddForce(Vector3.up * holdForce, ForceMode.Acceleration);
                    holdTimer -= Time.fixedDeltaTime;
                }

                if (holdTimer <= 0f || !jump.IsPressed())
                {
                    isHoldingJump = false;
                }
            }

            
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("ground"))
            {
                isGrounded = true;
            }
            if (collision.gameObject.CompareTag("left wall"))
            {
                isleftWall = true;
            }
            if (collision.gameObject.CompareTag("right wall"))
            {
                isrightWall = true;
            }
        }

        private void OnCollisionExit(Collision collision)
        {
            if (collision.gameObject.CompareTag("ground"))
            {
                isGrounded = false;
            }
            if (collision.gameObject.CompareTag("left wall"))
            {
                isleftWall = false;
            }
            if (collision.gameObject.CompareTag("right wall"))
            {
                isrightWall = false;
            }
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            Debug.Log("Jump is Pressed!");
        }
    }
}