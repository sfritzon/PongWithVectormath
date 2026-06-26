#pragma once
#ifndef VECTOR_MATH_H
#define VECTOR_MATH_H

#ifdef _WIN32
#define EXPORT __declspec(dllexport)
#else
#define EXPORT __attribute__((visibility("default")))
#endif


struct Vec2 
{
    float x;
    float y;
};

struct Vec3 
{
    float x;
    float y;
    float z;
};

// Vector 2 Functions

extern "C" __declspec(dllexport) Vec2 Vector2Add(Vec2 a, Vec2 b);
extern "C" __declspec(dllexport) Vec2 Vector2Subtract(Vec2 a, Vec2 b);
extern "C" __declspec(dllexport) Vec2 Vector2Scale(Vec2 v, float k);
extern "C" __declspec(dllexport) float Vector2Magnitude(Vec2 v); 
extern "C" __declspec(dllexport) Vec2 Vector2Normalize(Vec2 v);
extern "C" __declspec(dllexport) float Vector2DotProduct(Vec2 a, Vec2 b);
extern "C" __declspec(dllexport) float Vector2Distance(Vec2 a, Vec2 b);
extern "C" __declspec(dllexport) Vec2 Vector2Lerp(Vec2 a, Vec2 b, float t);
extern "C" __declspec(dllexport) Vec2 Vector2Reflect(Vec2 v, Vec2 normal);
extern "C" __declspec(dllexport) Vec2 Vector2SqrdMagnitude(Vec2 v);
extern "C" __declspec(dllexport) Vec2 Vector2AngleBetween(Vec2 a, Vec2 b);
extern "C" __declspec(dllexport) Vec2 Vector2ProjectScalar(Vec2 a, Vec2 b);
extern "C" __declspec(dllexport) Vec2 Vector2Project(Vec2 a, Vec2 b);
extern "C" __declspec(dllexport) Vec2 Vector2ClampMagnitude(Vec2 v, float maxLength);
extern "C" __declspec(dllexport) Vec2 Vector2Perpendicular(Vec2 v);
extern "C" __declspec(dllexport) Vec2 Vector2ApproximatelyEqual(Vec2 a, Vec2 b, float epsilon);
extern "C" __declspec(dllexport) Vec2 Vector2IsZero(Vec2 v, float epsilon);
extern "C" __declspec(dllexport) Vec2 Vector2DirectionTo(Vec2 from, Vec2 to);
extern "C" __declspec(dllexport) Vec2 Vector2MoveTowards(Vec2 current, Vec2 target, float maxDistanceDelta);
extern "C" __declspec(dllexport) Vec2 Vector2Rotate(Vec2 v, float degrees);
extern "C" __declspec(dllexport) Vec2 Vector2Slerp(Vec2 a, Vec2 b, float t);

// Vector3 Functions

extern "C" __declspec(dllexport) Vec3 Vector3Add(Vec3 a, Vec3 b);
extern "C" __declspec(dllexport) Vec3 Vector3Subtract(Vec3 a, Vec3 b);
extern "C" __declspec(dllexport) Vec3 Vector3Scale(Vec3 v, float k);
extern "C" __declspec(dllexport) float Vector3Magnitude(Vec3 v);
extern "C" __declspec(dllexport) Vec3 Vector3Normalize(Vec3 v);
extern "C" __declspec(dllexport) float Vector3DotProduct(Vec3 a, Vec3 b);
extern "C" __declspec(dllexport) Vec3 Vector3Cross(Vec3 a, Vec3 b);
extern "C" __declspec(dllexport) Vec3 Vector3Reflect(Vec3 v, Vec3 normal);
extern "C" __declspec(dllexport) Vec3 Vector3Lerp(Vec3 a, Vec3 b, float t);
extern "C" __declspec(dllexport) float Vector3Distance(Vec3 a, Vec3 b);
extern "C" __declspec(dllexport) Vec3 Vector3SqrdMagnitude(Vec3 v);
extern "C" __declspec(dllexport) Vec3 Vector3AngleBetween(Vec3 a, Vec3 b);
extern "C" __declspec(dllexport) Vec3 Vector3ProjectScalar(Vec3 a, Vec3 b);
extern "C" __declspec(dllexport) Vec3 Vector3Project(Vec3 a, Vec3 b);
extern "C" __declspec(dllexport) Vec3 Vector3ClampMagnitude(Vec3 v, float maxLength);
extern "C" __declspec(dllexport) Vec3 Vector3Perpendicular(Vec3 v);
extern "C" __declspec(dllexport) Vec3 Vector3ApproximatelyEqual(Vec3 a, Vec3 b, float epsilon);
extern "C" __declspec(dllexport) Vec3 Vector3IsZero(Vec3 v, float epsilon);
extern "C" __declspec(dllexport) Vec3 Vector3DirectionTo(Vec3 from, Vec3 to);
extern "C" __declspec(dllexport) Vec3 Vector3MoveTowards(Vec3 current, Vec3 target, float maxDistanceDelta);
extern "C" __declspec(dllexport) Vec3 Vector3Rotate(Vec3 v, float degrees);
extern "C" __declspec(dllexport) Vec3 Vector3Slerp(Vec3 a, Vec3 b, float t);

#endif 