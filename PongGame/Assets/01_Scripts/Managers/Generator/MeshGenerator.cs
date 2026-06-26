using System;
using System.Runtime.InteropServices;
using UnityEngine;

// Must match C++ MeshData struct exactly
[StructLayout(LayoutKind.Sequential)]
public struct MeshDataNative
{
    public IntPtr vertices;     // Vec3*
    public IntPtr normals;      // Vec3*
    public IntPtr uvs;          // Vec2*
    public IntPtr indices;      // int*
    public int vertexCount;
    public int indexCount;
}

// Must match C++ Vec3 struct
[StructLayout(LayoutKind.Sequential)]
public struct Vec3Native
{
    public float x, y, z;
}

// Must match C++ Vec2 struct
[StructLayout(LayoutKind.Sequential)]
public struct Vec2Native
{
    public float x, y;
}

public static class MeshGeneratorDLL
{
    private const string DllName = "VectorMathematics";

    [DllImport(DllName)]
    private static extern IntPtr GenerateBox(float width, float height, float depth);

    [DllImport(DllName)]
    private static extern IntPtr GenerateCircle(float radius, int segments);

    [DllImport(DllName)]
    private static extern void FreeMeshData(IntPtr meshData);

    // ── Generate a Unity Mesh from box parameters ──

    public static Mesh CreateBoxMesh(float width, float height, float depth)
    {
        // Call C++ DLL to generate mesh data
        IntPtr ptr = GenerateBox(width, height, depth);

        // Read the MeshData struct from unmanaged memory
        MeshDataNative data = Marshal.PtrToStructure<MeshDataNative>(ptr);

        // Convert unmanaged arrays to managed C# arrays
        Mesh mesh = ConvertToUnityMesh(data);

        // Free C++ memory
        FreeMeshData(ptr);

        return mesh;
    }

    // ── Generate a Unity Mesh from circle parameters ──

    public static Mesh CreateCircleMesh(float radius, int segments)
    {
        IntPtr ptr = GenerateCircle(radius, segments);
        MeshDataNative data = Marshal.PtrToStructure<MeshDataNative>(ptr);
        Mesh mesh = ConvertToUnityMesh(data);
        FreeMeshData(ptr);
        return mesh;
    }

    // ── Convert unmanaged MeshData to Unity Mesh ──

    private static Mesh ConvertToUnityMesh(MeshDataNative data)
    {
        // Read vertices from unmanaged memory
        Vector3[] vertices = new Vector3[data.vertexCount];
        for (int i = 0; i < data.vertexCount; i++)
        {
            Vec3Native v = Marshal.PtrToStructure<Vec3Native>(
                data.vertices + i * Marshal.SizeOf<Vec3Native>()
            );
            vertices[i] = new Vector3(v.x, v.y, v.z);
        }

        // Read normals
        Vector3[] normals = new Vector3[data.vertexCount];
        for (int i = 0; i < data.vertexCount; i++)
        {
            Vec3Native n = Marshal.PtrToStructure<Vec3Native>(
                data.normals + i * Marshal.SizeOf<Vec3Native>()
            );
            normals[i] = new Vector3(n.x, n.y, n.z);
        }

        // Read UVs
        Vector2[] uvs = new Vector2[data.vertexCount];
        for (int i = 0; i < data.vertexCount; i++)
        {
            Vec2Native uv = Marshal.PtrToStructure<Vec2Native>(
                data.uvs + i * Marshal.SizeOf<Vec2Native>()
            );
            uvs[i] = new Vector2(uv.x, uv.y);
        }

        // Read indices (triangles)
        int[] indices = new int[data.indexCount];
        Marshal.Copy(data.indices, indices, 0, data.indexCount);

        // Build Unity Mesh
        Mesh mesh = new Mesh();
        mesh.vertices  = vertices;
        mesh.normals   = normals;
        mesh.uv        = uvs;
        mesh.triangles = indices;

        // Recalculate bounds so Unity knows the size
        mesh.RecalculateBounds();

        return mesh;
    }
}