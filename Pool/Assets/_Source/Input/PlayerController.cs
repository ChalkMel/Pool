using System.Collections;
using UnityEngine;

namespace Input
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        private Rigidbody2D _rb;
        private bool _isDashing;

        private void Awake() 
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        public void Move(Vector2 direction)
        {
            if (_isDashing) return;

            _rb.linearVelocity = direction * moveSpeed;
            if (direction.sqrMagnitude > 0.01f)
                transform.up = direction;
        }

        public void PerformDash(Vector2 direction, float force, float duration)
        {
            if (_rb == null) return;
            StopAllCoroutines();
            StartCoroutine(DashRoutine(direction, force, duration));
        }

        private IEnumerator DashRoutine(Vector2 direction, float force, float duration)
        {
            _isDashing = true;
            _rb.linearVelocity = direction * force;
            
            yield return new WaitForSeconds(duration);
            
            _rb.linearVelocity = Vector2.zero; 
            _isDashing = false;
        }
    }
}