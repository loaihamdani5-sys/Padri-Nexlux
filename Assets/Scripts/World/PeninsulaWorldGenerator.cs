using UnityEngine;
namespace LegacyRP.World {
 [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
 public sealed class PeninsulaWorldGenerator : MonoBehaviour {
  [SerializeField, Range(32, 256)] private int resolution = 128;
  [SerializeField] private float worldSize = 1200f;
  [SerializeField] private float maxHeight = 95f;
  [SerializeField] private float seaLevel = 0f;
  [SerializeField] private float noiseScale = 0.0025f;
  [SerializeField] private int seed = 7319;
  [SerializeField] private Material landMaterial;
  [SerializeField] private Material waterMaterial;
  private void Start() { Generate(); }
  [ContextMenu("Generate Peninsula")]
  public void Generate() {
   int side = resolution + 1;
   Vector3[] vertices = new Vector3[side * side];
   Vector2[] uv = new Vector2[vertices.Length];
   int[] triangles = new int[resolution * resolution * 6];
   float half = worldSize * 0.5f;
   for (int z = 0; z < side; z++) for (int x = 0; x < side; x++) {
    float nx = (float)x / resolution * 2f - 1f;
    float nz = (float)z / resolution * 2f - 1f;
    float radius = Mathf.Sqrt(nx * nx * 0.78f + nz * nz * 0.92f);
    float coast = Mathf.Clamp01((1f - radius) * 3.2f);
    float n = Mathf.PerlinNoise((nx + seed) * worldSize * noiseScale, (nz - seed) * worldSize * noiseScale);
    float detail = Mathf.PerlinNoise((nx + seed * 0.37f) * 18f, (nz - seed * 0.21f) * 18f);
    float height = Mathf.Max(0f, (coast * (0.62f + n * 0.55f) - 0.12f) * maxHeight + (detail - 0.5f) * 5f);
    // Shape the eastern side into a narrower peninsula neck.
    float neck = Mathf.Abs(nx - 0.25f) < 0.18f && nz < -0.05f ? 0.58f : 1f;
    height *= neck;
    int index = z * side + x;
    vertices[index] = new Vector3(nx * half, height + seaLevel, nz * half);
    uv[index] = new Vector2((float)x / resolution, (float)z / resolution);
   }
   int t = 0;
   for (int z = 0; z < resolution; z++) for (int x = 0; x < resolution; x++) {
    int a = z * side + x, b = a + 1, c = a + side, d = c + 1;
    triangles[t++] = a; triangles[t++] = c; triangles[t++] = b;
    triangles[t++] = b; triangles[t++] = c; triangles[t++] = d;
   }
   Mesh mesh = new Mesh { name = "LEGACY Procedural Peninsula" };
   mesh.indexFormat = vertices.Length > 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
   mesh.vertices = vertices; mesh.uv = uv; mesh.triangles = triangles; mesh.RecalculateNormals(); mesh.RecalculateBounds();
   GetComponent<MeshFilter>().sharedMesh = mesh;
   GetComponent<MeshCollider>().sharedMesh = mesh;
   if (landMaterial) GetComponent<MeshRenderer>().sharedMaterial = landMaterial;
   CreateWater(half);
  }
  private void CreateWater(float half) {
   Transform old = transform.Find("Generated Ocean");
   if (old) Destroy(old.gameObject);
   GameObject ocean = GameObject.CreatePrimitive(PrimitiveType.Plane);
   ocean.name = "Generated Ocean";
   ocean.transform.SetParent(transform, false);
   ocean.transform.localPosition = new Vector3(0f, seaLevel - 1.5f, 0f);
   ocean.transform.localScale = Vector3.one * (worldSize / 10f * 1.8f);
   Collider col = ocean.GetComponent<Collider>();
   if (col) Destroy(col);
   if (waterMaterial) ocean.GetComponent<MeshRenderer>().sharedMaterial = waterMaterial;
  }
 }
}
