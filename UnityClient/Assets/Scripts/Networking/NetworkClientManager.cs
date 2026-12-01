using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using MinecraftUltimate.Core;
using MinecraftUltimate.World;

namespace MinecraftUltimate.Networking
{
    [Serializable]
    public class NetPacket { public string type, playerId, username, mode, roomId, message; public float x, y, z, yaw; public int bx, by, bz; public ushort blockId; }

    public class NetworkClientManager : MonoBehaviour
    {
        public string PlayerId;
        public string Username = "Durbek_Pro";
        public bool IsConnected { get; private set; }
        private ClientWebSocket _ws;
        private CancellationTokenSource _cts;
        private readonly ConcurrentQueue<NetPacket> _queue = new ConcurrentQueue<NetPacket>();
        private readonly Dictionary<string, GameObject> _remotes = new Dictionary<string, GameObject>();

        private void Awake() => PlayerId = "player_" + Guid.NewGuid().ToString("N").Substring(0, 8);

        public async void ConnectToServer(string uriString, string mode = "Multiplayer", string roomId = "global_world")
        {
            try
            {
                _cts = new CancellationTokenSource();
                _ws = new ClientWebSocket();
                await _ws.ConnectAsync(new Uri(uriString), _cts.Token);
                IsConnected = true;
                SendPacket(new NetPacket { type = "JOIN", playerId = PlayerId, username = Username, mode = mode, roomId = roomId });
                _ = ReceiveLoopAsync();
            }
            catch (Exception ex) { Debug.LogWarning($"MP Connect note: {ex.Message}"); }
        }

        public void SendPlayerTransform(Vector3 pos, float yaw) { if (IsConnected) SendPacket(new NetPacket { type = "MOVE", playerId = PlayerId, x = pos.x, y = pos.y, z = pos.z, yaw = yaw }); }
        public void SendBlockUpdate(Vector3Int p, ushort id) { if (IsConnected) SendPacket(new NetPacket { type = "BLOCK_UPDATE", playerId = PlayerId, bx = p.x, by = p.y, bz = p.z, blockId = id }); }

        private async void SendPacket(NetPacket pkt)
        {
            if (_ws == null || _ws.State != WebSocketState.Open) return;
            byte[] bytes = Encoding.UTF8.GetBytes(JsonUtility.ToJson(pkt));
            await _ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, _cts.Token);
        }

        private async Task ReceiveLoopAsync()
        {
            byte[] buf = new byte[4096];
            while (_ws != null && _ws.State == WebSocketState.Open)
            {
                var res = await _ws.ReceiveAsync(new ArraySegment<byte>(buf), _cts.Token);
                if (res.MessageType == WebSocketMessageType.Close) break;
                NetPacket pkt = JsonUtility.FromJson<NetPacket>(Encoding.UTF8.GetString(buf, 0, res.Count));
                if (pkt != null) _queue.Enqueue(pkt);
            }
            IsConnected = false;
        }

        private void Update()
        {
            while (_queue.TryDequeue(out NetPacket pkt))
            {
                if (pkt.playerId == PlayerId && pkt.type != "CHAT") continue;
                if (pkt.type == "MOVE")
                {
                    if (!_remotes.TryGetValue(pkt.playerId, out GameObject av)) { av = GameObject.CreatePrimitive(PrimitiveType.Capsule); _remotes[pkt.playerId] = av; }
                    av.transform.position = new Vector3(pkt.x, pkt.y, pkt.z);
                    av.transform.rotation = Quaternion.Euler(0, pkt.yaw, 0);
                }
                else if (pkt.type == "BLOCK_UPDATE")
                    GameManager.Instance?.WorldGen?.SetBlockWorld(new Vector3Int(pkt.bx, pkt.by, pkt.bz), (BlockType)pkt.blockId, false);
            }
        }
    }
}
