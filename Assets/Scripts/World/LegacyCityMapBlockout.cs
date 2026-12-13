using UnityEngine;

namespace LegacyRP.World
{
    /// <summary>
    /// Generates an original, lightweight RP city blockout for layout testing.
    /// It uses primitive geometry only; it is not a copy or extraction of RP GRAND assets.
    /// </summary>
    public sealed class LegacyCityMapBlockout : MonoBehaviour
    {
        [Header("Map dimensions")]
        [SerializeField, Range(3, 9)] private int blocksPerSide = 5;
        [SerializeField, Min(80f)] private float blockSize = 110f;
        [SerializeField, Min(8f)] private float roadWidth = 18f;
        [SerializeField] private int seed = 2417;
        [SerializeField] private bool generateOnStart;

        [Header("Materials")]
        [SerializeField] private Material roadMaterial;
        [SerializeField] private Material groundMaterial;
        [SerializeField] private Material buildingMaterial;
        [SerializeField] private Material landmarkMaterial;

        private Transform generatedRoot;

        private void Start()
        {
            if (generateOnStart) Generate();
        }

        [ContextMenu("Generate Original RP City Blockout")]
        public void Generate()
        {
            ClearGenerated();
            generatedRoot = new GameObject("Generated RP City Blockout").transform;
            generatedRoot.SetParent(transform, false);

            float span = blocksPerSide * (blockSize + roadWidth);
            CreateBox("City Ground", new Vector3(0f, -1.5f, 0f),
                new Vector3(span + roadWidth * 2f, 2f, span + roadWidth * 2f),
                groundMaterial, generatedRoot);

            BuildRoadGrid(span);
            BuildDistricts(span);
        }

        private void BuildRoadGrid(float span)
        {
            float step = blockSize + roadWidth;
            float start = -span * 0.5f + step * 0.5f;

            for (int i = 0; i <= blocksPerSide; i++)
            {
                float p = -span * 0.5f + i * step;
                CreateBox("Road East West " + i, new Vector3(0f, 0.02f, p),
                    new Vector3(span + roadWidth, 0.12f, roadWidth), roadMaterial, generatedRoot);
                CreateBox("Road North South " + i, new Vector3(p, 0.025f, 0f),
                    new Vector3(roadWidth, 0.13f, span + roadWidth), roadMaterial, generatedRoot);
            }

            // Simple road markings, deliberately sparse for mobile performance.
            for (int i = 0; i < blocksPerSide; i++)
            {
                float p = start + i * step;
                for (int j = 0; j < blocksPerSide; j++)
                {
                    float q = start + j * step;
                    CreateBox("Block Pavement", new Vector3(p, 0.12f, q),
                        new Vector3(blockSize, 0.2f, blockSize), groundMaterial, generatedRoot);
                }
            }
        }

        private void BuildDistricts(float span)
        {
            float step = blockSize + roadWidth;
            float start = -span * 0.5f + step * 0.5f;
            Random.State previous = Random.state;
            Random.InitState(seed);

            for (int z = 0; z < blocksPerSide; z++)
            for (int x = 0; x < blocksPerSide; x++)
            {
                float px = start + x * step;
                float pz = start + z * step;
                bool landmark = (x == blocksPerSide / 2 && z == blocksPerSide / 2)
                    || (x == 0 && z == blocksPerSide - 1)
                    || (x == blocksPerSide - 1 && z == 0);

                int count = landmark ? 1 : Random.Range(2, 5);
                for (int b = 0; b < count; b++)
                {
                    float width = landmark ? blockSize * 0.72f : Random.Range(18f, 38f);
                    float depth = landmark ? blockSize * 0.62f : Random.Range(18f, 42f);
                    float height = landmark ? Random.Range(24f, 42f) : Random.Range(8f, 34f);
                    float ox = landmark ? 0f : Random.Range(-blockSize * 0.28f, blockSize * 0.28f);
                    float oz = landmark ? 0f : Random.Range(-blockSize * 0.28f, blockSize * 0.28f);
                    CreateBox(landmark ? "District Landmark Placeholder" : "Building Placeholder",
                        new Vector3(px + ox, height * 0.5f + 0.25f, pz + oz),
                        new Vector3(width, height, depth),
                        landmark ? landmarkMaterial : buildingMaterial, generatedRoot);
                }
            }

            Random.state = previous;
        }

        private static GameObject CreateBox(string objectName, Vector3 position, Vector3 scale,
            Material material, Transform parent)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = objectName;
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = scale;
            if (material != null) item.GetComponent<Renderer>().sharedMaterial = material;
            return item;
        }

        private void ClearGenerated()
        {
            Transform old = transform.Find("Generated RP City Blockout");
            if (old == null) return;
            if (Application.isPlaying) Destroy(old.gameObject);
            else DestroyImmediate(old.gameObject);
        }
    }
}