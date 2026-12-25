using UnityEngine;
using UnityEngine.EventSystems;

namespace SuqoorAlMaidan
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 2.2f, -5.5f);
        public float sensitivity = 3f;
        public float followSmooth = 12f;
        public float minPitch = -25f;
        public float maxPitch = 65f;
        private float yaw;
        private float pitch = 15f;

        private void Start() { LockCursor(); }

        private void LateUpdate()
        {
            if (!target) return;
            if (Input.GetKeyDown(KeyCode.Escape)) UnlockCursor();
            if (Input.GetMouseButtonDown(1)) LockCursor();
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                yaw += Input.GetAxis("Mouse X") * sensitivity;
                pitch -= Input.GetAxis("Mouse Y") * sensitivity;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }
            if (Application.isMobilePlatform)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId)) continue;
                    if (touch.phase == TouchPhase.Moved)
                    {
                        yaw += touch.deltaPosition.x * sensitivity * 0.08f;
                        pitch -= touch.deltaPosition.y * sensitivity * 0.08f;
                        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
                    }
                }
            }
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desired = target.position + rotation * offset;
            transform.position = Vector3.Lerp(transform.position, desired, followSmooth * Time.deltaTime);
            transform.rotation = Quaternion.LookRotation(target.position + Vector3.up * 1.2f - transform.position);
        }

        private void LockCursor() { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        private void UnlockCursor() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
    }
}
