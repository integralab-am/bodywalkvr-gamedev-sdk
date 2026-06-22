using UnityEngine;

namespace BodyWalkVR.Integration
{
    /// <summary>
    /// Example script showing how to map BodyWalkOSCReceiver values to a standard Unity CharacterController.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class BodyWalkCharacterController : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The receiver script attached to this or another GameObject")]
        public BodyWalkOSCReceiver oscReceiver;
        
        [Tooltip("The camera or transform used to determine forward direction")]
        public Transform headTransform;

        [Header("Movement Settings")]
        public float walkSpeed = 3.0f;
        public float jumpForce = 5.0f;
        public float gravity = -9.81f;

        private CharacterController controller;
        private Vector3 velocity;
        private bool wasJumping;

        private void Start()
        {
            controller = GetComponent<CharacterController>();

            if (oscReceiver == null)
            {
                oscReceiver = FindObjectOfType<BodyWalkOSCReceiver>();
                if (oscReceiver == null)
                {
                    Debug.LogError("[BodyWalkVR] No BodyWalkOSCReceiver found in the scene! Movement will not work.");
                }
            }
            
            if (headTransform == null)
            {
                headTransform = Camera.main != null ? Camera.main.transform : transform;
            }
        }

        private void Update()
        {
            if (oscReceiver == null) return;

            // 1. Read Inputs from OSC
            float v = oscReceiver.Vertical;
            float h = oscReceiver.Horizontal;
            bool isJumping = oscReceiver.Jump;

            // 2. Calculate Direction relative to Head
            Vector3 forward = headTransform.forward;
            Vector3 right = headTransform.right;
            
            // Keep movement on the horizontal plane
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 moveDirection = (forward * v) + (right * h);

            // 3. Apply Movement
            controller.Move(moveDirection * walkSpeed * Time.deltaTime);

            // 4. Handle Jumping and Gravity
            if (controller.isGrounded)
            {
                if (velocity.y < 0)
                {
                    velocity.y = -2f; // Slight downward force to keep grounded
                }

                // Trigger jump on rising edge
                if (isJumping && !wasJumping)
                {
                    velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
                }
            }

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);

            wasJumping = isJumping;
        }
    }
}
