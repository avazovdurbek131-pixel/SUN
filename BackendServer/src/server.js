const http = require("http");
const fs = require("fs");
const path = require("path");
const { WebSocketServer } = require("ws");
const { AntiCheatSystem } = require("./security/AntiCheat");
const { ServerWorld } = require("./world/ServerWorld");
const { ArenaMatchmaker } = require("./network/Matchmaker");
const { getOrCreateProfile, getAllProfiles } = require("./database/db");

const PORT = process.env.PORT || 8080;
const antiCheat = new AntiCheatSystem();
const serverWorld = new ServerWorld(20261201);
const matchmaker = new ArenaMatchmaker();
const clients = new Map();

const server = http.createServer((req, res) => {
  res.setHeader("Access-Control-Allow-Origin", "*");
  if (req.url === "/api/status") {
    res.writeHead(200, { "Content-Type": "application/json" });
    res.end(JSON.stringify({ status: "ONLINE", onlinePlayers: clients.size, profiles: getAllProfiles() }));
    return;
  }
  const htmlPath = path.join(__dirname, "../../WebLauncher/index.html");
  if (fs.existsSync(htmlPath)) {
    res.writeHead(200, { "Content-Type": "text/html; charset=utf-8" });
    fs.createReadStream(htmlPath).pipe(res);
  } else {
    res.writeHead(200, { "Content-Type": "text/plain" });
    res.end("Minecraft Ultimate 3D Server Running");
  }
});

const wss = new WebSocketServer({ server });
const broadcast = (roomId, data, skipId = null) => {
  const msg = JSON.stringify(data);
  for (const [id, c] of clients.entries()) if (c.roomId === roomId && id !== skipId && c.ws.readyState === 1) c.ws.send(msg);
};
const sendTo = (id, data) => { const c = clients.get(id); if (c && c.ws.readyState === 1) c.ws.send(JSON.stringify(data)); };

wss.on("connection", (ws) => {
  let pid = null;
  ws.on("message", async (raw) => {
    let pkt; try { pkt = JSON.parse(raw.toString()); } catch { return; }
    if (pkt.type === "JOIN") {
      pid = pkt.playerId;
      const roomId = pkt.roomId || "global_world";
      const prof = await getOrCreateProfile(pid, pkt.username || "Player");
      clients.set(pid, { ws, playerId: pid, username: prof.username, roomId, x: 0, y: 14, z: 12, yaw: 0 });
      ws.send(JSON.stringify({ type: "WORLD_INIT", seed: serverWorld.seed, deltas: serverWorld.getAllDeltas() }));
      broadcast(roomId, { type: "CHAT", username: "SERVER", message: `${prof.username} o'yinga qo'shildi!` });
    } else if (pkt.type === "MOVE") {
      const c = clients.get(pkt.playerId); if (!c) return;
      if (!antiCheat.validateMove(pkt.playerId, pkt.x, pkt.y, pkt.z).valid) return;
      Object.assign(c, { x: pkt.x, y: pkt.y, z: pkt.z, yaw: pkt.yaw });
      broadcast(c.roomId, { ...pkt, username: c.username }, pkt.playerId);
    } else if (pkt.type === "BLOCK_UPDATE") {
      const c = clients.get(pkt.playerId); if (!c) return;
      if (!antiCheat.validateBlockEdit(pkt.playerId, pkt.bx, pkt.by, pkt.bz).valid) return;
      serverWorld.applyBlockUpdate(pkt.bx, pkt.by, pkt.bz, pkt.blockId);
      broadcast(c.roomId, pkt, pkt.playerId);
    } else if (pkt.type === "CHAT") {
      const c = clients.get(pkt.playerId);
      broadcast(c ? c.roomId : "global_world", { type: "CHAT", username: pkt.username, message: String(pkt.message || "").slice(0, 300) });
    } else if (pkt.type === "QUEUE_ARENA") {
      const c = clients.get(pkt.playerId);
      if (c) matchmaker.enqueuePlayer(pkt.mode || "1v1", c, sendTo);
    }
  });
  ws.on("close", () => {
    if (pid && clients.has(pid)) {
      const c = clients.get(pid);
      broadcast(c.roomId, { type: "PLAYER_LEFT", playerId: pid });
      clients.delete(pid); antiCheat.removePlayer(pid); matchmaker.removePlayer(pid);
    }
  });
});

setInterval(() => serverWorld.saveBackup(), 60000);
server.listen(PORT, () => console.log(`MINECRAFT ULTIMATE 3D SERVER: http://localhost:${PORT}`));
