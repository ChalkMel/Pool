using UnityEngine;

namespace MVC.Entity
{
    public abstract class EntityView : MonoBehaviour
    {
        [SerializeField] protected SpriteRenderer spriteRenderer;
        [SerializeField] protected Collider2D entityCollider;
        [SerializeField] private Color deadColor = Color.red;
        [SerializeField] private Color aliveColor = Color.white;

        public virtual void UpdateHealthColor(float healthPercent)
        {
            if (spriteRenderer != null)
                spriteRenderer.color = Color.Lerp(deadColor, aliveColor, healthPercent);
        }

        public virtual void DrawState(bool isAlive)
        {
            if (entityCollider != null) entityCollider.enabled = isAlive;
            if (!isAlive && spriteRenderer != null) spriteRenderer.color = deadColor;
        }
    }
}