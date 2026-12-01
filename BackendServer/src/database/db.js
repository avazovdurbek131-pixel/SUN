const memoryProfiles = new Map();
async function getOrCreateProfile(playerId, username) {
  if (!memoryProfiles.has(playerId)) memoryProfiles.set(playerId, { player_id: playerId, username, level: 1, xp: 0, coins: 500, online: true });
  return memoryProfiles.get(playerId);
}
function getAllProfiles() { return Array.from(memoryProfiles.values()); }
module.exports = { getOrCreateProfile, getAllProfiles };
