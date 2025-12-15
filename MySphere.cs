using UnityEngine;

public struct MySphere
{
    public Vector3 Position;
    public float Radius;
    public Vector3 Albedo;
    public Vector3 Specular;

    public static int GetSize()
    {
        var floatSize = sizeof(float);
        return floatSize * 3 + floatSize + floatSize * 3 + floatSize * 3;
    }

}
