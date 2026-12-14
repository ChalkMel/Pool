using System.Collections;
using System.Collections.Generic;
using MVC.Entity;
using UnityEngine;

namespace MVC.Player
{
    public class PlayerView : EntityView
    {
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private Transform firePoint;

        private bool _isDashing;

        public Transform FirePoint => firePoint;

        public void Move(Vector2 direction)
        {
            if (_isDashing) return;
            if (rb != null) rb.linearVelocity = direction * moveSpeed;
            if (direction.sqrMagnitude > 0.01f) transform.up = direction;
        }

        public void PerformDash(Vector2 direction, float force, float duration)
        {
            StopAllCoroutines();
            if (direction.sqrMagnitude > 0.01f) transform.up = direction;
            StartCoroutine(DashRoutine(direction, force, duration));
        }

        private IEnumerator DashRoutine(Vector2 direction, float force, float duration)
        {
            _isDashing = true;
            rb.linearVelocity = direction * force;
            yield return new WaitForSeconds(duration);
            rb.linearVelocity = Vector2.zero;
            _isDashing = false;
        }

        public override void DrawState(bool isAlive)
        {
            base.DrawState(isAlive);
            if (isAlive) return;

            if (rb != null) rb.linearVelocity = Vector2.zero;
        }
    }
}