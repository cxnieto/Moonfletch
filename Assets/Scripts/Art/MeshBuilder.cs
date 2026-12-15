using System.Collections.Generic;
using UnityEngine;

public class MeshBuilder
{
    private readonly List<Vector3> vertices = new();
    private readonly List<Vector3> normals = new();
    private readonly List<List<int>> submeshes = new();

    public MeshBuilder(int submeshCount)
    {
        for (int i = 0; i < submeshCount; i++) submeshes.Add(new List<int>());
    }

    public void Tube(IReadOnlyList<Vector3> path, IReadOnlyList<float> radii, int sides, int submesh, bool capEnds = true)
    {
        int start = vertices.Count;
        Vector3 previousNormal = Vector3.zero;

        for (int i = 0; i < path.Count; i++)
        {
            Vector3 tangent = i == 0 ? path[1] - path[0]
                : i == path.Count - 1 ? path[i] - path[i - 1]
                : path[i + 1] - path[i - 1];
            tangent.Normalize();

            Vector3 normal = i == 0
                ? Vector3.Cross(tangent, Mathf.Abs(tangent.y) < 0.9f ? Vector3.up : Vector3.right).normalized
                : Vector3.ProjectOnPlane(previousNormal, tangent).normalized;
            previousNormal = normal;
            Vector3 binormal = Vector3.Cross(tangent, normal);

            for (int s = 0; s < sides; s++)
            {
                float a = s * Mathf.PI * 2f / sides;
                Vector3 offset = normal * Mathf.Cos(a) + binormal * Mathf.Sin(a);
                vertices.Add(path[i] + offset * radii[i]);
                normals.Add(offset);
            }
        }

        List<int> tris = submeshes[submesh];
        for (int i = 0; i < path.Count - 1; i++)
        for (int s = 0; s < sides; s++)
        {
            int a = start + i * sides + s;
            int b = start + i * sides + (s + 1) % sides;
            int c = a + sides;
            int d = b + sides;
            tris.Add(a); tris.Add(c); tris.Add(b);
            tris.Add(b); tris.Add(c); tris.Add(d);
        }

        if (!capEnds) return;
        Cap(start, sides, path[0], -(path[1] - path[0]).normalized, submesh, true);
        Cap(start + (path.Count - 1) * sides, sides, path[path.Count - 1], (path[path.Count - 1] - path[path.Count - 2]).normalized, submesh, false);
    }

    private void Cap(int ringStart, int sides, Vector3 center, Vector3 normal, int submesh, bool flip)
    {
        int centerIndex = vertices.Count;
        vertices.Add(center);
        normals.Add(normal);
        int ringCopy = vertices.Count;
        for (int s = 0; s < sides; s++)
        {
            vertices.Add(vertices[ringStart + s]);
            normals.Add(normal);
        }

        List<int> tris = submeshes[submesh];
        for (int s = 0; s < sides; s++)
        {
            int a = ringCopy + s;
            int b = ringCopy + (s + 1) % sides;
            if (flip) { tris.Add(centerIndex); tris.Add(b); tris.Add(a); }
            else { tris.Add(centerIndex); tris.Add(a); tris.Add(b); }
        }
    }

    public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int submesh)
    {
        Vector3 n = Vector3.Cross(b - a, d - a).normalized;
        AddFace(a, b, c, d, n, submesh);
        AddFace(d, c, b, a, -n, submesh);
    }

    private void AddFace(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n, int submesh)
    {
        int i = vertices.Count;
        vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
        normals.Add(n); normals.Add(n); normals.Add(n); normals.Add(n);
        List<int> tris = submeshes[submesh];
        tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
        tris.Add(i); tris.Add(i + 2); tris.Add(i + 3);
    }

    public void Cone(Vector3 baseCenter, Vector3 tip, float radius, int sides, int submesh)
    {
        Vector3 axis = (tip - baseCenter).normalized;
        Vector3 normal = Vector3.Cross(axis, Mathf.Abs(axis.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
        Vector3 binormal = Vector3.Cross(axis, normal);
        List<int> tris = submeshes[submesh];

        for (int s = 0; s < sides; s++)
        {
            float a0 = s * Mathf.PI * 2f / sides;
            float a1 = (s + 1) * Mathf.PI * 2f / sides;
            Vector3 p0 = baseCenter + (normal * Mathf.Cos(a0) + binormal * Mathf.Sin(a0)) * radius;
            Vector3 p1 = baseCenter + (normal * Mathf.Cos(a1) + binormal * Mathf.Sin(a1)) * radius;
            Vector3 n = Vector3.Cross(p1 - tip, p0 - tip).normalized;

            int i = vertices.Count;
            vertices.Add(tip); vertices.Add(p1); vertices.Add(p0);
            normals.Add(n); normals.Add(n); normals.Add(n);
            tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);

            int j = vertices.Count;
            vertices.Add(baseCenter); vertices.Add(p0); vertices.Add(p1);
            normals.Add(-axis); normals.Add(-axis); normals.Add(-axis);
            tris.Add(j); tris.Add(j + 1); tris.Add(j + 2);
        }
    }

    public void Clear()
    {
        vertices.Clear();
        normals.Clear();
        foreach (List<int> tris in submeshes) tris.Clear();
    }

    public void Apply(Mesh mesh)
    {
        mesh.Clear();
        if (vertices.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.subMeshCount = submeshes.Count;
        for (int i = 0; i < submeshes.Count; i++) mesh.SetTriangles(submeshes[i], i);
        mesh.RecalculateBounds();
    }

    public Mesh Build(string name)
    {
        var mesh = new Mesh { name = name };
        Apply(mesh);
        return mesh;
    }
}
