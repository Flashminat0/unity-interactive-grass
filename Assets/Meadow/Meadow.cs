using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Meadow : MonoBehaviour
{
    public Transform feet;
    public bool single;
    [Min(0.1f)] public float width = 4, depth = 3;
    [Min(0)] public float density = 10;
    public int seed = 17;
    public Color tint = new Color32(108, 166, 57, 255);
    public Color accent = new Color32(176, 207, 108, 255);
    [Range(0, 1)] public float variation = 1;

    readonly List<Vector3> roots = new();
    readonly List<Vector2> corners = new();
    readonly List<Vector2> data = new();
    readonly List<Color> colors = new();
    readonly List<int> indices = new();
    Mesh mesh;
    Material grass;
    System.Random random;

    float Pick() => (float)random.NextDouble();

    void AddTuft(Vector3 root, float size, Color color)
    {
        int first = roots.Count;
        float phase = Pick() * 2f * Mathf.PI;
        for (int i = 0; i < 4; i++)
        {
            roots.Add(root);
            data.Add(new Vector2(size, phase));
            colors.Add(color.linear);
        }
        corners.Add(new Vector2(0, 0));
        corners.Add(new Vector2(1, 0));
        corners.Add(new Vector2(1, 1));
        corners.Add(new Vector2(0, 1));

        indices.Add(first);
        indices.Add(first + 1);
        indices.Add(first + 2);
        indices.Add(first);
        indices.Add(first + 2);
        indices.Add(first + 3);
    }

    void Scatter(float w, float d)
    {
        int count = Mathf.RoundToInt(w * d * density);
        for (int i = 0; i < count; i++)
        {
            float x = (Pick() - 0.5f) * w;
            float z = (Pick() - 0.5f) * d;
            var root = new Vector3(x, 0, z);
            float scale = Mathf.Lerp(0.9f, 1.05f, Pick());
            float size = Mathf.Lerp(1, scale, variation) / 3f;
            Color color = Pick() < 0.12f * variation ? accent : tint;
            AddTuft(root, size, color);
        }
    }

    public void Build()
    {
        roots.Clear();
        corners.Clear();
        data.Clear();
        colors.Clear();
        indices.Clear();
        random = new System.Random(seed);
        if (single)
            AddTuft(Vector3.zero, 1f / 3f, tint);
        else
            Scatter(width, depth);

        if (!mesh) mesh = new Mesh { name = "Grass" };
        mesh.Clear();
        mesh.indexFormat = roots.Count > 65535
            ? IndexFormat.UInt32 : IndexFormat.UInt16;
        mesh.SetVertices(roots);
        mesh.SetUVs(0, corners);
        mesh.SetUVs(1, data);
        mesh.SetColors(colors);
        mesh.SetTriangles(indices, 0);
        mesh.bounds = new Bounds(Vector3.zero,
            new Vector3(width + 2, 2, depth + 2));
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    void Start()
    {
        grass = GetComponent<MeshRenderer>().material;
        Build();
    }

    void LateUpdate()
    {
        if (!feet)
        {
            grass.SetVector("_Feet", new Vector4(0, 0, 0, 1));
            return;
        }
        Vector3 p = feet.position;
        float lift = Mathf.Max(0, p.y - transform.position.y);
        grass.SetVector("_Feet", new Vector4(p.x, p.y, p.z, lift));
    }

    void OnDestroy()
    {
        if (mesh) Destroy(mesh);
        if (grass) Destroy(grass);
    }
}
