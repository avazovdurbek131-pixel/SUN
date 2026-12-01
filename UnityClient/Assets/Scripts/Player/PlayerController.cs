using UnityEngine;
using MinecraftUltimate.Core;
using MinecraftUltimate.World;
using MinecraftUltimate.Inventory;

namespace MinecraftUltimate.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public float WalkSpeed = 6.5f, SprintSpeed = 11.0f, JumpForce = 8.2f, Gravity = -22f, MouseSensitivity = 2.2f;
        public int Level = 1, CurrentXP = 0, SkillPoints = 0;
        public float Health = 100f, MaxHealth = 100f;
        public Camera PlayerCamera;
        public InventorySystem Inventory;
        public float ReachDistance = 6.5f;

        private CharacterController _cc;
        private Vector3 _vel;
        private float _xRot;
        private bool _flying;

        private void Awake() => _cc = GetComponent<CharacterController>();

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsPaused) return;
            if (PlayerCamera != null)
            {
                _xRot = Mathf.Clamp(_xRot - Input.GetAxis("Mouse Y") * MouseSensitivity, -89f, 89f);
                PlayerCamera.transform.localRotation = Quaternion.Euler(_xRot, 0f, 0f);
                transform.Rotate(Vector3.up * (Input.GetAxis("Mouse X") * MouseSensitivity));
            }
            if (GameManager.Instance?.CurrentGameMode == GameMode.Creative && Input.GetKeyDown(KeyCode.F)) { _flying = !_flying; _vel.y = 0f; }
            float speed = Input.GetKey(KeyCode.LeftShift) ? SprintSpeed : WalkSpeed;
            Vector3 move = transform.right * Input.GetAxis("Horizontal") + transform.forward * Input.GetAxis("Vertical");
            _cc.Move(move * (speed * Time.deltaTime));
            if (_flying)
            {
                float fy = (Input.GetKey(KeyCode.Space) ? 1f : 0f) - (Input.GetKey(KeyCode.LeftControl) ? 1f : 0f);
                _cc.Move(Vector3.up * (fy * speed * Time.deltaTime));
            }
            else
            {
                if (_cc.isGrounded && _vel.y < 0) _vel.y = -2f;
                if (Input.GetButtonDown("Jump") && _cc.isGrounded) _vel.y = JumpForce;
                _vel.y += Gravity * Time.deltaTime;
                _cc.Move(_vel * Time.deltaTime);
            }
            if (Time.frameCount % 3 == 0) GameManager.Instance?.NetClient?.SendPlayerTransform(transform.position, transform.eulerAngles.y);
            if (PlayerCamera != null && Physics.Raycast(PlayerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), out RaycastHit hit, ReachDistance))
            {
                if (Input.GetMouseButtonDown(0)) GameManager.Instance?.WorldGen?.SetBlockWorld(Vector3Int.FloorToInt(hit.point - hit.normal * 0.1f), BlockType.Air);
                else if (Input.GetMouseButtonDown(1)) GameManager.Instance?.WorldGen?.SetBlockWorld(Vector3Int.FloorToInt(hit.point + hit.normal * 0.1f), Inventory != null ? Inventory.GetSelectedBlockType() : BlockType.ConcreteModern);
            }
        }
    }
}
