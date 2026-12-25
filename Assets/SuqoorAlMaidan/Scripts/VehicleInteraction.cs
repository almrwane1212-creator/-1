using UnityEngine;

namespace SuqoorAlMaidan
{
    public class VehicleInteraction : MonoBehaviour
    {
        public float interactionDistance = 3.5f;
        private void Update()
        {
            if (GetComponentInParent<VehicleController>()) return;
            if (!Input.GetKeyDown(KeyCode.E) && !VehicleInput.ConsumeEnter()) return;
            VehicleController[] vehicles = FindObjectsOfType<VehicleController>();
            VehicleController closest = null; float distance = interactionDistance;
            foreach (VehicleController vehicle in vehicles)
            {
                if (vehicle.IsOccupied) continue;
                float current = Vector3.Distance(transform.position, vehicle.transform.position);
                if (current < distance) { distance = current; closest = vehicle; }
            }
            if (closest) closest.EnterVehicle(gameObject);
        }
    }
}
