const fs = require("fs");
const path = require("path");
class ServerWorld {
  constructor(seed = 20261201) {
    this.seed = seed;
    this.blockDeltas = new Map();
    this.backupFile = path.join(__dirname, "../../world_backup.json");
    if (fs.existsSync(this.backupFile)) {
      try {
        const raw = JSON.parse(fs.readFileSync(this.backupFile, "utf8"));
        if (raw.deltas) for (const [k, v] of Object.entries(raw.deltas)) this.blockDeltas.set(k, Number(v));
      } catch {}
    }
  }
  applyBlockUpdate(bx, by, bz, blockId) { this.blockDeltas.set(`${bx},${by},${bz}`, blockId); }
  getAllDeltas() {
    return Array.from(this.blockDeltas.entries()).map(([k, blockId]) => {
      const [bx, by, bz] = k.split(",").map(Number);
      return { bx, by, bz, blockId };
    });
  }
  saveBackup() {
    fs.writeFileSync(this.backupFile, JSON.stringify({ seed: this.seed, deltas: Object.fromEntries(this.blockDeltas) }, null, 2));
  }
}
module.exports = { ServerWorld };
