class AntiCheatSystem {
  constructor() { this.playerStates = new Map(); }
  validateMove(playerId, x, y, z) {
    const now = Date.now();
    const prev = this.playerStates.get(playerId);
    if (!prev) { this.playerStates.set(playerId, { x, y, z, lastMoveAt: now }); return { valid: true }; }
    const dt = Math.max((now - prev.lastMoveAt) / 1000, 0.016);
    const dist = Math.hypot(x - prev.x, y - prev.y, z - prev.z);
    if (dist / dt > 28 && dist > 12) return { valid: false, reason: "Speed/Teleport anomaly blocked" };
    Object.assign(prev, { x, y, z, lastMoveAt: now });
    return { valid: true };
  }
  validateBlockEdit(playerId, bx, by, bz) {
    const s = this.playerStates.get(playerId);
    if (!s) return { valid: true };
    return Math.hypot(bx - s.x, by - s.y, bz - s.z) <= 9 ? { valid: true } : { valid: false, reason: "Reach hack blocked" };
  }
  removePlayer(playerId) { this.playerStates.delete(playerId); }
}
module.exports = { AntiCheatSystem };
