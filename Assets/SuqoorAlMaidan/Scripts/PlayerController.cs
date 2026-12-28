using UnityEngine;

namespace SuqoorAlMaidan
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public float walkSpeed = 4f;
        public float sprintSpeed = 7f;
        public float jumpHeight = 1.4f;
        public float gravity = -20f;
        public Transform cameraTransform;

        private CharacterController controller;
        private Vector3 verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            walkSpeed = Mathf.Max(0f, walkSpeed);
            sprintSpeed = Mathf.Max(walkSpeed, sprintSpeed);
            jumpHeight = Mathf.Max(0f, jumpHeight);
            gravity = Mathf.Min(-0.01f, gravity);
        }

        private void Update()
        {
            float x = Mathf.Abs(MobileInputBridge.Horizontal) > 0.01f ? MobileInputBridge.Horizontal : Input.GetAxis("Horizontal");
            float z = Mathf.Abs(MobileInputBridge.Vertical) > 0.01f ? MobileInputBridge.Vertical : Input.GetAxis("Vertical");
            Vector3 input = new Vector3(x, 0f, z);
            input = Vector3.ClampMagnitude(input, 1f);

            Vector3 forward = cameraTransform ? cameraTransform.forward : Vector3.forward;
            Vector3 right = cameraTransform ? cameraTransform.right : Vector3.right;
            forward.y = 0f; right.y = 0f;
            forward.Normalize(); right.Normalize();
            Vector3 move = (forward * input.z + right * input.x);
            float speed = (Input.GetKey(KeyCode.LeftShift) || MobileInputBridge.Sprint) ? sprintSpeed : walkSpeed;
            controller.Move(move * speed * Time.deltaTime);

            if (move.sqrMagnitude > 0.01f)
                transform.forward = Vector3.Slerp(transform.forward, move.normalized, 12f * Time.deltaTime);

            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            if ((Input.GetButtonDown("Jump") || MobileInputBridge.ConsumeJump()) && controller.isGrounded)
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);
        }
    }
}
