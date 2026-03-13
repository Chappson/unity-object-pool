using System;

namespace UnityEngine
{
    public class Object
    {
        public string name { get; set; }

        public static void Destroy(Object obj) { }
        public static void DontDestroyOnLoad(Object target) { }

        public static Object[] FindObjectsOfType(Type type)
        {
            return Array.Empty<Object>();
        }

        public static Object Instantiate(Object original)
        {
            if (original is GameObject go)
            {
                var clone = new GameObject(go.name);
                return clone;
            }
            return new Object { name = original?.name ?? "Clone" };
        }
    }

    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static Vector3 zero => new Vector3(0, 0, 0);
    }

    public struct Quaternion
    {
        public float x, y, z, w;
        public static Quaternion identity => new Quaternion { w = 1 };
    }

    public struct Rect
    {
        public float x, y, width, height;
        public Rect(float x, float y, float w, float h) { this.x = x; this.y = y; width = w; height = h; }
    }

    public class Transform
    {
        public Vector3 position { get; set; }
        public Quaternion rotation { get; set; }
        public Transform parent { get; set; }
        public void Translate(float x, float y, float z) { }
    }

    public class Component : Object
    {
        public GameObject gameObject { get; set; }
        public Transform transform { get; set; } = new Transform();
        public T GetComponent<T>() where T : class { return this as T; }
    }

    public class MonoBehaviour : Component
    {
    }

    public class GameObject : Object
    {
        public Transform transform { get; set; } = new Transform();

        public GameObject() { }
        public GameObject(string name, params Type[] components) { this.name = name; }

        public void SetActive(bool value) { }
        public T GetComponent<T>() where T : class { return null; }
    }

    public static class Debug
    {
        public static void Log(string message) => Console.WriteLine("[LOG] " + message);
        public static void LogWarning(string message) => Console.WriteLine("[WARN] " + message);
        public static void LogError(string message) => Console.Error.WriteLine("[ERROR] " + message);
    }

    public static class Time
    {
        public static float time => (float)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000f;
    }

    public static class Input
    {
        public static bool GetButton(string name) => false;
        public static bool GetMouseButtonDown(int button) => false;
        public static Vector3 mousePosition => Vector3.zero;
    }

    public class Camera : MonoBehaviour
    {
        public static Camera main => new Camera();
        public Vector3 ScreenToWorldPoint(Vector3 pos) => pos;
    }

    public static class GUILayout
    {
        public static void BeginArea(Rect rect) { }
        public static void EndArea() { }
        public static void Label(string text) { }
    }
}
