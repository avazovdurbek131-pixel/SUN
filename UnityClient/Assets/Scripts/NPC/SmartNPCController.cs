using UnityEngine;
using MinecraftUltimate.Core;
using MinecraftUltimate.World;

namespace MinecraftUltimate.NPC
{
    public class SmartNPCController : MonoBehaviour
    {
        public string NPCName = "Architect Marcus";
        private float _timer = 20f;
        private Vector3Int _origin;
        private void Start() => _origin = Vector3Int.FloorToInt(transform.position);
        private void Update()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                _timer = 25f;
                Vector3Int p = _origin + new Vector3Int(Random.Range(-5, 6), 0, Random.Range(-5, 6));
                GameManager.Instance?.WorldGen?.SetBlockWorld(p, BlockType.ConcreteModern);
            }
        }
    }
}
