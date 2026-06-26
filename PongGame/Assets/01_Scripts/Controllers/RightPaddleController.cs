using System.Runtime.InteropServices;
using UnityEngine;

public class RightPaddleController : MonoBehaviour
{
    private const string DllName = "VectorMathematics";

    [StructLayout(LayoutKind.Sequential)]
    private struct Vec2
    {
        public float x, y;
    }
    
    [DllImport(DllName)] private static extern Vec2 Vector2Add(Vec2 a, Vec2 b);
    [DllImport(DllName)] private static extern Vec2 Vector2Scale(Vec2 v, float k);
    [DllImport(DllName)] private static extern Vec2 Vector2ClampMagnitude(Vec2 v, float maxLength);
    

    [Header("Movement")] 
    public float moveSpeed = 5.0f;

    [Header("Boundary")] 
    public float topBoundary = 5f;
    public float bottomBoundary = -5f;


    void Update()
    {
        Movement();
    }


    void Movement()
    {
        float inputY = 0.0f;
        if (Input.GetKey(KeyCode.UpArrow)) inputY += 1.0f;
        else if (Input.GetKey(KeyCode.DownArrow)) inputY -= 1.0f;

        Vec2 direction = new Vec2 { x = 0.0f, y = inputY };
        Vec2 velocity = Vector2Scale(direction, moveSpeed);
        Vec2 deltaMove = Vector2Scale(velocity, Time.deltaTime);

        Vec2 currentPos = new Vec2
        {
            x = transform.position.x,
            y = transform.position.y
        };
        
        Vec2 newPos = Vector2Add(currentPos, deltaMove);
        
        newPos.y = Mathf.Clamp(newPos.y, bottomBoundary, topBoundary);
        transform.position = new Vector3(newPos.x, newPos.y, transform.position.z);
    }
}
