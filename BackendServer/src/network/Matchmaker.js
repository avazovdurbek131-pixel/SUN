class ArenaMatchmaker {
  constructor() { this.queues = { "1v1": [], "2v2": [], "4v4": [] }; }
  enqueuePlayer(queueType, client, notify) {
    const needed = queueType === "1v1" ? 2 : queueType === "2v2" ? 4 : 8;
    const q = this.queues[queueType];
    if (!q) return;
    if (!q.find(p => p.playerId === client.playerId)) q.push(client);
    if (q.length >= needed) {
      const players = q.splice(0, needed);
      const roomId = `arena_${queueType}_${Date.now()}`;
      players.forEach((p, i) => notify(p.playerId, {
        type: "MATCH_FOUND", roomId, mode: queueType,
        message: `Match found! Team: ${i % 2 === 0 ? "BLUE" : "RED"}`,
        x: i % 2 === 0 ? -20 : 20, y: 15, z: 0
      }));
    } else {
      notify(client.playerId, { type: "CHAT", username: "ARENA", message: `Queue ${queueType}: ${q.length}/${needed}` });
    }
  }
  removePlayer(id) { for (const q of Object.values(this.queues)) { const i = q.findIndex(p => p.playerId === id); if (i !== -1) q.splice(i, 1); } }
}
module.exports = { ArenaMatchmaker };
