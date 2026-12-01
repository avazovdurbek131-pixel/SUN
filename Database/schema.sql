CREATE TABLE IF NOT EXISTS players (
    player_id VARCHAR(64) PRIMARY KEY,
    username VARCHAR(64) NOT NULL,
    level INT DEFAULT 1,
    xp INT DEFAULT 0,
    coins BIGINT DEFAULT 500,
    pvp_wins INT DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
CREATE TABLE IF NOT EXISTS world_block_deltas (
    world_id VARCHAR(64),
    bx INT NOT NULL, by INT NOT NULL, bz INT NOT NULL,
    block_id INT NOT NULL,
    PRIMARY KEY (world_id, bx, by, bz)
);
