using System.Runtime.InteropServices;

namespace DefaultNamespace
{
    public static class VectorMath
    { 
        const string DllName = "VectorMathematics";
        
        [DllImport(DllName)]
        public static extern Vec3 Vector3Add(Vec3 a, Vec3 b);
        
        [DllImport(DllName)]
        public static extern Vec3 Vector3Subtract(Vec3 a, Vec3 b);
    }
}