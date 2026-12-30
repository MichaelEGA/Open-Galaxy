using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(10000)]
public class ForestRenderer : MonoBehaviour
{
    [Header("Assets")]
    [SerializeField] private Mesh treeMesh;
    [SerializeField] private Material[] materials = new Material[1];

    [Header("Streaming")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform anchorTransform;
    [SerializeField] private float chunkSize = 250f;
    [Tooltip("Chunks whose area intersects this radius are generated and kept loaded.")]
    [SerializeField] private float treeLoadRadius = 1500f;
    [SerializeField] private float maxDisplayDistance = 1200f;
    [SerializeField] private int treesPerChunk = 500;
    [SerializeField] private int seed = 12345;
    [SerializeField] private float streamUpdateInterval = 0.5f;
    [SerializeField] private float playerMoveThreshold = 10f;

    [Header("Placement")]
    [SerializeField] private int clustersPerChunk = 8;
    [SerializeField] private float clusterRadius = 40f;
    [SerializeField] private float minTreeScale = 0.9f;
    [SerializeField] private float maxTreeScale = 1.2f;
    [SerializeField] private float sizeJitter = 0.12f;
    [SerializeField] private float axisJitter = 0.05f;
    [SerializeField] private bool avoidSteepSlopes = true;
    [SerializeField] private float maxSlopeDegrees = 30f;
    [SerializeField] private int maxPlacementAttempts = 8;

    [Header("Terrain Sampling")]
    [SerializeField] private LayerMask terrainLayer = ~0;
    [SerializeField] private float raycastStartHeight = 500f;

    private sealed class Chunk
    {
        public Vector2Int key;
        public Bounds bounds;
        public Matrix4x4[][] matricesByMaterial;
        public Matrix4x4[][] visibleByMaterial;
        public int[] visibleCounts;
        public GraphicsBuffer[] transformBuffers;
        public GraphicsBuffer[] argsBuffers;
        public uint[][] args;
        public MaterialPropertyBlock[] propertyBlocks;
    }

    private readonly Dictionary<Vector2Int, Chunk> chunks =
        new Dictionary<Vector2Int, Chunk>();

    private int[] validMaterialIndices;
    private Vector3 originOffset;
    private Vector3 lastPlayerPosition;
    private Vector3 lastAnchorPosition;
    private float timeSinceUpdate;
    private bool initialized;

    private void Start()
    {
        Initialize();
    }

    private void Update()
    {
        if (!initialized && !Initialize())
            return;

        timeSinceUpdate += Time.deltaTime;

        bool moved = (playerTransform.position - lastPlayerPosition).sqrMagnitude >=
                     playerMoveThreshold * playerMoveThreshold;

        if (moved || timeSinceUpdate >= streamUpdateInterval)
        {
            UpdateLoadedChunks();
            CullLoadedChunks();
            lastPlayerPosition = playerTransform.position;
            timeSinceUpdate = 0f;
        }
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        // Detect translations made by scene-recentering scripts before drawing.
        Vector3 shift = anchorTransform.position - lastAnchorPosition;
        if (shift.sqrMagnitude > 0.000001f)
        {
            ApplyOriginShift(shift);
            CullLoadedChunks();
        }

        DrawLoadedChunks();
    }

    private bool Initialize()
    {
        if (treeMesh == null)
        {
            Debug.LogError("Unity6ForestRenderer: assign treeMesh.");
            enabled = false;
            return false;
        }

        if (materials == null || materials.Length == 0)
        {
            Debug.LogError("Unity6ForestRenderer: assign at least one material.");
            enabled = false;
            return false;
        }

        if (materials.Length > 6)
        {
            Debug.LogWarning("Unity6ForestRenderer: only the first 6 materials are used.");
            var limited = new Material[6];
            System.Array.Copy(materials, limited, limited.Length);
            materials = limited;
        }

        var valid = new List<int>();
        for (int i = 0; i < materials.Length; i++)
        {
            if (materials[i] == null)
                continue;

            materials[i].enableInstancing = true;
            valid.Add(i);
        }

        if (valid.Count == 0)
        {
            Debug.LogError("Unity6ForestRenderer: assign at least one non-null material.");
            enabled = false;
            return false;
        }

        validMaterialIndices = valid.ToArray();

        if (playerTransform == null && Camera.main != null)
            playerTransform = Camera.main.transform;
        if (playerTransform == null)
            playerTransform = transform;
        if (anchorTransform == null)
            anchorTransform = transform;

        chunkSize = Mathf.Max(1f, chunkSize);
        treesPerChunk = Mathf.Max(0, treesPerChunk);
        treeLoadRadius = Mathf.Max(0f, treeLoadRadius);
        maxDisplayDistance = Mathf.Max(0f, maxDisplayDistance);

        lastPlayerPosition = playerTransform.position;
        lastAnchorPosition = anchorTransform.position;

        UpdateLoadedChunks();
        CullLoadedChunks();
        initialized = true;
        return true;
    }

    private void UpdateLoadedChunks()
    {
        Vector3 logicalPlayerPosition = playerTransform.position - originOffset;
        int minX = Mathf.FloorToInt((logicalPlayerPosition.x - treeLoadRadius) / chunkSize);
        int maxX = Mathf.FloorToInt((logicalPlayerPosition.x + treeLoadRadius) / chunkSize);
        int minZ = Mathf.FloorToInt((logicalPlayerPosition.z - treeLoadRadius) / chunkSize);
        int maxZ = Mathf.FloorToInt((logicalPlayerPosition.z + treeLoadRadius) / chunkSize);

        var wanted = new HashSet<Vector2Int>();

        for (int x = minX; x <= maxX; x++)
        {
            for (int z = minZ; z <= maxZ; z++)
            {
                float left = x * chunkSize;
                float right = left + chunkSize;
                float bottom = z * chunkSize;
                float top = bottom + chunkSize;

                float nearestX = Mathf.Clamp(logicalPlayerPosition.x, left, right);
                float nearestZ = Mathf.Clamp(logicalPlayerPosition.z, bottom, top);
                float dx = logicalPlayerPosition.x - nearestX;
                float dz = logicalPlayerPosition.z - nearestZ;

                if (dx * dx + dz * dz > treeLoadRadius * treeLoadRadius)
                    continue;

                var key = new Vector2Int(x, z);
                wanted.Add(key);

                if (!chunks.ContainsKey(key))
                    chunks.Add(key, GenerateChunk(key));
            }
        }

        var remove = new List<Vector2Int>();
        foreach (var pair in chunks)
        {
            if (!wanted.Contains(pair.Key))
                remove.Add(pair.Key);
        }

        foreach (Vector2Int key in remove)
        {
            ReleaseChunk(chunks[key]);
            chunks.Remove(key);
        }
    }

    private Chunk GenerateChunk(Vector2Int key)
    {
        var random = new DeterministicRandom(GetChunkSeed(seed, key.x, key.y));
        var chunk = new Chunk
        {
            key = key,
            matricesByMaterial = new Matrix4x4[materials.Length][],
            visibleByMaterial = new Matrix4x4[materials.Length][],
            visibleCounts = new int[materials.Length],
            transformBuffers = new GraphicsBuffer[materials.Length],
            argsBuffers = new GraphicsBuffer[materials.Length],
            args = new uint[materials.Length][],
            propertyBlocks = new MaterialPropertyBlock[materials.Length]
        };

        float logicalMinX = key.x * chunkSize;
        float logicalMinZ = key.y * chunkSize;
        float logicalCenterX = logicalMinX + chunkSize * 0.5f;
        float logicalCenterZ = logicalMinZ + chunkSize * 0.5f;

        Vector3 worldCenter = new Vector3(
            logicalCenterX + originOffset.x,
            anchorTransform.position.y,
            logicalCenterZ + originOffset.z);

        chunk.bounds = new Bounds(
            worldCenter,
            new Vector3(chunkSize + 200f, 10000f, chunkSize + 200f));

        int clusterCount = Mathf.Max(1, clustersPerChunk);
        var clusterCenters = new Vector2[clusterCount];

        for (int i = 0; i < clusterCount; i++)
        {
            clusterCenters[i] = new Vector2(
                logicalMinX + random.NextFloat() * chunkSize,
                logicalMinZ + random.NextFloat() * chunkSize);
        }

        var matrices = new List<Matrix4x4>[materials.Length];
        for (int i = 0; i < materials.Length; i++)
            matrices[i] = new List<Matrix4x4>();

        for (int i = 0; i < treesPerChunk; i++)
        {
            int cluster = random.NextInt(clusterCount);

            for (int attempt = 0; attempt < Mathf.Max(1, maxPlacementAttempts); attempt++)
            {
                float radius = clusterRadius * Mathf.Sqrt(random.NextFloat());
                float angle = random.NextFloat() * Mathf.PI * 2f;

                float logicalX = clusterCenters[cluster].x + radius * Mathf.Cos(angle);
                float logicalZ = clusterCenters[cluster].y + radius * Mathf.Sin(angle);
                logicalX = Mathf.Clamp(logicalX, logicalMinX, logicalMinX + chunkSize);
                logicalZ = Mathf.Clamp(logicalZ, logicalMinZ, logicalMinZ + chunkSize);

                float worldX = logicalX + originOffset.x;
                float worldZ = logicalZ + originOffset.z;
                float rayStartY = anchorTransform.position.y + raycastStartHeight;
                Vector3 rayStart = new Vector3(worldX, rayStartY, worldZ);

                if (!Physics.Raycast(
                        rayStart,
                        Vector3.down,
                        out RaycastHit hit,
                        raycastStartHeight * 2f,
                        terrainLayer))
                    continue;

                if (avoidSteepSlopes &&
                    Vector3.Angle(hit.normal, Vector3.up) > maxSlopeDegrees)
                    continue;

                float baseScale = Mathf.Lerp(minTreeScale, maxTreeScale, random.NextFloat());
                float jitter = Mathf.Lerp(1f - sizeJitter, 1f + sizeJitter, random.NextFloat());

                Vector3 scale = new Vector3(
                    baseScale * jitter * Mathf.Lerp(1f - axisJitter, 1f + axisJitter, random.NextFloat()),
                    baseScale * jitter * Mathf.Lerp(1f - axisJitter, 1f + axisJitter, random.NextFloat()),
                    baseScale * jitter * Mathf.Lerp(1f - axisJitter, 1f + axisJitter, random.NextFloat()));

                Quaternion rotation = Quaternion.Euler(0f, random.NextFloat() * 360f, 0f);
                Vector3 position = new Vector3(worldX, hit.point.y, worldZ);
                int materialIndex = validMaterialIndices[random.NextInt(validMaterialIndices.Length)];

                matrices[materialIndex].Add(Matrix4x4.TRS(position, rotation, scale));
                break;
            }
        }

        for (int m = 0; m < materials.Length; m++)
        {
            chunk.matricesByMaterial[m] = matrices[m].ToArray();
            chunk.visibleByMaterial[m] = new Matrix4x4[matrices[m].Count];

            int capacity = Mathf.Max(1, matrices[m].Count);
            chunk.transformBuffers[m] =
                new GraphicsBuffer(GraphicsBuffer.Target.Structured, capacity, 64);
            chunk.argsBuffers[m] =
                new GraphicsBuffer(GraphicsBuffer.Target.IndirectArguments, 1, 5 * sizeof(uint));

            chunk.args[m] = new uint[]
            {
                (uint)treeMesh.GetIndexCount(0),
                0u,
                (uint)treeMesh.GetIndexStart(0),
                (uint)treeMesh.GetBaseVertex(0),
                0u
            };

            chunk.argsBuffers[m].SetData(chunk.args[m]);
            chunk.propertyBlocks[m] = new MaterialPropertyBlock();
            chunk.propertyBlocks[m].SetBuffer("_TransformBuffer", chunk.transformBuffers[m]);
        }

        return chunk;
    }

    private void CullLoadedChunks()
    {
        float maxDistanceSqr = maxDisplayDistance * maxDisplayDistance;
        Vector3 playerPosition = playerTransform.position;

        foreach (var pair in chunks)
        {
            Chunk chunk = pair.Value;

            for (int m = 0; m < materials.Length; m++)
            {
                int visibleCount = 0;
                Matrix4x4[] source = chunk.matricesByMaterial[m];
                Matrix4x4[] visible = chunk.visibleByMaterial[m];

                for (int i = 0; i < source.Length; i++)
                {
                    Matrix4x4 matrix = source[i];
                    Vector3 position = matrix.GetColumn(3);

                    if ((position - playerPosition).sqrMagnitude <= maxDistanceSqr)
                        visible[visibleCount++] = matrix;
                }

                chunk.visibleCounts[m] = visibleCount;

                if (visibleCount > 0)
                    chunk.transformBuffers[m].SetData(visible, 0, 0, visibleCount);

                chunk.args[m][1] = (uint)visibleCount;
                chunk.argsBuffers[m].SetData(chunk.args[m]);
            }
        }
    }

    private void DrawLoadedChunks()
    {
        foreach (var pair in chunks)
        {
            Chunk chunk = pair.Value;

            for (int m = 0; m < materials.Length; m++)
            {
                if (materials[m] == null || chunk.visibleCounts[m] == 0)
                    continue;

                Graphics.DrawMeshInstancedIndirect(
                    treeMesh,
                    0,
                    materials[m],
                    chunk.bounds,
                    chunk.argsBuffers[m],
                    0,
                    chunk.propertyBlocks[m]);
            }
        }
    }

    public void ApplyOriginShift(Vector3 shift)
    {
        originOffset += shift;
        lastPlayerPosition += shift;
        lastAnchorPosition += shift;

        foreach (var pair in chunks)
        {
            Chunk chunk = pair.Value;
            chunk.bounds.center += shift;

            for (int m = 0; m < materials.Length; m++)
            {
                TranslateMatrices(chunk.matricesByMaterial[m], shift);
                TranslateMatrices(chunk.visibleByMaterial[m], shift);
            }
        }

        CullLoadedChunks();
    }

    private static void TranslateMatrices(Matrix4x4[] matrices, Vector3 shift)
    {
        for (int i = 0; i < matrices.Length; i++)
        {
            Matrix4x4 matrix = matrices[i];
            Vector4 column = matrix.GetColumn(3);
            Vector3 position = new Vector3(column.x, column.y, column.z) + shift;
            matrix.SetColumn(3, new Vector4(position.x, position.y, position.z, 1f));
            matrices[i] = matrix;
        }
    }

    private static int GetChunkSeed(int baseSeed, int x, int z)
    {
        unchecked
        {
            ulong value = (uint)baseSeed;
            value ^= (ulong)(uint)x * 0x9E3779B185EBCA87UL;
            value ^= (ulong)(uint)z * 0xC2B2AE3D27D4EB4FUL;
            value ^= value >> 30;
            value *= 0xBF58476D1CE4E5B9UL;
            value ^= value >> 27;
            value *= 0x94D049BB133111EBUL;
            value ^= value >> 31;
            return (int)(value ^ (value >> 32));
        }
    }

    private void ReleaseChunk(Chunk chunk)
    {
        if (chunk.transformBuffers != null)
        {
            foreach (GraphicsBuffer buffer in chunk.transformBuffers)
                buffer?.Release();
        }

        if (chunk.argsBuffers != null)
        {
            foreach (GraphicsBuffer buffer in chunk.argsBuffers)
                buffer?.Release();
        }
    }

    private void ReleaseAllChunks()
    {
        foreach (var pair in chunks)
            ReleaseChunk(pair.Value);

        chunks.Clear();
    }

    private void OnDisable()
    {
        ReleaseAllChunks();
        initialized = false;
    }

    private void OnDestroy()
    {
        ReleaseAllChunks();
    }

    private struct DeterministicRandom
    {
        private uint state;

        public DeterministicRandom(int seed)
        {
            state = unchecked((uint)seed);
            if (state == 0)
                state = 0x6D2B79F5u;
        }

        private uint NextUInt()
        {
            uint x = state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            state = x;
            return x;
        }

        public float NextFloat()
        {
            return (NextUInt() >> 8) * (1f / 16777216f);
        }

        public int NextInt(int maxExclusive)
        {
            return maxExclusive <= 1 ? 0 : (int)(NextUInt() % (uint)maxExclusive);
        }
    }
}