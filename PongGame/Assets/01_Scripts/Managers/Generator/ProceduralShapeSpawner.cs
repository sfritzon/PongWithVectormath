using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class ProceduralShapeSpawner : MonoBehaviour
{
    public enum ShapeType { Box, Circle }

    [Header("Shape Settings")]
    public ShapeType shape = ShapeType.Box;

    [Header("Box Settings")]
    public float boxWidth  = 2.0f;
    public float boxHeight = 1.0f;
    public float boxDepth  = 2.0f;

    [Header("Circle Settings")]
    public float circleRadius   = 1.0f;
    public int   circleSegments = 32;

    [Header("Material")]
    public Material material;

    void Start()
    {
        GenerateShape();
    }

    public void GenerateShape()
    {
        Mesh mesh = null;

        if (shape == ShapeType.Box)
        {
            mesh = MeshGeneratorDLL.CreateBoxMesh(boxWidth, boxHeight, boxDepth);
            Debug.Log($"Generated box: {boxWidth} x {boxHeight} x {boxDepth}");
        }
        else if (shape == ShapeType.Circle)
        {
            mesh = MeshGeneratorDLL.CreateCircleMesh(circleRadius, circleSegments);
            Debug.Log($"Generated circle: radius={circleRadius}, segments={circleSegments}");
        }

        // Assign mesh to this GameObject
        GetComponent<MeshFilter>().mesh = mesh;

        // Assign material (or use default)
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        if (material != null)
            renderer.material = material;
        else
            renderer.material = new Material(Shader.Find("Standard"));
    }

    // Allow regenerating in editor (for testing)
#if UNITY_EDITOR
    void OnValidate()
    {
        if (Application.isPlaying)
            GenerateShape();
    }
#endif
}