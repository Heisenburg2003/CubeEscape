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
        [SerializeField] private float holdSideForce = 9f;   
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

        // contact flags, rebuilt every physics step from what the cube is actually touching
        bool groundedThisStep;
        bool leftWallThisStep;
        bool rightWallThisStep;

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
            else
            {
                rb.sleepThreshold = 0f; // never sleep, so collision events keep arriving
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
            isGrounded = groundedThisStep && rb.linearVelocity.y < 0.5f;
            isleftWall = leftWallThisStep;
            isrightWall = rightWallThisStep;
            groundedThisStep = false;
            leftWallThisStep = false;
            rightWallThisStep = false;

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
                    Vector3 boost = Vector3.up * holdForce;

                    if (jumpdirection == -1 && !isleftWall)
                    rb.AddForce(new Vector3(0, 0, 1) * holdSideForce);
                    else if (jumpdirection == 1 && !isrightWall)
                    rb.AddForce(new Vector3(0, 0, -1) * holdSideForce);

                    rb.AddForce(boost, ForceMode.Acceleration);
                    holdTimer -= Time.fixedDeltaTime;
                }

                if (holdTimer <= 0f || !jump.IsPressed())
                {
                    isHoldingJump = false;
                }
            }

            
        }

        private void OnCollisionEnter(Collision collision) { CheckContacts(collision); }
        private void OnCollisionStay(Collision collision)  { CheckContacts(collision); }
        
        private void CheckContacts(Collision collision)
        {
            for (int i = 0; i < collision.contactCount; i++)
            {
                Vector3 n = collision.GetContact(i).normal;
                
                if (n.y > 0.5f)       groundedThisStep = true;   // something under you
                else if (n.z < -0.5f) leftWallThisStep = true;   // something on the left (+Z) side
                else if (n.z > 0.5f)  rightWallThisStep = true;  // something on the right (-Z) side
            }
        }



        private void OnJump(InputAction.CallbackContext context)
        {
            Debug.Log("Jump is Pressed!");
        }
    }
}