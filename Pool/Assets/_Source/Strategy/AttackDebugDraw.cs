using Pool;
using UnityEngine;

namespace Strategy
{
    public static class AttackDebugDraw
    {
        private static IObjectPool<LineFx> _pool;
        private static Material _material;

        public static void Init(Material material)
        {
            _material = material;
            var factory = new Factory<LineFx>(CreateTemplate());
            _pool = new ObjectPool<LineFx>(factory);
        }

        private static LineFx CreateTemplate()
        {
            var go = new GameObject("LineFxTemplate");
            go.SetActive(false);
            return go.AddComponent<LineFx>();
        }

        public static void Circle(Vector2 center, float radius, Color color, float duration = 0.3f, int segments = 32, float width = 0.1f)
        {
            if (!TryGetLine(out var fx)) return;

            var lr = fx.Line;
            lr.loop = true;
            lr.positionCount = segments;
            for (int i = 0; i < segments; i++)
            {
                float a = i / (float)segments * Mathf.PI * 2f;
                lr.SetPosition(i, center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius);
            }

            fx.Play(_material, color, width, duration);
        }

        public static void Ray(Vector2 origin, Vector2 direction, float length, Color color, float duration = 0.1f, float width = 0.1f)
        {
            if (!TryGetLine(out var fx)) return;

            var lr = fx.Line;
            lr.loop = false;
            lr.positionCount = 2;
            lr.SetPosition(0, origin);
            lr.SetPosition(1, origin + direction.normalized * length);

            fx.Play(_material, color, width, duration);
        }

        private static bool TryGetLine(out LineFx fx)
        {
            if (_pool != null && _pool.TryGet(out fx)) return true;
            fx = null;
            return false;
        }
    }
}