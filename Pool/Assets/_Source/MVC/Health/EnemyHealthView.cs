using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MVC.Health
{
    public class EnemyHealthView : HealthView
    {
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Header("Health Bar")]
        [Tooltip("Image в World-space Canvas над врагом (режим Filled). Если пусто — полоска не показывается.")]
        [SerializeField] private Image healthBarFill;

        [Header("Hit Flash")]
        [SerializeField] private Color flashColor = Color.red;
        [SerializeField] private float flashDuration = 0.08f;

        private Color _originalColor;
        private Coroutine _flash;
        private float _lastHealth = -1f;

        private void Awake()
        {
            if (spriteRenderer != null) _originalColor = spriteRenderer.color;
        }

        public override void DrawHealth(float current, float max)
        {
            if (healthBarFill != null && max > 0f)
                healthBarFill.fillAmount = current / max;
            
            if (_lastHealth > 0f && current < _lastHealth && gameObject.activeInHierarchy)
            {
                if (_flash != null) StopCoroutine(_flash);
                _flash = StartCoroutine(FlashRoutine());
            }

            _lastHealth = current;
        }

        private IEnumerator FlashRoutine()
        {
            if (spriteRenderer == null) yield break;
            spriteRenderer.color = flashColor;
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = _originalColor;
            _flash = null;
        }

        private void OnDisable()
        {
            if (_flash != null) { StopCoroutine(_flash); _flash = null; }
            if (spriteRenderer != null) spriteRenderer.color = _originalColor;
            _lastHealth = -1f;
        }
    }
}