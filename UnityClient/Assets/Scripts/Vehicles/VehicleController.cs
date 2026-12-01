using UnityEngine;

namespace MinecraftUltimate.Vehicles
{
    public enum VehicleCategory { SportsCar, Motorcycle, Helicopter, JetAirplane, SpeedBoat, HighSpeedMaglevTrain }

    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour
    {
        public VehicleCategory Category = VehicleCategory.SportsCar;
        public float MaxSpeed = 45f, Acceleration = 22f, TurnSpeed = 65f;
        public bool IsOccupied { get; private set; }
        private Rigidbody _rb;
        private void Awake() => _rb = GetComponent<Rigidbody>();
        private void FixedUpdate()
        {
            if (!IsOccupied) return;
            _rb.AddForce(transform.forward * (Input.GetAxis("Vertical") * Acceleration), ForceMode.Acceleration);
            transform.Rotate(Vector3.up * (Input.GetAxis("Horizontal") * TurnSpeed * Time.fixedDeltaTime));
        }
    }
}
