using System.Collections.Generic;
using UnityEngine;
using MinecraftUltimate.Core;

namespace MinecraftUltimate.World
{
    public class WorldGenerator : MonoBehaviour
    {
        public const int ChunkWidth = 16;
        public const int ChunkHeight = 128;
        public int RenderDistance = 12;
        public Material ChunkAtlasMaterial;
        public GameObject ZombiePrefab;

        private int _seed;
        private readonly Dictionary<Vector2Int, ChunkData> _chunks = new Dictionary<Vector2Int, ChunkData>();
        private readonly Dictionary<Vector2Int, GameObject> _chunkObjects = new Dictionary<Vector2Int, GameObject>();
        private Transform _playerTransform;

        public void InitializeWorld(int seed, GameMode mode)
        {
            _seed = seed;
            foreach (var kv in _chunkObjects) if (kv.Value != null) Destroy(kv.Value);
            _chunkObjects.Clear();
            _chunks.Clear();
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _playerTransform = playerObj.transform;
            UpdateVisibleChunks(Vector3.zero);
        }

        private void Update()
        {
            if (_playerTransform != null) UpdateVisibleChunks(_playerTransform.position);
        }

        public void UpdateVisibleChunks(Vector3 viewerPosition)
        {
            int cx = Mathf.FloorToInt(viewerPosition.x / ChunkWidth);
            int cz = Mathf.FloorToInt(viewerPosition.z / ChunkWidth);
            for (int x = -RenderDistance; x <= RenderDistance; x++)
                for (int z = -RenderDistance; z <= RenderDistance; z++)
                {
                    if (x * x + z * z > RenderDistance * RenderDistance) continue;
                    Vector2Int coord = new Vector2Int(cx + x, cz + z);
                    if (!_chunks.ContainsKey(coord)) GenerateChunk(coord);
                }
        }

        public BiomeType GetBiomeAt(int wx, int wz)
        {
            float t = Mathf.PerlinNoise((wx + _seed) * 0.002f, (wz + _seed) * 0.002f);
            float m = Mathf.PerlinNoise((wx - _seed) * 0.0025f, (wz - _seed) * 0.0025f);
            float e = Mathf.PerlinNoise((wx + _seed * 2) * 0.004f, (wz + _seed * 2) * 0.004f);
            if (e < 0.28f) return BiomeType.DeepOcean;
            if (e > 0.78f) return t < 0.4f ? BiomeType.FrozenTundra : BiomeType.AlpineMountains;
            if (t > 0.72f && m < 0.35f) return BiomeType.ScorchingDesert;
            if (t < 0.30f) return BiomeType.FrozenTundra;
            if (m > 0.62f) return BiomeType.DenseForest;
            return BiomeType.Plains;
        }

        public void GenerateChunk(Vector2Int coord)
        {
            ChunkData data = new ChunkData(coord);
            int seaLevel = 32;
            for (int x = 0; x < ChunkWidth; x++)
                for (int z = 0; z < ChunkWidth; z++)
                {
                    int wx = coord.x * ChunkWidth + x;
                    int wz = coord.y * ChunkWidth + z;
                    BiomeType biome = GetBiomeAt(wx, wz);
                    float n = Mathf.PerlinNoise((wx + _seed) * 0.015f, (wz + _seed) * 0.015f);
                    int height = Mathf.Clamp(Mathf.FloorToInt(n * 48f) + 18 + (biome == BiomeType.AlpineMountains ? 24 : 0), 4, ChunkHeight - 10);
                    for (int y = 0; y < ChunkHeight; y++)
                    {
                        if (y == 0) data.SetBlock(x, y, z, BlockType.Bedrock);
                        else if (y < height - 3) data.SetBlock(x, y, z, BlockType.Stone);
                        else if (y < height) data.SetBlock(x, y, z, biome == BiomeType.ScorchingDesert ? BlockType.Sand : BlockType.Dirt);
                        else if (y == height) data.SetBlock(x, y, z, biome == BiomeType.ScorchingDesert ? BlockType.Sand : (biome == BiomeType.FrozenTundra ? BlockType.Snow : BlockType.Grass));
                        else if (y <= seaLevel) data.SetBlock(x, y, z, BlockType.Water);
                    }
                }
            _chunks[coord] = data;
            BuildChunkMesh(coord, data);
        }

        private void BuildChunkMesh(Vector2Int coord, ChunkData data)
        {
            GameObject obj = new GameObject($"Chunk_{coord.x}_{coord.y}");
            obj.transform.SetParent(transform);
            obj.transform.position = new Vector3(coord.x * ChunkWidth, 0, coord.y * ChunkWidth);
            MeshFilter mf = obj.AddComponent<MeshFilter>();
            MeshRenderer mr = obj.AddComponent<MeshRenderer>();
            MeshCollider mc = obj.AddComponent<MeshCollider>();
            mr.sharedMaterial = ChunkAtlasMaterial;
            Mesh m = VoxelMeshBuilder.BuildGreedyMesh(data);
            mf.sharedMesh = m;
            mc.sharedMesh = m;
            _chunkObjects[coord] = obj;
        }

        public void SetBlockWorld(Vector3Int worldPos, BlockType type, bool broadcast = true)
        {
            int cx = Mathf.FloorToInt((float)worldPos.x / ChunkWidth);
            int cz = Mathf.FloorToInt((float)worldPos.z / ChunkWidth);
            Vector2Int coord = new Vector2Int(cx, cz);
            if (_chunks.TryGetValue(coord, out ChunkData data))
            {
                int lx = ((worldPos.x % ChunkWidth) + ChunkWidth) % ChunkWidth;
                int lz = ((worldPos.z % ChunkWidth) + ChunkWidth) % ChunkWidth;
                data.SetBlock(lx, worldPos.y, lz, type);
                if (_chunkObjects.TryGetValue(coord, out GameObject obj))
                {
                    Mesh updated = VoxelMeshBuilder.BuildGreedyMesh(data);
                    obj.GetComponent<MeshFilter>().sharedMesh = updated;
                    obj.GetComponent<MeshCollider>().sharedMesh = updated;
                }
                if (broadcast) GameManager.Instance?.NetClient?.SendBlockUpdate(worldPos, (ushort)type);
            }
        }

        public void SpawnHostileWave(int count)
        {
            if (ZombiePrefab == null || _playerTransform == null) return;
            for (int i = 0; i < count; i++)
            {
                Vector2 c = Random.insideUnitCircle.normalized * Random.Range(18f, 35f);
                Instantiate(ZombiePrefab, _playerTransform.position + new Vector3(c.x, 4f, c.y), Quaternion.identity);
            }
        }
    }

    public class ChunkData
    {
        public Vector2Int Coord;
        private readonly BlockType[] _blocks = new BlockType[WorldGenerator.ChunkWidth * WorldGenerator.ChunkHeight * WorldGenerator.ChunkWidth];
        public ChunkData(Vector2Int coord) => Coord = coord;
        public BlockType GetBlock(int x, int y, int z) => (x < 0 || x >= WorldGenerator.ChunkWidth || y < 0 || y >= WorldGenerator.ChunkHeight || z < 0 || z >= WorldGenerator.ChunkWidth) ? BlockType.Air : _blocks[x + WorldGenerator.ChunkWidth * (z + WorldGenerator.ChunkWidth * y)];
        public void SetBlock(int x, int y, int z, BlockType type) { if (x >= 0 && x < WorldGenerator.ChunkWidth && y >= 0 && y < WorldGenerator.ChunkHeight && z >= 0 && z < WorldGenerator.ChunkWidth) _blocks[x + WorldGenerator.ChunkWidth * (z + WorldGenerator.ChunkWidth * y)] = type; }
    }

    public static class VoxelMeshBuilder
    {
        private static readonly Vector3Int[] Dirs = { Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right, Vector3Int.forward, Vector3Int.back };
        public static Mesh BuildGreedyMesh(ChunkData data)
        {
            List<Vector3> verts = new List<Vector3>(8192);
            List<int> tris = new List<int>(12288);
            List<Vector2> uvs = new List<Vector2>(8192);
            for (int x = 0; x < WorldGenerator.ChunkWidth; x++)
                for (int y = 0; y < WorldGenerator.ChunkHeight; y++)
                    for (int z = 0; z < WorldGenerator.ChunkWidth; z++)
                    {
                        BlockType b = data.GetBlock(x, y, z);
                        if (b == BlockType.Air) continue;
                        for (int f = 0; f < 6; f++)
                            if (data.GetBlock(x + Dirs[f].x, y + Dirs[f].y, z + Dirs[f].z) == BlockType.Air)
                                AddFace(verts, tris, uvs, new Vector3(x, y, z), f, (int)b);
                    }
            Mesh m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            m.SetVertices(verts); m.SetTriangles(tris, 0); m.SetUVs(0, uvs);
            m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }

        private static void AddFace(List<Vector3> verts, List<int> tris, List<Vector2> uvs, Vector3 p, int f, int id)
        {
            int v = verts.Count;
            if (f == 0) { verts.Add(p + new Vector3(0,1,0)); verts.Add(p + new Vector3(0,1,1)); verts.Add(p + new Vector3(1,1,1)); verts.Add(p + new Vector3(1,1,0)); }
            else if (f == 1) { verts.Add(p); verts.Add(p + new Vector3(1,0,0)); verts.Add(p + new Vector3(1,0,1)); verts.Add(p + new Vector3(0,0,1)); }
            else if (f == 2) { verts.Add(p + new Vector3(0,0,1)); verts.Add(p + new Vector3(0,1,1)); verts.Add(p + new Vector3(0,1,0)); verts.Add(p); }
            else if (f == 3) { verts.Add(p + new Vector3(1,0,0)); verts.Add(p + new Vector3(1,1,0)); verts.Add(p + new Vector3(1,1,1)); verts.Add(p + new Vector3(1,0,1)); }
            else if (f == 4) { verts.Add(p + new Vector3(1,0,1)); verts.Add(p + new Vector3(1,1,1)); verts.Add(p + new Vector3(0,1,1)); verts.Add(p + new Vector3(0,0,1)); }
            else { verts.Add(p); verts.Add(p + new Vector3(0,1,0)); verts.Add(p + new Vector3(1,1,0)); verts.Add(p + new Vector3(1,0,0)); }
            tris.Add(v); tris.Add(v+1); tris.Add(v+2); tris.Add(v); tris.Add(v+2); tris.Add(v+3);
            float ts = 1f / 16f; float u0 = (id % 16) * ts; float v0 = 1f - ((id / 16) + 1) * ts;
            uvs.Add(new Vector2(u0, v0)); uvs.Add(new Vector2(u0, v0+ts)); uvs.Add(new Vector2(u0+ts, v0+ts)); uvs.Add(new Vector2(u0+ts, v0));
        }
    }
}
