#pragma once
#ifndef MESH_GENERATOR_H
#define MESH_GENERATOR_H

#ifdef _WIN32
#define EXPORT __declspec(dllexport)
#else
#define EXPORT __attribute__((visibility("default")))
#endif

struct Vec3 {
    float x, y, z;
};

struct Vec2 {
    float x, y;
};

struct MeshData {
    Vec3* vertices;
    Vec3* normals;
    Vec2* uvs;
    int* indices;

    int vertexCount;
    int indexCount;
};

extern "C" {
    // Generates a box centered at origin
    // width  = size on X axis
    // height = size on Y axis
    // depth  = size on Z axis
    EXPORT MeshData* GenerateBox(float width, float height, float depth);

    // Generates a circle (flat disc) on the XZ plane
    // radius   = radius of the circle
    // segments = number of triangles (higher = smoother)
    EXPORT MeshData* GenerateCircle(float radius, int segments);

    // Free mesh data after Unity has read it
    EXPORT void FreeMeshData(MeshData* data);
}

#endif