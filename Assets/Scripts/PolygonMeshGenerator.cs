using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class PolygonMeshGenerator : MonoBehaviour
{
    private MeshFilter meshFilter;

    void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
    }

    public void GenerateMesh(int sides, float radius)
    {
        sides = Mathf.Max(3, sides);
        Mesh mesh = new Mesh();

        Vector3[] vertices = new Vector3[sides + 1];
        vertices[0] = Vector3.zero;

        float angleStep = 2f * Mathf.PI / sides;
        float startAngle = Mathf.PI / 2f;

        for (int i = 0; i < sides; i++)
        {
            float angle = startAngle + angleStep * i;
            vertices[i + 1] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius;
        }

        int[] triangles = new int[sides * 3];
        for (int i = 0; i < sides; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = (i + 1) % sides + 1;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        meshFilter.mesh = mesh;
    }
}