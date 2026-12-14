using System;
using Pool;
using UnityEngine;

namespace Strategy
{
    public class LineFx : MonoBehaviour, IPoolableItem
    {
        private LineRenderer _lr;
        private Action _returnCallback;
        private float _duration, _elapsed;
        private Color _baseColor;

        public LineRenderer Line => _lr;

        private void Awake()
        {
            _lr = gameObject.AddComponent<LineRenderer>();
            _lr.useWorldSpace = true;
            _lr.numCapVertices = 4;
            _lr.sortingOrder = 100;
        }

        public void SetCallback(Action callback) => _returnCallback = callback;
        public void Activate() { gameObject.SetActive(true); _elapsed = 0f; }
        public void Deactivate()
        {
            gameObject.SetActive(false);
            _returnCallback?.Invoke();
        }

        public void Play(Material mat, Color color, float width, float duration)
        {
            _lr.material = mat;
            _lr.startColor = color;
            _lr.endColor = color;
            _lr.startWidth = width;
            _lr.endWidth = width;
            _baseColor = color;
            _duration = duration;
            _elapsed = 0f;
        }

        private void Update()
        {
            if (_duration <= 0f) return;
            _elapsed += Time.deltaTime;
            float k = 1f - Mathf.Clamp01(_elapsed / _duration);
            Color c = _baseColor; c.a *= k;
            _lr.startColor = c;
            _lr.endColor = c;

            if (_elapsed >= _duration) Deactivate();
        }
    }
}