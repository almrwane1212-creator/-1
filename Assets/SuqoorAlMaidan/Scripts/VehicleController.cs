using UnityEngine;

namespace SuqoorAlMaidan
{
    public class VehicleController : MonoBehaviour
    {
        public float driveSpeed = 8f;
        public float turnSpeed = 75f;
        public bool IsOccupied { get; private set; }
        private GameObject driver;
        private PlayerController playerController;
        private CharacterController characterController;
        private ThirdPersonCamera cameraFollow;

        private void Awake()
        {
            driveSpeed = Mathf.Max(0f, driveSpeed);
            turnSpeed = Mathf.Max(0f, turnSpeed);
        }

        private void Update()
        {
            if (!IsOccupied) return;
            float forward = Mathf.Abs(MobileInputBridge.Vertical) > 0.01f ? MobileInputBridge.Vertical : Input.GetAxis("Vertical");
            float turn = Mathf.Abs(MobileInputBridge.Horizontal) > 0.01f ? MobileInputBridge.Horizontal : Input.GetAxis("Horizontal");
            forward = Mathf.Clamp(forward, -1f, 1f);
            turn = Mathf.Clamp(turn, -1f, 1f);
            transform.position += transform.forward * forward * driveSpeed * Time.deltaTime;
            transform.Rotate(0f, turn * turnSpeed * Time.deltaTime, 0f);
            if (Input.GetKeyDown(KeyCode.E) || VehicleInput.ConsumeEnter()) ExitVehicle();
        }

        public void EnterVehicle(GameObject player)
        {
            if (IsOccupied || !player) return;
            driver = player; IsOccupied = true;
            playerController = player.GetComponent<PlayerController>();
            characterController = player.GetComponent<CharacterController>();
            if (playerController) playerController.enabled = false;
            if (characterController) characterController.enabled = false;
            player.transform.SetParent(transform); player.transform.localPosition = new Vector3(0f, 0.8f, 0f);
            Renderer[] renderers = player.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in renderers) renderer.enabled = false;
            Camera camera = Camera.main;
            if (camera) { cameraFollow = camera.GetComponent<ThirdPersonCamera>(); if (cameraFollow) cameraFollow.target = transform; }
        }

        public void ExitVehicle()
        {
            if (!IsOccupied || !driver) return;
            VehicleInput.Reset();
            playerController = driver.GetComponent<PlayerController>(); characterController = driver.GetComponent<CharacterController>();
            driver.transform.SetParent(null); driver.transform.position = transform.position + transform.right * 2f + Vector3.up;
            Renderer[] renderers = driver.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in renderers) renderer.enabled = true;
            if (characterController) characterController.enabled = true;
            if (playerController) playerController.enabled = true;
            if (cameraFollow) cameraFollow.target = driver.transform;
            driver = null; IsOccupied = false;
        }
    }
}
