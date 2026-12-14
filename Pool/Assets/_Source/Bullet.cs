using System;
using Core;
using Pool;
using Strategy;
using UnityEngine;

public class Bullet : MonoBehaviour, IPoolableItem
{
    public enum Team
    {
        Player,
        Enemy
    }

    private Action _poolCallback;
    private Rigidbody2D _rb;
    [SerializeField] private float lifetime = 2f;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float damage = 5f;

    public void SetCallback(Action callback) => _poolCallback = callback;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void Activate()
    {
        gameObject.SetActive(true);
    }

    public void Launch(Vector2 direction)
    {
        _rb.linearVelocity = direction * speed;
    }

    public void Deactivate()
    {
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        CancelInvoke();
        Invoke(nameof(Disable), lifetime);
    }

    private void OnDisable()
    {
        CancelInvoke();
        _rb.linearVelocity = Vector2.zero;
        _poolCallback?.Invoke();
    }

    private void Disable()
    {
        gameObject.SetActive(false);
    }

    private Team _ownerTeam;

    public void SetOwner(Team team) => _ownerTeam = team;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.TryGetComponent(out IDamageable dmg))
        {
            gameObject.SetActive(false);
            return;
        }

        bool sameTeam = collision.collider.TryGetComponent(out TeamTag tag) && tag.Team == _ownerTeam;
        if (!sameTeam)
            dmg.TakeDamage(damage);

        gameObject.SetActive(false);
    }
}