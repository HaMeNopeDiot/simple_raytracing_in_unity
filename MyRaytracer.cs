using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyRaytracer : MonoBehaviour
{
    [SerializeField]
    private ComputeShader _raytracingShader;

    [SerializeField]
    private Texture _skyboxTexture;

    [SerializeField, Range(1f, 8f)]
    private int _reflectionsCount = 4;

    [SerializeField]
    private Light _directionalLight;

    [SerializeField]
    private Vector2 _radiusRange = new Vector2(3.0f, 10.0f);

    [SerializeField]
    private uint _spheresCount = 100;

    [SerializeField]
    private float _spherePlacementRadius = 100f;

    private ComputeBuffer _sphereBuffer;

    private RenderTexture _target;

    private Camera _camera;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    private List<MySphere> GenerateRandomSpheres()
    {
        List<MySphere> spheres = new List<MySphere>();
        for (int i = 0; i < _spheresCount; i++)
        {
            MySphere sphere = new MySphere();

            sphere.Radius = _radiusRange.x + Random.value * (_radiusRange.y - _radiusRange.x);

            Vector2 randomPos = Random.insideUnitCircle * _spherePlacementRadius;
            sphere.Position = new Vector3(randomPos.x, sphere.Radius, randomPos.y);

            if (IsSphereIntersectsOther(spheres, sphere))
            {
                continue;
            }

            Color color = Random.ColorHSV();
            bool metal = Random.value < 0.8f;
            sphere.Albedo = metal
                ? Vector3.zero
                : new Vector3(color.r, color.g, color.b);
            sphere.Specular = metal
                ? new Vector3(color.r, color.g, color.b)
                : Vector3.one * 0.04f;
            spheres.Add(sphere);
        }
        return spheres;
    }

    private List<MySphere> GenerateThreeSpheres()
    {
        List<MySphere> spheres = new List<MySphere>();

        MySphere sphere1 = new MySphere();
        sphere1.Radius = 3;
        sphere1.Position.x = 2;
        sphere1.Position.y = 3;

        Color color = new Color();
        color.g = 0.0f;
        color.b = 0.0f;
        color.r = 1.0f;

        bool metal = false;
        sphere1.Albedo = metal
                ? Vector3.zero
                : new Vector3(color.r, color.g, color.b);
        sphere1.Specular = metal
            ? new Vector3(color.r, color.g, color.b)
            : Vector3.one * 0.04f;
        spheres.Add(sphere1);

        MySphere sphere2 = new MySphere();
        sphere2.Radius = 3;
        sphere2.Position.x = 2;
        sphere2.Position.y = 13;

        color.g = 0.0f;
        color.b = 1.0f;
        color.r = 0.0f;

        metal = false;
        sphere2.Albedo = metal
                ? Vector3.zero
                : new Vector3(color.r, color.g, color.b);
        sphere2.Specular = metal
            ? new Vector3(color.r, color.g, color.b)
            : Vector3.one * 0.04f;
        spheres.Add(sphere2);


        MySphere sphere = new MySphere();
        sphere.Radius = 3;
        sphere.Position.x = 2;
        sphere.Position.y = 23;

        color.g = 1.0f;
        color.b = 0.0f;
        color.r = 0.0f;

        metal = false;
        sphere.Albedo = metal
                ? Vector3.zero
                : new Vector3(color.r, color.g, color.b);
        sphere.Specular = metal
            ? new Vector3(color.r, color.g, color.b)
            : Vector3.one * 0.04f;
        spheres.Add(sphere);

        return spheres;
    }

    private void OnEnable()
    {
        List<MySphere> spheres = GenerateThreeSpheres();


        if (_sphereBuffer != null && _sphereBuffer.count != spheres.Count)
        {
            _sphereBuffer.Release();
            _sphereBuffer = null;
        }

        if (_sphereBuffer == null)
        {
            _sphereBuffer = new ComputeBuffer(spheres.Count, MySphere.GetSize());
        }

        _sphereBuffer.SetData(spheres);
    }

    private bool IsSphereIntersectsOther(List<MySphere> spheres, MySphere sphere)
    {
        foreach(var s in spheres)
        {
            float minDist = sphere.Radius - s.Radius;
            if (Vector3.SqrMagnitude(sphere.Position - s.Position) < minDist * minDist)
            {
                return true;
            }
        }
        return false;
    }

    private void OnDisable()
    {
        _sphereBuffer?.Release();
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        SetShaderParameters();
        Render(destination);
    }

    private void Render(RenderTexture destination)
    {
        Init();

        _raytracingShader.SetTexture(0, "Result", _target);
        int threadGroupsX = Mathf.CeilToInt(Screen.width / 8.0f);
        int threadGroupY = Mathf.CeilToInt(Screen.height / 8.0f);

        _raytracingShader.Dispatch(0, threadGroupsX, threadGroupY, 1);

        Graphics.Blit(_target, destination);
    }

    private void Init()
    {
        if (_target == null || _target.width != Screen.width || _target.height != Screen.height)
        {
            _target?.Release();

            _target = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGBFloat);
            _target.enableRandomWrite = true;
            _target.Create();
        }
    }

    private void SetShaderParameters()
    {
        _raytracingShader.SetMatrix("_CameraToWorld", _camera.cameraToWorldMatrix);
        _raytracingShader.SetMatrix("_CameraInverseProjection", _camera.projectionMatrix.inverse);
        _raytracingShader.SetTexture(0, "_SkyboxTexture", _skyboxTexture);
        _raytracingShader.SetInt("_ReflectionsCount", _reflectionsCount);

        Vector3 dir = _directionalLight.transform.forward;
        _raytracingShader.SetVector("_DirectionalLight", new Vector4(dir.x, dir.y, dir.z, _directionalLight.intensity));

        _raytracingShader.SetBuffer(0, "_Spheres", _sphereBuffer);
    }
}
